using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EMS.Core.DTOs;
using EMS.Core.Interfaces.Services;

namespace EMS.Web.Controllers;

[Authorize]
public class EmployeeController : Controller
{
    private readonly IEmployeeService _employeeService;
    private readonly IDepartmentService _departmentService;

    public EmployeeController(IEmployeeService employeeService, IDepartmentService departmentService)
    {
        _employeeService = employeeService;
        _departmentService = departmentService;
    }

    public async Task<IActionResult> Index()
    {
        var employees = await _employeeService.GetAllAsync();
        return View(employees);
    }

    public async Task<IActionResult> Details(int id)
    {
        var employee = await _employeeService.GetByIdAsync(id);
        if (employee == null)
            return NotFound();
        return View(employee);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var departments = await _departmentService.GetAllAsync();
        ViewBag.Departments = departments;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateEmployeeDto model)
    {
        try
        {
            await _employeeService.CreateAsync(model);
            return RedirectToAction(nameof(Index));
        }
        catch
        {
            var departments = await _departmentService.GetAllAsync();
            ViewBag.Departments = departments;
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var employee = await _employeeService.GetByIdAsync(id);
        if (employee == null)
            return NotFound();

        var departments = await _departmentService.GetAllAsync();
        ViewBag.Departments = departments;

        var model = new UpdateEmployeeDto
        {
            Id = employee.Id,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Email = employee.Email,
            Phone = employee.Phone,
            Designation = employee.Designation,
            Salary = employee.Salary,
            JoinDate = employee.JoinDate,
            IsActive = employee.IsActive,
            DepartmentId = employee.DepartmentId,
            ManagerId = employee.ManagerId
        };
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(UpdateEmployeeDto model)
    {
        try
        {
            await _employeeService.UpdateAsync(model);
            return RedirectToAction(nameof(Index));
        }
        catch
        {
            var departments = await _departmentService.GetAllAsync();
            ViewBag.Departments = departments;
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var employee = await _employeeService.GetByIdAsync(id);
        if (employee == null)
            return NotFound();
        return View(employee);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _employeeService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}