using TARge25Shop.Core.Dto;
using System.ComponentModel.DataAnnotations;

namespace TARge25Shop.Models.RealEstate
{
    public class RealEstateCreateUpdateViewModel
    {
        public Guid? Id { get; set; }
        public double? Area { get; set; }

        [Required(ErrorMessage = "Location is required")]
        public string? Location { get; set; }

        public int RoomNumber { get; set; }

        [Required(ErrorMessage = "BuildingType is required")]
        public string? BuildingType { get; set; }

        public List<IFormFile> Files { get; set; }
        public List<RealEstateImageViewModel> Image { get; set; }
            = new List<RealEstateImageViewModel>();
        public DateTime? CreatedAt { get; set; }
        public DateTime? ModifiedAt { get; set; }
    }
}
