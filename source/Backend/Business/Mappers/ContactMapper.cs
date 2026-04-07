using ContactService.Models;
using ContactService.Dtos;

namespace ContactService.Mappers {

    public static class ContactMappers
    {
        public static ContactDto MapToContactDto(this Contact contact)
        {
            return new ContactDto
            {
                Name = contact.Name,
                Email = contact.Email,
                Phone = contact.Phone,
            };
        }

        public static Contact MapToContact(this ContactDto contact)
        {
            return new Contact
            {
                Name = contact.Name,
                Email = contact.Email,
                Phone = contact.Phone,
            };
        }

        public static Contact MapToContact(this ContactDto contact, int id)
        {
            return new Contact
            {
                Id = id,
                Name = contact.Name,
                Email = contact.Email,
                Phone = contact.Phone,
            };
        }
    }
}