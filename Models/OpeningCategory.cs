using System.ComponentModel.DataAnnotations;

namespace ChessOpenings.Models
{
    public enum OpeningCategory
    {
        Open,
        [Display(Name = "Semi-Open")]
        SemiOpen,
        Closed,
        [Display(Name = "Semi-Closed")]
        SemiClosed,
        Flank
    }
}
