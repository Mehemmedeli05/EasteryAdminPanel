using System.ComponentModel.DataAnnotations;

namespace EasteryAdminPanel.Models
{
    public class Chef:BaseModel
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public string Specality { get; set; }
        [Required]
        public string Description { get; set; }
        public string? ImageURL { get; set; }
    }
}
