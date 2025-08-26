using System.ComponentModel.DataAnnotations;

namespace ABC.API.Dtos
{
    public class CustomerCreateDto
    {
        [Required, StringLength(100)]
        public string FirstName { get; set; } = "";

        [Required, StringLength(100)]
        public string LastName { get; set; } = "";

        [Required, EmailAddress, StringLength(200)]
        public string Email { get; set; } = "";
    }
}
