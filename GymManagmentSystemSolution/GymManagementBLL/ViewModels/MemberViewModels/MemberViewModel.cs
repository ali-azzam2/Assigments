using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.ViewModels.MemberViewModels
{
    internal class MemberViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Photo {  get; set; }
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Gender { get; set; } = null!;
        public string? PlanName { get; set; }
        public string? DateOFBirth { get; set; }
        public string? MemberShipStardDate { get; set; }
        public string? MemberShipEndDate { get; set; }
        public string? Address { get; set; }


    }

}
