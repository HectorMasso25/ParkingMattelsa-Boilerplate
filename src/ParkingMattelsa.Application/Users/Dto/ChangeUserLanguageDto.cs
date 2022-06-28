using System.ComponentModel.DataAnnotations;

namespace ParkingMattelsa.Users.Dto
{
    public class ChangeUserLanguageDto
    {
        [Required]
        public string LanguageName { get; set; }
    }
}