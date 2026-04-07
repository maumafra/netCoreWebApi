using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ContactService.ApplicationDbContext;
using ContactService.Dtos;
using ContactService.Mappers;
using ContactService.Models;

namespace ContactService.Controllers {

    [Route("api/[controller]")]
    [ApiController]
    public class ContactController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ContactController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Contact>>> GetContacts()
        {
            return await _context.Contacts.ToListAsync();
        }

        [HttpGet("{Id}")]
        public async Task<ActionResult<ContactDto>> GetContactById(int Id)
        {
            var contact = await _context.Contacts.FindAsync(Id);
            if (contact == null) {
                return NotFound();
            }
            return contact.MapToContactDto();
        }

        [HttpPost]
        public async Task<ActionResult<ContactDto>> PostContact(ContactDto contactDto)
        {
            var contact = contactDto.MapToContact();
            _context.Contacts.Add(contact);
            await _context.SaveChangesAsync();
            return CreatedAtAction("GetContactById", new {Id = contact.Id}, contactDto);
        }

        [HttpPut("{Id}")]
        public async Task<IActionResult> PutContact(int Id, ContactDto contactDto)
        {
            if (!ContactExists(Id)) {
                return NotFound();
            }
            var contact = contactDto.MapToContact(Id);
            _context.Entry(contact).State = EntityState.Modified;
            try{
                await _context.SaveChangesAsync();
            } catch(DbUpdateConcurrencyException) {
                throw;
            }
            return NoContent();
        }

        [HttpDelete("{Id}")]
        public async Task<IActionResult> DeleteContact(int Id)
        {
            var contact = await _context.Contacts.FindAsync(Id);
            if (contact == null) {
                return NotFound();
            }
            _context.Contacts.Remove(contact);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private bool ContactExists(int Id) {
            return _context.Contacts.Any(c => c.Id == Id);
        }
    }

}