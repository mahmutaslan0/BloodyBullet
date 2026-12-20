namespace BloodyBullet.Editor
{
    // The letters are explained in LevelBuilder.cs. Edit a map, then run BloodyBullet > Build Levels.

    /// <summary>Mahzen: teaches shooting, executing, barrels and the key.</summary>
    class Bolum1 : LevelBuilder
    {
        protected override string SceneName => "Bolum_1";
        protected override int Weapons => 1;
        protected override string[] Hints => new[]
        {
            "WASD ile yürü, sol tıkla ateş et. Her atış kanından gider!",
            "Zayıflayan düşman parlar. Yaklaş ve E ile infaz et.",
            "Sunağa bakıp E'ye basarsan kanın dolar.",
        };
        protected override string[] Map => new[]
        {
            "...X...",
            ".c...c.",
            "..o.o..",
            ".g.b.g.",
            "..o.o..",
            "...g...",
            "   D",
            " B...b  .K.",
            " .g.g.  c.o",
            " ..b..3...A",
            " s..gB  ...",
            "   .",
            "   g",
            "   2",
            "   .",
            "   .",
            "  ...",
            "  .P.",
            "  ...",
        };
    }

    /// <summary>Katakomp: knights and shadows, key on the left, altar on the right.</summary>
    class Bolum2 : LevelBuilder
    {
        protected override string SceneName => "Bolum_2";
        protected override int Weapons => 2;
        protected override string[] Hints => new[]
        {
            "Katakomplar. Yerdeki Kan Arbaletini al.",
            "Solda anahtar, sağda kan sunağı var.",
        };
        protected override string[] Map => new[]
        {
            "     ..X..",
            "     .c.c.",
            "     o.k.o",
            "     .h.h.",
            "     b...b",
            "       D",
            " ...   .   .c.",
            " .Kk...2...h..",
            " c.h   .   .A.",
            " ...   .   ...",
            "     .....",
            "     g.B.g",
            "     ..k..",
            "     Bg..b",
            "       .",
            "       h",
            "       .",
            "       .",
            "     r..",
            "     ..P",
            "     ...",
        };
    }

    /// <summary>Taht Odası: the boss arena.</summary>
    class Bolum3 : LevelBuilder
    {
        protected override string SceneName => "Bolum_3";
        protected override int Weapons => 3;
        protected override string[] Hints => new[]
        {
            "Baş Kültist ileride. Fıçıları ve sütunları kullan.",
        };
        protected override string[] Map => new[]
        {
            "...X...",
            ".......",
            "o.....o",
            "b..M..b",
            "..o.o..",
            "A.....A",
            "o.....o",
            "b.....b",
            ".......",
            "   .",
            "   .",
            "   .",
            "  ...",
            "  .P.",
        };
    }
}
