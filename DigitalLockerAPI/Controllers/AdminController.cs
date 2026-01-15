using Microsoft.AspNetCore.Mvc;
using DigitalLockerAPI.Data;

namespace DigitalLockerAPI.Controllers
{
    [ApiController]
    [Route("api/admin")]
    public class AdminController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPut("approve/{id}")]
        public IActionResult Approve(int id)
        {
            var doc = _context.Documents.Find(id);
            doc.Status = "Verified"; // 🟢
            _context.SaveChanges();
            return Ok("Document Verified");
        }

        [HttpPut("reject/{id}")]
        public IActionResult Reject(int id)
        {
            var doc = _context.Documents.Find(id);
            doc.Status = "Rejected"; // 🔴
            _context.SaveChanges();
            return Ok("Document Rejected");
        }
    }
}
