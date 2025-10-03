using Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos
{
    public class UserDto
    {
        public UserDto(User user) {
            Id = user.Id;
            FirstName = user.FirstName;
            LastName = user.LastName;
            CreatedAt = user.CreatedAt;
            UpdatedAt = user.UpdatedAt;
            Email = user.Email;

        }
        public UserDto(int id, string firstName, string lastName, DateTime createdAt, DateTime updatedAt, string email)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
            Email = email;
        }

        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string Email { get; set; }
    }
}
