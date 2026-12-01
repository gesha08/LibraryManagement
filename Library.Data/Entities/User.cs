using Microsoft.AspNetCore.Identity;

namespace Library.Data.Entities
{
    public class User : IdentityUser
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public Reader Reader { get; set; }
    }
}
