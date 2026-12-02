Project Prompt: Gym Management System (ASP.NET Core MVC)

Overview
Build a complete web-based Gym Management System using ASP.NET Core MVC. The solution must follow a three-layer architecture with the following projects:

GymManagementSystem.PL – Presentation Layer (ASP.NET Core MVC web app, Razor Views, Bootstrap)

GymManagementSystem.BLL – Business Logic Layer (Services, DTOs, AutoMapper profiles, business rules)

GymManagementSystem.DAL – Data Access Layer (EF Core DbContext, Entities, Configurations, Repositories, Unit of Work)

The solution includes a Dockerfile/Docker Compose for SQL Server (provided in solution items). Configure the connection string to point to the SQL Server container.

Technology Stack

ASP.NET Core MVC (.NET 8 or latest LTS)

Entity Framework Core (Code First, migrations)

Microsoft SQL Server (via Docker)

Repository Pattern + Unit of Work

Dependency Injection

AutoMapper (ViewModel ↔ Entity/DTO)

Razor Views + Bootstrap + Custom CSS

ASP.NET Core Identity for authentication/authorization

Database & Docker

Use a SQL Server Docker container. The solution items contain the Dockerfile/Compose file. Configure appsettings.json with the connection string to that container.

Enable EF Core migrations and seed initial data (e.g., Categories).

Entities & Relationships

Abstract Base Class: GymUser
Shared properties for Member and Trainer:
Id (int, PK)
Name (string, max 50, required)
Email (string, max 100, required, unique, valid email format)
Phone (string, max 11, required, unique, Egyptian phone format: (010|011|012|015)XXXXXXXX)
DateOfBirth (DateTime, required)
Gender (enum: Male/Female)
Address (owned type: BuildingNumber (string), Street (string, max 30), City (string, max 30))

Use EF Core inheritance mapping (TPT recommended) to create separate Members and Trainers tables with common columns from GymUser.

Member (extends GymUser)

Photo (string, optional – path/URL)

JoinDate (DateTime, automatically set to insertion date)

Relationships:

One-to-One with HealthRecord

One-to-Many with Booking

One-to-Many with Membership

Trainer (extends GymUser)
Specialties (enum: GeneralFitness, Yoga, Boxing, CrossFit) – required
HireDate (DateTime, default to insertion date)

Relationships:

One-to-Many with Session

HealthRecord
Id (int, PK)
MemberId (int, FK, unique – one-to-one)
Height (double, cm)
Weight (double, kg)
BloodType (string, e.g., "A+", "O-")
Note (string, optional)
LastUpdate (DateTime)

Plan
Id (int, PK)
Name (string, max 50)
Description (string, max 200)
DurationDays (int, 1–365)
Price (decimal, 10,2)
IsActive (bool, soft delete – default true)

Relationships:

One-to-Many with Membership

Category (seeded data)

Id (int, PK)

CategoryName (string, max 20)

Relationships:

One-to-Many with Session

Session

Id (int, PK)

Description (string)

Capacity (int, 1–25, database constraint)

StartDate (DateTime)

EndDate (DateTime) – must be after StartDate

TrainerId (int, FK)

CategoryId (int, FK)

Relationships:

Many-to-One with Trainer

Many-to-One with Category

One-to-Many with Booking

Booking (junction table Member-Session)

Id (int, PK)

MemberId (int, FK)

SessionId (int, FK)

BookingDate (DateTime, default insertion date)

IsAttended (bool, default false)

Unique constraint on (MemberId, SessionId) to prevent duplicate bookings.

Membership (junction table Member-Plan)

Id (int, PK)

MemberId (int, FK)

PlanId (int, FK)

StartDate (DateTime, default insertion date)

EndDate (DateTime, computed: StartDate + Plan.DurationDays)

Note: No duplicate active memberships per member (enforced in BLL).

Identity Entities

ApplicationUser : IdentityUser

FirstName (string)

LastName (string)

Phone (string) – inherited from IdentityUser? Use custom property.

Relationships: Many-to-Many with IdentityRole (via IdentityUserRole)

IdentityRole : IdentityRole<int>

Entity Configurations (Fluent API)
Apply the following in GymManagementSystem.DAL:

GymUser: Name max 50; Email max 100, unique, required, email format; Phone max 11, unique, required, regex for Egyptian phone; Address owned type with Street max 30, City max 30.

Member: JoinDate default value GETDATE().

Trainer: HireDate default value GETDATE(); Specialties required.

Plan: Name max 50; Description max 200; Price decimal(10,2); DurationDays check 1–365.

Category: CategoryName max 20.

Session: Capacity check 1–25; EndDate > StartDate (check constraint).

Membership: StartDate default GETDATE().

Booking: BookingDate default GETDATE(); IsAttended default false; unique index on (MemberId, SessionId).

Business Rules (to be enforced in BLL Services)

Member Management

Email and phone unique and valid.

Cannot delete members with active bookings.

Egyptian phone validation.

Health records required during registration.

JoinDate automatically set.

Trainer Management

Email and phone unique and valid.

Cannot delete trainers with future sessions.

Must have one specialty assigned.

HireDate automatically set.

Session Management

Capacity 1–25 (DB constraint).

EndDate > StartDate.

Valid Trainer and Category required.

Cannot delete sessions with future dates.

Plan Management

Cannot update/deactivate plans with active memberships.

Plans can be activated/deactivated.

Duration 1–365 days.

Booking Business Rules

Member must have an active membership to book a session.

Session must have available capacity (not full).

Member cannot book the same session twice.

Only future sessions can be booked.

Only future bookings can be cancelled.

Attendance can only be marked for ongoing sessions (StartDate < now < EndDate).

IsAttended defaults to false.

Actions not allowed if booking/session does not exist.

Membership Business Rules

Member must exist.

Plan must exist.

Member cannot have more than one active membership.

Only active plans can be assigned.

EndDate = StartDate + Plan.DurationDays.

Status computed: "Active" if EndDate > Now, else "Expired".

Cancellation deletes membership for that member on that plan.

Membership can only be deleted if active.

MVC Controllers & Actions (PL Layer)

HomeController

Index() – Landing page with features and statistics.

MemberController

Index() – Member listing.

Create() – Registration form.

CreateMember() – POST.

MemberDetails(int id) – Profile.

HealthRecordDetails(int id) – Health record.

MemberEdit(int id) – Edit form.

MemberEdit() – POST update.

Delete(int id) – Confirmation.

DeleteConfirmed(int id) – POST delete.

TrainerController

Index()

Create()

CreateTrainer() – POST.

Details(int id)

Edit(int id)

Edit() – POST.

Delete(int id)

DeleteConfirmed(int id)

SessionController

Index() – Calendar/list.

Create() – Form with Trainer/Category dropdowns.

Create() – POST.

Details(int id)

Edit(int id)

Edit() – POST.

Delete(int id)

DeleteConfirmed(int id)

PlanController

Index()

Details(int id)

Edit(int id)

Edit(int id) – POST.

Activate(int id) – Toggle active status.

AccountController

Login() – GET form.

Login() – POST.

AccessDenied()

Logout()

MemberPlanController (MVC Task)

Index() – Memberships listing.

Create() – Membership registration form.

Create() – POST.

Cancel() – POST cancel membership.

MemberSessionController (MVC Task)

Index() – Session listing [Ongoing – Upcoming].

Create() – Booking form.

Create() – POST.

GetMembersForUpcomingSession() – List members for a specific upcoming session.

GetMembersForOngoingSessions() – List members for ongoing sessions.

Cancel() – POST cancel booking.

Identity Module

Implement ASP.NET Core Identity with ApplicationUser and IdentityRole<int>.

Configure login, logout, access denied.

Seed default roles (e.g., Admin, Member) and an admin user if needed.

Implementation Instructions

Create the solution with three projects: GymManagementSystem.PL (MVC), GymManagementSystem.BLL (Class Library), GymManagementSystem.DAL (Class Library).

In DAL, create GymDbContext inheriting IdentityDbContext<ApplicationUser, IdentityRole<int>, int>.

Implement Repository and Unit of Work patterns.

In BLL, create services for each entity (MemberService, TrainerService, SessionService, PlanService, MembershipService, BookingService, etc.) that enforce business rules and use Unit of Work.

Use AutoMapper to map between Entities, DTOs, and ViewModels.

In PL, create controllers and Razor views. Use Bootstrap for styling. Follow the frontend design from the provided repo if applicable: https://github.com/AliaaAbdelhamid/GymManagementSystemFront.git

Configure Dependency Injection in Program.cs for DbContext, repositories, unit of work, services, and AutoMapper.

Add EF Core migrations and apply them to the Docker SQL Server database. Seed Categories (Cardio, Strength Training, Yoga, etc.).

Ensure all validation and business rules are enforced in BLL (not just UI).

Include a Dockerfile/Docker Compose for SQL Server in the solution items and reference it in the connection string.

Deliverables
Generate all necessary code files: entities, configurations, DbContext, repositories, unit of work, services, DTOs, ViewModels, AutoMapper profiles, controllers, Razor views, Program.cs configuration, appsettings.json with connection string, and Docker setup instructions. Ensure the solution builds and runs.