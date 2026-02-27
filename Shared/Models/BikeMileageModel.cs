using System.ComponentModel.DataAnnotations;

namespace MudBlazorUICRUDApp.Shared.Models
{
    public class BikeMileageModel
    {
        [Required]
        [Range(1, double.MaxValue, ErrorMessage = "Distance must be greater than 0")]
        public double Distance { get; set; }

        [Required]
        [Range(0.1, double.MaxValue, ErrorMessage = "Fuel must be greater than 0")]
        public double FuelUsed { get; set; }

        public double Mileage => FuelUsed == 0 ? 0 : Distance / FuelUsed;
    }
}
