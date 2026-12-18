using FcmsPortal.Enums;
using System.ComponentModel.DataAnnotations;

namespace FcmsPortal.Models
{
    public class PublicHoliday
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Holiday name is required.")]
        [StringLength(50, ErrorMessage = "Holiday name must be 50 characters or fewer.")]
        public string Name { get; set; } = string.Empty;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public PublicHolidayStatus Status { get; set; }
    }
}
