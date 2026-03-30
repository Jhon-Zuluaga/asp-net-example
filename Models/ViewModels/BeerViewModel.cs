using System.ComponentModel.DataAnnotations;

namespace ASP_Net.Models.ViewModels
{
    public class BeerViewModel
    {
        [Display(Name = "Nombre")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Marca")]
        public int BrandId { get; set; }
    }
}
