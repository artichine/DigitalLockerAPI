using Microsoft.AspNetCore.Mvc;
using DigitalLockerAPI.Data;
using DigitalLockerAPI.Models;

namespace DigitalLockerAPI.Controllers
{
    [ApiController]
    [Route("api/document")]
    public class DocumentController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DocumentController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("upload")]
        public IActionResult Upload(Document doc)
        {
            doc.Status = "Pending"; // 🟡
            _context.Documents.Add(doc);
            _context.SaveChanges();
            return Ok("Document uploaded. Status = Pending");
        }
    }
}
