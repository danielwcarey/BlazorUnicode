namespace BlazorUnicode.Models;

public sealed record UnicodeCollection(string Name, string Symbol, string Path, List<UnicodeCharacterGroup> Groups)
{
    public static IReadOnlyList<UnicodeCollection> All { get; } =
    [
        new("Ancient alphabets", "𓀀", "collections/ancient-alphabets", UnicodeCharacterGroup.AncientAlphabets),
        new("Arrows", "↗", "list_arrows", UnicodeCharacterGroup.Arrows),
        new("Boxes", "▦", "list_boxes", UnicodeCharacterGroup.BoxDrawings),
        new("Dingbats", "✳", "list_dingbats", UnicodeCharacterGroup.Dingbats),
        new("Emoticons", "☺", "list_emoticons", UnicodeCharacterGroup.Emoticons),
        new("Games", "♞", "list_games", UnicodeCharacterGroup.Games),
        new("Geometric", "◇", "list_geometric", UnicodeCharacterGroup.Geometric),
        new("Languages", "文", "collections/languages", UnicodeCharacterGroup.Languages),
        new("Letters", "Aa", "list_letters", UnicodeCharacterGroup.Letters),
        new("Map symbols", "⌖", "list_mapsymbols", UnicodeCharacterGroup.MapSymbols),
        new("Mathematical", "∑", "collections/mathematical", UnicodeCharacterGroup.Mathematical),
        new("Miscellaneous symbols", "☼", "collections/miscellaneous-symbols", UnicodeCharacterGroup.MiscellaneousSymbols),
        new("Music", "♫", "collections/music", UnicodeCharacterGroup.Music),
        new("Punctuation", "“", "list_punctuation", UnicodeCharacterGroup.Punctuation),
        new("Super / sub-scripts", "x²", "list_supersubscripts", UnicodeCharacterGroup.SuperSubScripts)
    ];
}
