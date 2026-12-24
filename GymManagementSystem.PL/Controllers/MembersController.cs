using FluentValidation;
using GymManagementSystem.BLL.Services.Attachment.Interfaces;
using GymManagementSystem.BLL.Services.Members.Intefaces;
using GymManagementSystem.BLL.Services.Members.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.PL.Controllers;

[Authorize]
public class MembersController : Controller
{
    private readonly IMemberService _memberService;
    private readonly IValidator<CreateMemberViewModel> _validator;
    private readonly IValidator<MemberToUpdateViewModel> _updateValidator;
    private readonly IAttachmentService _attachmentService;

    public MembersController(IMemberService memberService, IValidator<CreateMemberViewModel> validator, IValidator<MemberToUpdateViewModel> updateValidator, IAttachmentService attachmentService)
    {
        _memberService = memberService;
        _validator = validator;
        _updateValidator = updateValidator;
        _attachmentService = attachmentService;
    }
    public async Task<IActionResult> Index()
    {
        var result = await _memberService.GetMembersAsync();

        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.Error;
            return View(Enumerable.Empty<MemberViewModel>()); // Return an empty collection instead of null to prevent NullReferenceException in the View.
        }

        return View(result.Value);
    }
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateMemberViewModel model)
    {
        var validationResult = await _validator.ValidateAsync(model);
        foreach (var error in validationResult.Errors)
        {
            ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
        }
        if (!ModelState.IsValid)
            return View(nameof(Create), model);

        var result = await _memberService.AddMemberAsync(model);

        if (result.Success)
        {
            TempData["SuccessMessage"] = "Member Created Successfuly";
            return RedirectToAction(nameof(Index));
        }
        else
        {
            TempData["ErrorMessage"] = result.Error;

            return View(nameof(Create), model);
        }
    }
    public async Task<IActionResult> Picture(int Id)
    {
        var result = await _memberService.GetMemberAsync(Id);

        if (!result.Success || string.IsNullOrWhiteSpace(result.Value?.Photo))
            return NotFound();

        var file = _attachmentService.GetFile(result.Value.Photo, "MemberPhotos");

        if (!file.Success || file.Value == null)
            return NotFound();

        return File(file.Value.Stream, file.Value.ContentType);
    }
    public async Task<IActionResult> Details(int? id)
    {

        var result = await _memberService.GetMemberAsync(id);

        if (!result.Success || result.Value is null)
        {
            TempData["ErrorMessage"] = result.Error;
            return RedirectToAction(nameof(Index));
        }
        else
        {
            return View(result.Value);
        }
    }

    public async Task<IActionResult> HealthRecordDetails(int? id)
    {
        var result = await _memberService.GetHealthRecordAsync(id);

        if (!result.Success || result.Value is null)
        {
            TempData["ErrorMessage"] = result.Error;
            return RedirectToAction(nameof(Index));
        }

        return View(result.Value);
    }
    [HttpGet]
    public async Task<IActionResult> EditMember(int? id)
    {
        var result = await _memberService.GetMemberToUpdateAsync(id);

        if (!result.Success || result.Value is null)
        {
            TempData["ErrorMessage"] = result.Error ?? "Member Not Found";
            return RedirectToAction(nameof(Index));
        }

        return View(result.Value);
    }

    [HttpPost]
    public async Task<IActionResult> EditMember(MemberToUpdateViewModel model)
    {
        var validationResult = await _updateValidator.ValidateAsync(model);

        foreach (var error in validationResult.Errors)
        {
            ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
        }

        if (!ModelState.IsValid)
            return View(nameof(EditMember), model);

        var result = await _memberService.UpdateMemberAsync(model);

        if (result.Success)
        {
            TempData["SuccessMessage"] = "Member Updated Successfully";
            return RedirectToAction(nameof(Index));
        }

        TempData["ErrorMessage"] = result.Error ?? "Failed to update member";
        return View(nameof(EditMember), model);
    }

    [HttpGet]
    public IActionResult Delete(int? Id)
    {
        return View(Id);
    }

    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var result = await _memberService.DeleteMemberAsync(id);

        if (result.Success)
        {
            TempData["SuccessMessage"] = "Member Deleted Successfully";
            return RedirectToAction(nameof(Index));
        }

        TempData["ErrorMessage"] = result.Error ?? "Member Delete Failed";

        return View(nameof(Delete), id);
    }
}
