using leadFlows.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace leadFlows.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeadsController : ControllerBase
    {
        private static List<Lead> leads = new List<Lead>()
        {
            new Lead { Id = 1, Name = "John Doe", Email = "abc@email.com", Phone = "1234567890", Company = "ABC Inc." },
            new Lead { Id = 2, Name = "Jane Smith", Email = "sdf@email.com", Phone = "0987654321", Company = "XYZ Ltd." }
        };

        [HttpGet]
        public ActionResult<List<Lead>> GetLeads()
        {
            return Ok(leads);
        }

        [HttpGet("{id}")]
        public ActionResult<Lead> GetLeadById(int id)
        {
            var book = leads.FirstOrDefault(x => x.Id == id);
            if (book == null)
            {
                return NotFound();
            }
            return Ok(book);
        }

        [HttpPost]
        public ActionResult<Lead> AddLead(Lead newLead)
        {
            var leadExist = leads.Any(x => x.Id == newLead.Id);
            if (newLead == null || leadExist)
                return BadRequest();

            leads.Add(newLead);
            return CreatedAtAction(nameof(GetLeadById), new { id = newLead.Id }, newLead);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateLead(int id, Lead updatedLead)
        {
            var existingLead = leads.FirstOrDefault(x => x.Id == id);
            if (existingLead == null)
            {
                return NotFound();
            }

            existingLead.Name = updatedLead.Name;
            existingLead.Email = updatedLead.Email;
            existingLead.Phone = updatedLead.Phone;
            existingLead.Company = updatedLead.Company;

            return NoContent();
        }
    }
}
