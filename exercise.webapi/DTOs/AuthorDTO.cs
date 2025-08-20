using exercise.webapi.Models;
using System.Text.Json.Serialization;

namespace exercise.webapi.DTOs
{
    public class AuthorDTO
    {
        public AuthorDTO(string fname, string lname, string email)
        {
            FirstName = fname;
            LastName = lname;
            Email = email;
        }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
    }
}
