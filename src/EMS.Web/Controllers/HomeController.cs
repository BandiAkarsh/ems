using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EMS.Core.DTOs;
using EMS.Core.Interfaces.Services;

namespace EMS.Web.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly IEmployeeService _employeeService;
    private readonly IDepartmentService _departmentService;
    private readonly ILeaveRequestService _leaveRequestService;
    private readonly IAttendanceService _attendanceService;

    public HomeController(
        IEmployeeService employeeService,
        IDepartmentService departmentService,
        ILeaveRequestService leaveRequestService,
        IAttendanceService attendanceService)
    {
        _employeeService = employeeService;
        _departmentService = departmentService;
        _leaveRequestService = leaveRequestService;
        _attendanceService = attendanceService;
    }

    public async Task<IActionResult> Index()
    {
        var employees = await _employeeService.GetAllAsync();
        var departments = await _departmentService.GetAllAsync();
        var pendingLeaves = await _leaveRequestService.GetPendingAsync();

        ViewBag.EmployeeCount = employees.Count();
        ViewBag.DepartmentCount = departments.Count();
        ViewBag.PendingLeaveCount = pendingLeaves.Count();

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [Route("error")]
    public IActionResult Error()
    {
        return View();
    }
}