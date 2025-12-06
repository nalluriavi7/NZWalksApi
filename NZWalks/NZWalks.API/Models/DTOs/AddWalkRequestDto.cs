using System.ComponentModel.DataAnnotations;

namespace NZWalks.API.Models.DTOs
{
    public class AddWalkRequestDto
    {
  
        [Required]
        [MaxLength(100, ErrorMessage = "name should be 100 characters maximum")]
        public string Name { get; set; }

        [Required]
        [MaxLength(1000, ErrorMessage = "description should be 1000 characters maximum")]
        public string Description { get; set; }

        [Required]
        [Range(0, 50, ErrorMessage = "length should be  0 to 50")]
        public double LengthInkm { get; set; }
        public string? WalkImageUrl { get; set; }

        [Required]
        public Guid DifficultyId { get; set; }

        [Required]
        public Guid RegionId { get; set; }

    }
}
