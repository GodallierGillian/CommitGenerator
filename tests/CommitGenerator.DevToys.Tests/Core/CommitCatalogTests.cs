using System.Globalization;
using System.Resources;
using CommitGenerator.Core;
using CommitGenerator.Resources;

namespace CommitGenerator.Tests.Core;

/// <summary>
/// Tests of <see cref="CommitCatalog"/> and of the completeness of its translations.
/// </summary>
public sealed class CommitCatalogTests
{
    /// <summary>Cultures shipped with the extension.</summary>
    public static TheoryData<string> Cultures => new() { "en", "fr" };

    /// <summary>Gitmojis are found by shortcode (with or without colons) and by emoji, with or without U+FE0F.</summary>
    [Theory]
    [InlineData(":zap:")]
    [InlineData("zap")]
    [InlineData("⚡")]
    [InlineData("⚡️")]
    public void TryFindGitmoji_KnownValue_FindsIt(string value)
    {
        Assert.Equal(":zap:", CommitCatalog.TryFindGitmoji(value)?.Code);
    }

    /// <summary>Unknown gitmojis and types return null.</summary>
    [Fact]
    public void TryFind_UnknownValues_ReturnNull()
    {
        Assert.Null(CommitCatalog.TryFindGitmoji(":not-a-gitmoji:"));
        Assert.Null(CommitCatalog.TryFindType("feature"));
    }

    /// <summary>Every type points to an existing default gitmoji.</summary>
    [Fact]
    public void Types_DefaultGitmojis_Exist()
    {
        Assert.All(CommitCatalog.Types, t => Assert.NotNull(CommitCatalog.TryFindGitmoji(t.DefaultGitmojiCode)));
    }

    /// <summary>Every type and gitmoji has a description in each shipped language.</summary>
    [Theory]
    [MemberData(nameof(Cultures))]
    public void Descriptions_AreTranslated(string culture)
    {
        ResourceSet set = GetResourceSet(culture);
        IEnumerable<string> keys = CommitCatalog.Types.Select(t => t.ResourceKey)
            .Concat(CommitCatalog.Gitmojis.Select(g => g.ResourceKey));

        Assert.All(keys, key => Assert.False(string.IsNullOrWhiteSpace(set.GetString(key)), $"{key} missing in '{culture}'"));
    }

    /// <summary>The French resources define exactly the same keys as the default (English) ones.</summary>
    [Fact]
    public void FrenchResources_HaveSameKeysAsDefault()
    {
        static HashSet<string> Keys(ResourceSet set)
            => set.Cast<System.Collections.DictionaryEntry>().Select(e => (string)e.Key).ToHashSet();

        Assert.Equal(Keys(GetResourceSet("en")).Order(), Keys(GetResourceSet("fr")).Order());
    }

    /// <summary>The French translation is really used under a French UI culture.</summary>
    [Fact]
    public void Describe_UnderFrenchCulture_ReturnsFrench()
    {
        CultureInfo previous = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = new CultureInfo("fr-FR");
            Assert.Equal("Correction de bug", CommitCatalog.Describe(CommitCatalog.FindType("fix")));

            CultureInfo.CurrentUICulture = new CultureInfo("en-US");
            Assert.Equal("Bug fix", CommitCatalog.Describe(CommitCatalog.FindType("fix")));
        }
        finally
        {
            CultureInfo.CurrentUICulture = previous;
        }
    }

    /// <summary>
    /// Gets the resources of one culture only ("en" is the neutral, default resources), without fallback.
    /// </summary>
    private static ResourceSet GetResourceSet(string culture)
        => Strings.ResourceManager.GetResourceSet(culture == "en" ? CultureInfo.InvariantCulture : new CultureInfo(culture), createIfNotExists: true, tryParents: false)
            ?? throw new InvalidOperationException($"No resources for '{culture}'.");
}
