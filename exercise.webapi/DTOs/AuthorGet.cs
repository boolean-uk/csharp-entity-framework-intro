using exercise.webapi.Models;
using System.Text.Json.Serialization;

namespace exercise.webapi.DTOs
{
    public class AuthorGet
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
    }
}
