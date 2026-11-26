using System.ComponentModel.DataAnnotations;
using ChessOpenings.Validation;

namespace ChessOpenings.Models
{
    public class Opening
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Name")]
        public string OpeningName { get; set; } = string.Empty;

        [StringLength(3)]
        [RegularExpression(@"^[A-E][0-9]{2}$", ErrorMessage = "ECO code must be a letter A-E followed by two digits, e.g. C50.")]
        [Display(Name = "ECO")]
        public string? EcoCode { get; set; }

        public OpeningCategory? Category { get; set; }

        [StringLength(1000)]
        [DataType(DataType.MultilineText)]
        public string? Description { get; set; }

        [Required]
        [PgnMoves]
        [Display(Name = "PGN")]
        public string OpeningPGN { get; set; } = string.Empty;

        public Opening()
        {
        }
    }
}
