using AutoMapper;
using GymManagementSystem.BLL.DTOs;
using GymManagementSystem.DAL.Entities;

namespace GymManagementSystem.BLL.Mapping;

public class GymProfile : Profile
{
    public GymProfile()
    {
        CreateMap<Member, MemberDto>().ReverseMap();
        CreateMap<Trainer, TrainerDto>().ReverseMap();
        CreateMap<HealthRecord, HealthRecordDto>().ReverseMap();
        CreateMap<Session, SessionDto>().ReverseMap();
        CreateMap<Plan, PlanDto>().ReverseMap();
        CreateMap<Membership, MembershipDto>().ReverseMap();
        CreateMap<Booking, BookingDto>().ReverseMap();
    }
}
