using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EMS.Core.DTOs;
using EMS.Core.Interfaces.Services;

namespace EMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AttendancesController : ControllerBase
{
    private readonly IAttendanceService _attendanceService;

    public AttendancesController(IAttendanceService attendanceService)
    {
        _attendanceService = attendanceService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AttendanceDto>>> GetAll()
    {
        var records = await _attendanceService.GetAllAsync();
        return Ok(records);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AttendanceDto>> GetById(int id)
    {
        var record = await _attendanceService.GetByIdAsync(id);
        if (record == null)
            return NotFound(new { message = "Attendance record not found" });
        return Ok(record);
    }

    [HttpPost]
    public async Task<ActionResult<AttendanceDto>> Create([FromBody] CreateAttendanceDto dto)
    {
        try
        {
            var record = await _attendanceService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = record.Id }, record);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<AttendanceDto>> Update(int id, [FromBody] UpdateAttendanceDto dto)
    {
        try
        {
            dto.Id = id;
            var record = await _attendanceService.UpdateAsync(dto);
            return Ok(record);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var result = await _attendanceService.DeleteAsync(id);
        if (!result)
            return NotFound(new { message = "Attendance record not found" });
        return NoContent();
    }

    [HttpGet("employee/{employeeId}")]
    public async Task<ActionResult<IEnumerable<AttendanceDto>>> GetByEmployee(int employeeId)
    {
        var records = await _attendanceService.GetByEmployeeAsync(employeeId);
        return Ok(records);
    }

    [HttpGet("date/{date}")]
    public async Task<ActionResult<IEnumerable<AttendanceDto>>> GetByDate(DateTime date)
    {
        var records = await _attendanceService.GetByDateAsync(date);
        return Ok(records);
    }

    [HttpPut("clockin")]
    public async Task<ActionResult<AttendanceDto>> ClockIn([FromBody] ClockInDto dto)
    {
        try
        {
            var record = await _attendanceService.ClockInAsync(dto);
            return Ok(record);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("clockout")]
    public async Task<ActionResult<AttendanceDto>> ClockOut([FromBody] ClockOutDto dto)
    {
        try
        {
            var record = await _attendanceService.ClockOutAsync(dto);
            return Ok(record);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("today/{employeeId}")]
    public async Task<ActionResult<AttendanceDto>> GetToday(int employeeId)
    {
        var record = await _attendanceService.GetTodayAttendanceAsync(employeeId);
        if (record == null)
            return NotFound(new { message = "No attendance record for today" });
        return Ok(record);
    }
}