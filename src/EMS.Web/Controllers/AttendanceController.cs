using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EMS.Core.DTOs;
using EMS.Core.Interfaces.Services;

namespace EMS.Web.Controllers;

[Authorize]
public class AttendanceController : Controller
{
    private readonly IAttendanceService _attendanceService;
    private readonly IEmployeeService _employeeService;

    public AttendanceController(IAttendanceService attendanceService, IEmployeeService employeeService)
    {
        _attendanceService = attendanceService;
        _employeeService = employeeService;
    }

    public async Task<IActionResult> Index()
    {
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (int.TryParse(userIdClaim, out int userId))
        {
            var records = await _attendanceService.GetByEmployeeAsync(userId);
            return View(records);
        }
        return View(Enumerable.Empty<AttendanceDto>());
    }

    public async Task<IActionResult> ClockIn()
    {
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (int.TryParse(userIdClaim, out int userId))
        {
            try
            {
                var model = new ClockInDto
                {
                    EmployeeId = userId,
                    ClockInTime = DateTime.Now
                };
                await _attendanceService.ClockInAsync(model);
                TempData["Success"] = "Clocked in successfully";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> ClockOut()
    {
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (int.TryParse(userIdClaim, out int userId))
        {
            try
            {
                var model = new ClockOutDto
                {
                    EmployeeId = userId,
                    ClockOutTime = DateTime.Now
                };
                await _attendanceService.ClockOutAsync(model);
                TempData["Success"] = "Clocked out successfully";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
        }
        return RedirectToAction(nameof(Index));
    }
}