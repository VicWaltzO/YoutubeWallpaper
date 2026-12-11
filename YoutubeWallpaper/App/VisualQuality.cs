namespace YoutubeWallpaper.App;

// Render-size presets. YouTube remains responsible for the stream resolution.
internal static class VisualQuality
{
    public const string Auto = "auto";
    public const string Maximum = "maximum";
    public const string Economy = "economy";
    public static string Normalize(string? mode) => mode is Maximum or Economy ? mode : Auto;
    public static string Next(string mode) => mode switch
    {
        Auto => Maximum,
        Maximum => Economy,
        _ => Auto
    };
    public static string Label(string mode) => mode switch
    {
        Maximum => "Máxima",
        Economy => "Económica",
        _ => "Auto"
    };
}
