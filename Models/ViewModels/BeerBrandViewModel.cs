using Microsoft.AspNetCore.Mvc;

namespace ASP_Net.Models.ViewModels
{
    public class BeerBrandViewModel 
    {
        public string Name { get; set; }
        public string Brand { get; set; } = string.Empty;
    }
}
