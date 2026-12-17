using System.Globalization;
using CommitGenerator.Models;
using CommitGenerator.Resources;

namespace CommitGenerator.Core;

/// <summary>
/// Catalog of the supported commit types and gitmojis, with their localized descriptions.
/// </summary>
internal static class CommitCatalog
{
    /// <summary>
    /// Types of the Angular / commitlint convention (config-conventional), with their default gitmoji.
    /// </summary>
    public static readonly CommitType[] Types =
    [
        new("feat", ":sparkles:"),
        new("fix", ":bug:"),
        new("docs", ":memo:"),
        new("style", ":art:"),
        new("refactor", ":recycle:"),
        new("perf", ":zap:"),
        new("test", ":white_check_mark:"),
        new("build", ":package:"),
        new("ci", ":construction_worker:"),
        new("chore", ":wrench:"),
        new("revert", ":rewind:"),
    ];

    /// <summary>
    /// Gitmojis listed on https://gitmoji.dev.
    /// </summary>
    public static readonly Gitmoji[] Gitmojis =
    [
        new("✨", ":sparkles:"),
        new("🐛", ":bug:"),
        new("🚑️", ":ambulance:"),
        new("🩹", ":adhesive_bandage:"),
        new("📝", ":memo:"),
        new("🎨", ":art:"),
        new("♻️", ":recycle:"),
        new("⚡️", ":zap:"),
        new("✅", ":white_check_mark:"),
        new("🧪", ":test_tube:"),
        new("📦️", ":package:"),
        new("👷", ":construction_worker:"),
        new("💚", ":green_heart:"),
        new("🔧", ":wrench:"),
        new("🔨", ":hammer:"),
        new("⏪️", ":rewind:"),
        new("🔥", ":fire:"),
        new("🚀", ":rocket:"),
        new("💄", ":lipstick:"),
        new("🎉", ":tada:"),
        new("🔒️", ":lock:"),
        new("🔐", ":closed_lock_with_key:"),
        new("🔖", ":bookmark:"),
        new("🚨", ":rotating_light:"),
        new("🚧", ":construction:"),
        new("⬇️", ":arrow_down:"),
        new("⬆️", ":arrow_up:"),
        new("📌", ":pushpin:"),
        new("📈", ":chart_with_upwards_trend:"),
        new("➕", ":heavy_plus_sign:"),
        new("➖", ":heavy_minus_sign:"),
        new("🌐", ":globe_with_meridians:"),
        new("✏️", ":pencil2:"),
        new("💩", ":poop:"),
        new("🔀", ":twisted_rightwards_arrows:"),
        new("👽️", ":alien:"),
        new("🚚", ":truck:"),
        new("📄", ":page_facing_up:"),
        new("💥", ":boom:"),
        new("🍱", ":bento:"),
        new("♿️", ":wheelchair:"),
        new("💡", ":bulb:"),
        new("🍻", ":beers:"),
        new("💬", ":speech_balloon:"),
        new("🗃️", ":card_file_box:"),
        new("🔊", ":loud_sound:"),
        new("🔇", ":mute:"),
        new("👥", ":busts_in_silhouette:"),
        new("🚸", ":children_crossing:"),
        new("🏗️", ":building_construction:"),
        new("📱", ":iphone:"),
        new("🤡", ":clown_face:"),
        new("🥚", ":egg:"),
        new("🙈", ":see_no_evil:"),
        new("📸", ":camera_flash:"),
        new("⚗️", ":alembic:"),
        new("🔍️", ":mag:"),
        new("🏷️", ":label:"),
        new("🌱", ":seedling:"),
        new("🚩", ":triangular_flag_on_post:"),
        new("🥅", ":goal_net:"),
        new("💫", ":dizzy:"),
        new("🗑️", ":wastebasket:"),
        new("🛂", ":passport_control:"),
        new("🧐", ":monocle_face:"),
        new("⚰️", ":coffin:"),
        new("👔", ":necktie:"),
        new("🩺", ":stethoscope:"),
        new("🧱", ":bricks:"),
        new("🧑‍💻", ":technologist:"),
        new("💸", ":money_with_wings:"),
        new("🧵", ":thread:"),
        new("🦺", ":safety_vest:"),
        new("✈️", ":airplane:"),
        new("🦖", ":t-rex:"),
    ];

    /// <summary>
    /// Finds a commit type by name (case insensitive).
    /// </summary>
    /// <param name="name">Type keyword, e.g. <c>feat</c>.</param>
    /// <returns>The matching type, or <c>null</c> when it is unknown.</returns>
    public static CommitType? TryFindType(string? name)
        => Types.FirstOrDefault(t => string.Equals(t.Name, name?.Trim(), StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// Finds a commit type by name, falling back to the first type (<c>feat</c>) when it is unknown.
    /// </summary>
    /// <param name="name">Type keyword, e.g. <c>feat</c>.</param>
    /// <returns>The matching type, or <c>feat</c>.</returns>
    public static CommitType FindType(string? name) => TryFindType(name) ?? Types[0];

    /// <summary>
    /// Finds a gitmoji from its shortcode (<c>:sparkles:</c>, colons optional) or its Unicode emoji.
    /// The emoji variation selector (U+FE0F) is ignored, so ⚡ and ⚡️ both match.
    /// </summary>
    /// <param name="codeOrEmoji">Shortcode or emoji.</param>
    /// <returns>The matching gitmoji, or <c>null</c> when it is unknown.</returns>
    public static Gitmoji? TryFindGitmoji(string? codeOrEmoji)
    {
        string value = (codeOrEmoji ?? string.Empty).Trim();
        if (value.Length == 0)
            return null;

        string code = value.StartsWith(':') ? value : $":{value}:";
        string emoji = StripVariationSelector(value);
        return Gitmojis.FirstOrDefault(g =>
            string.Equals(g.Code, code, StringComparison.OrdinalIgnoreCase)
            || StripVariationSelector(g.Emoji) == emoji);
    }

    /// <summary>
    /// Finds a gitmoji, falling back to the first one (✨) when it is unknown.
    /// </summary>
    /// <param name="codeOrEmoji">Shortcode or emoji.</param>
    /// <returns>The matching gitmoji, or ✨.</returns>
    public static Gitmoji FindGitmoji(string? codeOrEmoji) => TryFindGitmoji(codeOrEmoji) ?? Gitmojis[0];

    /// <summary>
    /// Gets the gitmoji suggested for a commit type.
    /// </summary>
    /// <param name="type">Commit type.</param>
    /// <returns>Its default gitmoji.</returns>
    public static Gitmoji DefaultGitmojiFor(CommitType type) => FindGitmoji(type.DefaultGitmojiCode);

    /// <summary>
    /// Gets the localized description of a commit type, in the current UI culture.
    /// </summary>
    /// <param name="type">Commit type.</param>
    /// <returns>The description, or the type name when no translation exists.</returns>
    public static string Describe(CommitType type) => Localize(type.ResourceKey, type.Name);

    /// <summary>
    /// Gets the localized description of a gitmoji, in the current UI culture.
    /// </summary>
    /// <param name="gitmoji">Gitmoji.</param>
    /// <returns>The description, or the shortcode when no translation exists.</returns>
    public static string Describe(Gitmoji gitmoji) => Localize(gitmoji.ResourceKey, gitmoji.Code);

    /// <summary>
    /// Reads a string from the resources, using <paramref name="fallback"/> when the key is missing.
    /// </summary>
    private static string Localize(string key, string fallback)
        => Strings.ResourceManager.GetString(key, CultureInfo.CurrentUICulture) ?? fallback;

    /// <summary>
    /// Removes the emoji presentation selector (U+FE0F) so that emojis compare regardless of it.
    /// </summary>
    private static string StripVariationSelector(string text) => text.Replace("\uFE0F", string.Empty);
}
