using System.ComponentModel.DataAnnotations;

namespace ChessOpenings.Models
{
    public class Opening
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Name")]
        public string OpeningName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "PGN")]
        public string OpeningPGN { get; set; } = string.Empty;

        public Opening()
        {
        }
    }
}
