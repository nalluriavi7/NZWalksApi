using System.ComponentModel.DataAnnotations;

namespace NZWalks.API.Models.DTOs
{
    public class UpdateRegionRequestDto
    {

        [Required]
        [MinLength(3, ErrorMessage = "code should be 3 characters minimum")]
        [MaxLength(3, ErrorMessage = "code should be 3 characters maximum")]
        public string Code { get; set; }

        [Required]
        [MaxLength(100, ErrorMessage = "name should be 3 characters maximum")]
        public string Name { get; set; }

        public string? RegionImageUrl { get; set; }
    }
}
