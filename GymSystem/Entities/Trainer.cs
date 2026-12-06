using GymSystem.Entities.Enums;

namespace GymSystem.Entities
{
    public class Trainer : GymUser
    {


        public Speciality Speciality { get; set; }

        public ICollection<Session> Sessions { get; set; }

    }
}
