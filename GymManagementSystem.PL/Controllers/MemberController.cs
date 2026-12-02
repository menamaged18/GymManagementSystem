using GymManagementSystem.BLL.Services;
using GymManagementSystem.DAL.Entities;
using GymManagementSystem.PL.Models;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.PL.Controllers;

public class MemberController(MemberService service, IWebHostEnvironment environment, ILogger<MemberController> logger) : Controller
{
    private const long MaxPhotoSize = 5 * 1024 * 1024;
    private static readonly HashSet<string> AllowedPhotoExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".gif", ".webp"
    };

    public async Task<IActionResult> Index() => View(await service.GetAllAsync());
    public IActionResult Create() => View(new MemberViewModel());

    [HttpPost]
    public async Task<IActionResult> CreateMember(MemberViewModel vm)
    {
        if (!ModelState.IsValid) return View("Create", vm);

        var photoPath = await SavePhotoAsync(vm.PhotoUpload);
        if (!ModelState.IsValid) return View("Create", vm);

        var member = new Member
        {
            Name = vm.Name,
            Email = vm.Email,
            Phone = vm.Phone,
            DateOfBirth = vm.DateOfBirth,
            Gender = vm.Gender,
            Address = new Address { BuildingNumber = vm.BuildingNumber, Street = vm.Street, City = vm.City },
            Photo = photoPath
        };
        var health = new HealthRecord { Height = vm.Height, Weight = vm.Weight, BloodType = vm.BloodType, Note = vm.Note };
        var error = await service.CreateAsync(member, health);
        if (error is not null)
        {
            DeletePhoto(photoPath);
            ModelState.AddModelError("", error);
            return View("Create", vm);
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> MemberDetails(int id) => await service.GetByIdAsync(id) is { } member ? View(member) : NotFound();
    public async Task<IActionResult> HealthRecordDetails(int id) => await service.GetByIdAsync(id) is { HealthRecord: { } record } ? View(record) : NotFound();
    public async Task<IActionResult> MemberEdit(int id)
    {
        var member = await service.GetByIdAsync(id);
        if (member is null) return NotFound();

        return View(new MemberViewModel
        {
            Id = member.Id,
            Name = member.Name,
            Email = member.Email,
            Phone = member.Phone,
            DateOfBirth = member.DateOfBirth,
            Gender = member.Gender,
            BuildingNumber = member.Address.BuildingNumber,
            Street = member.Address.Street,
            City = member.Address.City,
            Photo = member.Photo,
            Height = member.HealthRecord?.Height ?? 0,
            Weight = member.HealthRecord?.Weight ?? 0,
            BloodType = member.HealthRecord?.BloodType ?? string.Empty,
            Note = member.HealthRecord?.Note
        });
    }

    [HttpPost]
    public async Task<IActionResult> MemberEdit(MemberViewModel vm)
    {
        var existingMember = await service.GetByIdAsync(vm.Id);
        if (existingMember is null) return NotFound();
        var oldPhotoPath = existingMember.Photo;
        vm.Photo = oldPhotoPath;

        if (!ModelState.IsValid) return View(vm);

        var photoPath = await SavePhotoAsync(vm.PhotoUpload);
        if (!ModelState.IsValid) return View(vm);

        var member = new Member
        {
            Id = vm.Id,
            Name = vm.Name,
            Email = vm.Email,
            Phone = vm.Phone,
            DateOfBirth = vm.DateOfBirth,
            Gender = vm.Gender,
            Address = new Address { BuildingNumber = vm.BuildingNumber, Street = vm.Street, City = vm.City },
            Photo = photoPath ?? oldPhotoPath,
            HealthRecord = new HealthRecord { Height = vm.Height, Weight = vm.Weight, BloodType = vm.BloodType, Note = vm.Note }
        };
        var error = await service.UpdateAsync(member);
        if (error is not null)
        {
            DeletePhoto(photoPath);
            ModelState.AddModelError("", error);
            return View(vm);
        }

        if (photoPath is not null) DeletePhoto(oldPhotoPath);
        return RedirectToAction(nameof(Index));
    }

    private async Task<string?> SavePhotoAsync(IFormFile? photo)
    {
        if (photo is null || photo.Length == 0) return null;

        var extension = Path.GetExtension(photo.FileName);
        if (!AllowedPhotoExtensions.Contains(extension))
        {
            ModelState.AddModelError(nameof(MemberViewModel.PhotoUpload), "Choose a JPG, PNG, GIF, or WEBP image.");
            return null;
        }

        if (photo.Length > MaxPhotoSize)
        {
            ModelState.AddModelError(nameof(MemberViewModel.PhotoUpload), "The image must be 5 MB or smaller.");
            return null;
        }

        var fileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var relativePath = $"/images/members/{fileName}";
        var webRootPath = environment.WebRootPath ?? throw new InvalidOperationException("The web root path is not configured.");
        var directoryPath = Path.Combine(webRootPath, "images", "members");
        Directory.CreateDirectory(directoryPath);
        var filePath = Path.Combine(directoryPath, fileName);

        await using (var fileStream = System.IO.File.Create(filePath))
        {
            await photo.CopyToAsync(fileStream);
        }

        var savedFile = new FileInfo(filePath);
        if (!savedFile.Exists || savedFile.Length != photo.Length)
            throw new IOException($"Uploaded image was not saved correctly at '{filePath}'.");

        logger.LogInformation("Saved member profile image to {FilePath} ({FileSize} bytes).", filePath, savedFile.Length);
        return relativePath;
    }

    private void DeletePhoto(string? photoPath)
    {
        const string photoPrefix = "/images/members/";
        if (photoPath is null || !photoPath.StartsWith(photoPrefix, StringComparison.Ordinal)) return;

        var fileName = photoPath[photoPrefix.Length..];
        if (fileName.Length == 0 || Path.GetFileName(fileName) != fileName) return;

        var webRootPath = environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot");
        var fullPath = Path.Combine(webRootPath, "images", "members", fileName);
        if (System.IO.File.Exists(fullPath)) System.IO.File.Delete(fullPath);
    }

    public async Task<IActionResult> Delete(int id) => await service.GetByIdAsync(id) is { } member ? View(member) : NotFound();
    [HttpPost, ActionName("DeleteConfirmed")] 
    public async Task<IActionResult> DeleteConfirmed(int id) 
    { 
        await service.DeleteAsync(id); 
        return RedirectToAction(nameof(Index)); 
    }
}
