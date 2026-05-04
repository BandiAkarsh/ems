using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EMS.Core.DTOs;
using EMS.Core.Interfaces.Services;

namespace EMS.Web.Controllers;

[Authorize]
public class LeaveController : Controller
{
    private readonly ILeaveRequestService _leaveRequestService;
    private readonly IEmployeeService _employeeService;

    public LeaveController(ILeaveRequestService leaveRequestService, IEmployeeService employeeService)
    {
        _leaveRequestService = leaveRequestService;
        _employeeService = employeeService;
    }

    public async Task<IActionResult> Index()
    {
        var requests = await _leaveRequestService.GetAllAsync();
        return View(requests);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var employees = await _employeeService.GetAllAsync();
        ViewBag.Employees = employees;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateLeaveRequestDto model)
    {
        try
        {
            await _leaveRequestService.CreateAsync(model);
            return RedirectToAction(nameof(Index));
        }
        catch
        {
            var employees = await _employeeService.GetAllAsync();
            ViewBag.Employees = employees;
            return View(model);
        }
    }

    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Approve(int id)
    {
        var request = await _leaveRequestService.GetByIdAsync(id);
        if (request == null)
            return NotFound();
        return View(request);
    }

    [HttpPost, Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Approve(ApproveLeaveRequestDto model)
    {
        try
        {
            model.ApprovedById = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            await _leaveRequestService.ApproveAsync(model);
            return RedirectToAction(nameof(Index));
        }
        catch
        {
            return View(model);
        }
    }
}