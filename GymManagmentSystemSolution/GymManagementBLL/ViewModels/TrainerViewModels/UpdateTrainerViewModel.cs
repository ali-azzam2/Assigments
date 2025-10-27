using GymManagementDAL.Entities.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.ViewModels.TrainerViewModels
{
    internal class UpdateTrainerViewModel
    {
        public string Name { get; set; } = null!;
        [Required(ErrorMessage = "Email Is Required")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "Email Must Be Between 2 And 50 Char")]
        [DataType(DataType.EmailAddress)] // UI HINT  -> will suggest Emails
        [EmailAddress(ErrorMessage = "Invalid Email Format")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Phone Is Required")]
        [Phone(ErrorMessage = "Invalid Phone Format")]
        [RegularExpression(@"(010|011|012|015)\d{8}", ErrorMessage = "Phone Number Must Be Valid Egyption Phone Number")] // \d meaning digit
        [DataType(DataType.PhoneNumber)] // UI Hint -> will Suggest Phones
        public string Phone { get; set; } = null!;

        [Required(ErrorMessage = "Building Number Is Required")]
        [Range(1, 9999, ErrorMessage = "Building Number Must be between 1 and 9999")]
        public int BuildingNumber { get; set; }

        [Required(ErrorMessage = "Street Is Required")]
        [StringLength(30, MinimumLength = 2, ErrorMessage = "Street Must Be Between 2 And 30 Char")]
        public string Street { get; set; } = null!;

        [Required(ErrorMessage = "City Is Required")]
        [StringLength(30, MinimumLength = 2, ErrorMessage = "City Must Be Between 2 And 30 Char")]
        [RegularExpression(@"^[a-zA-z\s]+$", ErrorMessage = "City Can Contains Only Letters And Spaces")]
        public string City { get; set; } = null!;


        [Required(ErrorMessage = "Speciality Is Required")]
        [EnumDataType(typeof(Specialities))]
        public Specialities Specialities { get; set; }
    }
}
