using Contactly.Data;
using Contactly.Models;
using Contactly.Models.Domian;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Contactly.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ContactsController : ControllerBase
    {
        private readonly ContactlyDbContext dbContext;

        public ContactsController(ContactlyDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult GetAllContacts()
        {
            var contact = dbContext.Contacts.ToList();
            
            return Ok(contact);
        }


        [HttpPost]
        public IActionResult AddContact(ContactsDTO contact)
        {
            var modelContact = new Contact
            {
                Id = Guid.NewGuid(),
                Name = contact.Name,
                Email = contact.Email,
                Phone = contact.Phone,
                Favorite = contact.Favorite
            };

            dbContext.Contacts.Add(modelContact);
            dbContext.SaveChanges();

            return Ok(modelContact);
        }

        [HttpDelete]
        [Route("{id:guid}")]
        public IActionResult DeleteContact(Guid id)
        {
            var contact = dbContext.Contacts.Find(id);

            if(contact != null)
            {
                dbContext.Contacts.Remove(contact);
                dbContext.SaveChanges();
            }

            return Ok();
        }
    }
}
