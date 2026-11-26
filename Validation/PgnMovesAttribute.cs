using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace ChessOpenings.Validation
{
    /// <summary>
    /// Loosely checks that a string looks like PGN movetext, e.g. "1. e4 e5 2. Nf3 Nc6".
    /// </summary>
    public partial class PgnMovesAttribute : ValidationAttribute
    {
        [GeneratedRegex(@"^\d+\.(\.\.)?$")]
        private static partial Regex MoveNumber();

        [GeneratedRegex(@"^([KQRBN]?[a-h]?[1-8]?x?[a-h][1-8](=[QRBN])?|O-O(-O)?)[+#]?[!?]{0,2}$")]
        private static partial Regex SanMove();

        public PgnMovesAttribute()
            : base("PGN must be a list of moves like \"1. e4 e5 2. Nf3\".")
        {
        }

        public override bool IsValid(object? value)
        {
            if (value is not string pgn || string.IsNullOrWhiteSpace(pgn))
            {
                return true;
            }

            var tokens = pgn.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            var hasMove = false;

            foreach (var raw in tokens)
            {
                var token = raw;
                var dot = token.LastIndexOf('.');
                if (dot >= 0 && dot < token.Length - 1 && char.IsDigit(token[0]))
                {
                    // handles "1.e4" written without a space
                    if (!MoveNumber().IsMatch(token[..(dot + 1)]))
                    {
                        return false;
                    }
                    token = token[(dot + 1)..];
                }

                if (MoveNumber().IsMatch(token))
                {
                    continue;
                }

                if (!SanMove().IsMatch(token))
                {
                    return false;
                }
                hasMove = true;
            }

            return hasMove;
        }
    }
}
