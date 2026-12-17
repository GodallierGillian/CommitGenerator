using System.Globalization;
using System.Text;

namespace CommitGenerator.Core;

/// <summary>Où placer un élément (gitmoji, nom du projet) dans la ligne d'en-tête.</summary>
internal enum Placement
{
    /// <summary>En début de ligne : <c>[Projet] ✨ feat: …</c></summary>
    BeforeType,

    /// <summary>Après les deux-points, compatible commitlint : <c>feat: ✨ [Projet] …</c></summary>
    AfterColon,
}

internal enum EmojiStyle
{
    /// <summary>Caractère Unicode : ✨</summary>
    Unicode,

    /// <summary>Code court : :sparkles:</summary>
    Shortcode,
}

internal enum ShellKind { Bash, PowerShell }

/// <summary>Tout ce qui est nécessaire pour composer un message de commit.</summary>
internal sealed record CommitRequest
{
    public string Type { get; init; } = "feat";
    public string Scope { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Body { get; init; } = string.Empty;
    public string Footer { get; init; } = string.Empty;
    public bool Breaking { get; init; }
    public string BreakingDescription { get; init; } = string.Empty;

    /// <summary>Nom du projet ; vide ou <c>null</c> pour ne pas l'afficher.</summary>
    public string? Project { get; init; }
    public Placement ProjectPlacement { get; init; } = Placement.BeforeType;

    /// <summary>Gitmoji à ajouter ; <c>null</c> pour ne pas en mettre.</summary>
    public Gitmoji? Gitmoji { get; init; }
    public EmojiStyle EmojiStyle { get; init; } = EmojiStyle.Unicode;
    public Placement EmojiPlacement { get; init; } = Placement.BeforeType;
}

internal static class CommitMessageBuilder
{
    public const int RecommendedHeaderLength = 72;
    public const int MaxHeaderLength = 100;

    public static string BuildHeader(CommitRequest r)
    {
        var lead = new List<string>();
        var afterColon = new List<string>();

        string project = (r.Project ?? string.Empty).Trim();
        if (project.Length > 0)
            (r.ProjectPlacement == Placement.BeforeType ? lead : afterColon).Add($"[{project}]");

        if (r.Gitmoji is not null)
        {
            string emoji = r.EmojiStyle == EmojiStyle.Shortcode ? r.Gitmoji.Code : r.Gitmoji.Emoji;
            // Début de ligne : « [Projet] ✨ feat: … » ; après « : » : « feat: ✨ [Projet] … »
            if (r.EmojiPlacement == Placement.BeforeType)
                lead.Add(emoji);
            else
                afterColon.Insert(0, emoji);
        }

        var type = new StringBuilder(r.Type.Trim());
        string scope = r.Scope.Trim();
        if (scope.Length > 0)
            type.Append('(').Append(scope).Append(')');
        if (r.Breaking)
            type.Append('!');
        type.Append(':');

        var parts = new List<string>(lead) { type.ToString() };
        parts.AddRange(afterColon);
        string description = r.Description.Trim();
        if (description.Length > 0)
            parts.Add(description);

        return string.Join(' ', parts);
    }

    public static string Build(CommitRequest r)
    {
        var sb = new StringBuilder(BuildHeader(r));

        string body = Normalize(r.Body);
        if (body.Length > 0)
            sb.Append("\n\n").Append(body);

        var footers = new List<string>();
        string breaking = r.BreakingDescription.Trim();
        if (r.Breaking && breaking.Length > 0)
            footers.Add($"BREAKING CHANGE: {breaking}");
        string footer = Normalize(r.Footer);
        if (footer.Length > 0)
            footers.Add(footer);

        if (footers.Count > 0)
            sb.Append("\n\n").Append(string.Join('\n', footers));

        return sb.ToString();
    }

    /// <summary>Nombre de caractères visibles (un emoji compte pour un).</summary>
    public static int VisibleLength(string text) => new StringInfo(text).LengthInTextElements;

    public static List<string> Validate(CommitRequest r, string header)
    {
        var warnings = new List<string>();
        string description = r.Description.Trim();

        if (description.Length == 0)
            warnings.Add("La description est obligatoire.");
        else
        {
            if (description.EndsWith('.'))
                warnings.Add("Évitez le point final dans la description.");
            if (char.IsUpper(description[0]) && !(description.Length > 1 && char.IsUpper(description[1])))
                warnings.Add("Par convention la description commence par une minuscule (ex : « ajoute… »).");
        }

        if (r.Scope.Any(char.IsWhiteSpace))
            warnings.Add("La portée (scope) ne doit pas contenir d'espace.");
        if (r.Scope.IndexOfAny(['(', ')', ':']) >= 0)
            warnings.Add("La portée (scope) ne doit pas contenir « ( », « ) » ni « : ».");
        if ((r.Project ?? string.Empty).IndexOfAny(['[', ']']) >= 0)
            warnings.Add("Le nom du projet ne doit pas contenir de crochets.");

        int length = VisibleLength(header);
        if (length > MaxHeaderLength)
            warnings.Add($"L'en-tête fait {length} caractères : au-delà de {MaxHeaderLength}, commitlint le refuse.");
        else if (length > RecommendedHeaderLength)
            warnings.Add($"L'en-tête fait {length} caractères ({RecommendedHeaderLength} maximum conseillés).");

        if (r.Breaking && r.BreakingDescription.Trim().Length == 0)
            warnings.Add("Changement cassant : décrivez-le pour générer le pied de page « BREAKING CHANGE: … » (facultatif avec « ! »).");

        return warnings;
    }

    /// <summary>Commande <c>git commit</c> équivalente, un <c>-m</c> par paragraphe.</summary>
    public static string ToGitCommand(string message, ShellKind shell)
    {
        IEnumerable<string> paragraphs = message
            .Split("\n\n", StringSplitOptions.RemoveEmptyEntries)
            .Select(p => shell == ShellKind.Bash ? QuoteBash(p) : QuotePowerShell(p));
        return "git commit " + string.Join(' ', paragraphs.Select(p => "-m " + p));
    }

    private static string QuoteBash(string text)
        => "\"" + text.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("$", "\\$").Replace("`", "\\`") + "\"";

    private static string QuotePowerShell(string text)
        => "'" + text.Replace("'", "''") + "'";

    private static string Normalize(string text)
        => text.Replace("\r\n", "\n").Replace('\r', '\n').Trim('\n', ' ', '\t');
}
