namespace GymManagementDAL.Entities
{
    public class Member : GymUser
    {
        // JoinDate == CreatedAt Of BaseEntity

        public string Photo { get; set; } = null!;

        #region Relations

        #region HealthRecord
        public HealthRecord HealthRecord { get; set; } = null!;
        #endregion

        #region MemberShip
        public ICollection<MemberShip> MemberShips { get; set; } = null!;

        #endregion

        #region Session

        public ICollection<MemberSession> MemberSessions { get; set; } = null!;

        #endregion

        #endregion
    }
}
