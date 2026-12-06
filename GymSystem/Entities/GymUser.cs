using GymSystem.Entities.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymSystem.Entities
{
    public class GymUser : BaseEntity<int>
    {

        public string Name { get; set; }
        public string Email { get; set; }
        public string phone { get; set; }
        public DateTime DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        [NotMapped]
        public Address Address { get; set; }

    }
}
