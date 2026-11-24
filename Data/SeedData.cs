using ChessOpenings.Models;
using Microsoft.EntityFrameworkCore;

namespace ChessOpenings.Data;

public static class SeedData
{
    public static void Initialize(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        context.Database.Migrate();

        if (context.Opening.Any())
        {
            return;
        }

        context.Opening.AddRange(
            new Opening { OpeningName = "Italian Game", EcoCode = "C50", Category = OpeningCategory.Open, OpeningPGN = "1. e4 e5 2. Nf3 Nc6 3. Bc4" },
            new Opening { OpeningName = "Ruy Lopez", EcoCode = "C60", Category = OpeningCategory.Open, OpeningPGN = "1. e4 e5 2. Nf3 Nc6 3. Bb5" },
            new Opening { OpeningName = "Sicilian Defense", EcoCode = "B20", Category = OpeningCategory.SemiOpen, OpeningPGN = "1. e4 c5" },
            new Opening { OpeningName = "French Defense", EcoCode = "C00", Category = OpeningCategory.SemiOpen, OpeningPGN = "1. e4 e6" },
            new Opening { OpeningName = "Caro-Kann Defense", EcoCode = "B10", Category = OpeningCategory.SemiOpen, OpeningPGN = "1. e4 c6" },
            new Opening { OpeningName = "Queen's Gambit", EcoCode = "D06", Category = OpeningCategory.Closed, OpeningPGN = "1. d4 d5 2. c4" },
            new Opening { OpeningName = "King's Indian Defense", EcoCode = "E60", Category = OpeningCategory.SemiClosed, OpeningPGN = "1. d4 Nf6 2. c4 g6" },
            new Opening { OpeningName = "English Opening", EcoCode = "A10", Category = OpeningCategory.Flank, OpeningPGN = "1. c4" }
        );

        context.SaveChanges();
    }
}
