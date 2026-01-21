using System.ComponentModel.DataAnnotations;

namespace EasteryAdminPanel.Areas.AdminPanel.ViewModel
{
    public class CreateVM
    {
        [Required]
        public string name { get; set; }
        [Required]
        public string specality { get; set; }
        [Required]
        public string description { get; set; }
        public string? imageURL { get; set; }

        public IFormFile? imageFile { get; set; }
    }
}
