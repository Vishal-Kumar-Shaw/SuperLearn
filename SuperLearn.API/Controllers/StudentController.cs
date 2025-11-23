using Microsoft.AspNetCore.Mvc;
using SuperLearn.Infrastructure.Data;
using SuperLearn.Domain.Entities;

[ApiController]
[Route("api/[controller]")]
public class StudentController : ControllerBase
{
    private readonly AppDbContext _db;

    public StudentController(AppDbContext db)
    {
        _db = db;
    }

    [HttpPost]
    public async Task<IActionResult> Add(Student s)
    {
        _db.Students.Add(s);
        await _db.SaveChangesAsync();
        return Ok(s);
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_db.Students.ToList());
    }
}
