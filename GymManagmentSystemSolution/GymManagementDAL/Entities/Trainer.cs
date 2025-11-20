using GymManagementDAL.Entities.Enums;

namespace GymManagementDAL.Entities
{
    public class Trainer : GymUser
    {
        //  HireDate == CreatedAt in BaseEntity
        public Specialties Specialties { get; set; }

        public ICollection<Session> Sessions { get; set; } = null!;
    }
}
