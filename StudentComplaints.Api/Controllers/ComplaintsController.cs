using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentComplaints.Api.Models;

namespace StudentComplaints.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ComplaintsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<Complaint>>> GetAll() =>
        await db.Complaints.ToListAsync();

    [HttpPost]
    public async Task<ActionResult<Complaint>> Add(Complaint complaint)
    {
        db.Complaints.Add(complaint);
        await db.SaveChangesAsync();
        return Ok(complaint);
    }

    [HttpPut("{id}/status")]
    public async Task<ActionResult<Complaint>> UpdateStatus(int id, [FromBody] ComplaintStatus status)
    {
        if (!Enum.IsDefined(status)) return BadRequest();

        var complaint = await db.Complaints.FindAsync(id);
        if (complaint is null) return NotFound();

        complaint.Status = status;
        await db.SaveChangesAsync();
        return complaint;
    }
}