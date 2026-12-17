using System.ComponentModel.Composition;
using DevToys.Api;
using CommitGenerator.Core;
using static DevToys.Api.GUI;

namespace CommitGenerator;

[Export(typeof(IGuiTool))]
[Name("CommitGenerator")]
[ToolDisplayInformation(
    IconFontName = Icons.Font,
    IconGlyph = Icons.Code,
    GroupName = PredefinedCommonToolGroupNames.Generators,
    ResourceManagerAssemblyIdentifier = nameof(CommitGeneratorAssemblyIdentifier),
    ResourceManagerBaseName = Strings.BaseName,
    ShortDisplayTitleResourceName = Strings.ShortDisplayTitle,
    LongDisplayTitleResourceName = Strings.LongDisplayTitle,
    DescriptionResourceName = Strings.Description,
    AccessibleNameResourceName = Strings.AccessibleName,
    SearchKeywordsResourceName = Strings.SearchKeywords)]
internal sealed class CommitGeneratorGui : IGuiTool, IDisposable
{
    // ---------------------------------------------------------------- Paramètres mémorisés

    private static readonly SettingDefinition<string> LastProjectSetting
        = new(name: $"{nameof(CommitGeneratorGui)}.LastProject", defaultValue: string.Empty);

    private static readonly SettingDefinition<string> LastTypeSetting
        = new(name: $"{nameof(CommitGeneratorGui)}.LastType", defaultValue: "feat");

    private static readonly SettingDefinition<bool> IncludeProjectSetting
        = new(name: $"{nameof(CommitGeneratorGui)}.IncludeProject", defaultValue: true);

    private static readonly SettingDefinition<bool> AutoRememberSetting
        = new(name: $"{nameof(CommitGeneratorGui)}.AutoRemember", defaultValue: true);

    private static readonly SettingDefinition<bool> UseGitmojiSetting
        = new(name: $"{nameof(CommitGeneratorGui)}.UseGitmoji", defaultValue: true);

    private static readonly SettingDefinition<Placement> ProjectPlacementSetting
        = EnumSetting($"{nameof(CommitGeneratorGui)}.ProjectPlacement", Placement.BeforeType);

    private static readonly SettingDefinition<Placement> EmojiPlacementSetting
        = EnumSetting($"{nameof(CommitGeneratorGui)}.EmojiPlacement", Placement.BeforeType);

    private static readonly SettingDefinition<EmojiStyle> EmojiStyleSetting
        = EnumSetting($"{nameof(CommitGeneratorGui)}.EmojiStyle", EmojiStyle.Unicode);

    private static SettingDefinition<T> EnumSetting<T>(string name, T defaultValue) where T : struct, Enum
        => new(
            name: name,
            defaultValue: defaultValue,
            serialize: v => v.ToString(),
            deserialize: s => Enum.TryParse(s, out T v) ? v : defaultValue);

    // ---------------------------------------------------------------- Contrôles

    private readonly ISettingsProvider _settings;
    private readonly IClipboard _clipboard;
    private readonly ProjectStore _projects;

    private readonly IUISingleLineTextInput _projectInput = SingleLineTextInput("gc-project");
    private readonly IUIDropDownButton _projectsMenu = DropDownButton("gc-projects-menu");
    private readonly IUISelectDropDownList _typeList = SelectDropDownList("gc-type");
    private readonly IUISelectDropDownList _gitmojiList = SelectDropDownList("gc-gitmoji");
    private readonly IUISetting _gitmojiSetting = Setting("gc-gitmoji-setting");
    private readonly IUISingleLineTextInput _scopeInput = SingleLineTextInput("gc-scope");
    private readonly IUISingleLineTextInput _descriptionInput = SingleLineTextInput("gc-description");
    private readonly IUISwitch _breakingSwitch = Switch("gc-breaking");
    private readonly IUISingleLineTextInput _breakingInput = SingleLineTextInput("gc-breaking-text");
    private readonly IUIMultiLineTextInput _bodyInput = MultiLineTextInput("gc-body");
    private readonly IUIMultiLineTextInput _footerInput = MultiLineTextInput("gc-footer");
    private readonly IUIInfoBar _warningBar = InfoBar("gc-warnings");
    private readonly IUIInfoBar _noticeBar = InfoBar("gc-notice");
    private readonly IUIMultiLineTextInput _output = MultiLineTextInput("gc-output");

    // ---------------------------------------------------------------- État

    private CommitType _type = Catalog.Types[0];
    private Gitmoji _gitmoji = Catalog.Gitmojis[0];
    private string _project = string.Empty;
    private string _scope = string.Empty;
    private string _description = string.Empty;
    private bool _breaking;
    private string _breakingText = string.Empty;
    private string _body = string.Empty;
    private string _footer = string.Empty;
    private string _message = string.Empty;

    private UIToolView? _view;
    private CancellationTokenSource? _noticeCts;

    [ImportingConstructor]
    public CommitGeneratorGui(ISettingsProvider settings, IClipboard clipboard)
    {
        _settings = settings;
        _clipboard = clipboard;
        _projects = new ProjectStore(settings);
    }

    public UIToolView View => _view ??= BuildView();

    public void OnDataReceived(string dataTypeName, object? parsedData)
    {
    }

    public void Dispose()
    {
        _noticeCts?.Cancel();
        _noticeCts?.Dispose();
    }

    // ---------------------------------------------------------------- Construction de la vue

    private UIToolView BuildView()
    {
        _type = Catalog.FindType(_settings.GetSetting(LastTypeSetting));
        _gitmoji = Catalog.FindGitmoji(_type.DefaultGitmojiCode);
        _project = _settings.GetSetting(LastProjectSetting);

        // --- Options (repliées par défaut)
        IUIElement options = SettingGroup("gc-options")
            .Title("Options du message")
            .Description("Nom du projet, gitmoji et position de chaque élément dans l'en-tête.")
            .WithSettings(
                Setting("gc-opt-project")
                    .Title("Ajouter le nom du projet")
                    .Description("Insère « [Projet] » dans l'en-tête du commit.")
                    .Handle(_settings, IncludeProjectSetting, _ => Refresh()),
                Setting("gc-opt-project-placement")
                    .Title("Position du projet")
                    .Handle(
                        _settings,
                        ProjectPlacementSetting,
                        _ => Refresh(),
                        Item("Au début : [Projet] feat: …", Placement.BeforeType),
                        Item("Après les deux-points : feat: [Projet] …", Placement.AfterColon)),
                Setting("gc-opt-remember")
                    .Title("Mémoriser le projet lors de la copie")
                    .Description("Ajoute automatiquement le projet à la liste quand vous copiez le message.")
                    .Handle(_settings, AutoRememberSetting, _ => { }),
                Setting("gc-opt-gitmoji")
                    .Title("Ajouter un gitmoji")
                    .Description("Emoji choisi automatiquement selon le type (modifiable). Voir gitmoji.dev.")
                    .Handle(_settings, UseGitmojiSetting, _ => Refresh()),
                Setting("gc-opt-emoji-style")
                    .Title("Format du gitmoji")
                    .Handle(
                        _settings,
                        EmojiStyleSetting,
                        _ => Refresh(),
                        Item("Emoji Unicode : ✨", EmojiStyle.Unicode),
                        Item("Code court : :sparkles:", EmojiStyle.Shortcode)),
                Setting("gc-opt-emoji-placement")
                    .Title("Position du gitmoji")
                    .Description("« Après les deux-points » garde un en-tête 100 % Conventional Commits (commitlint).")
                    .Handle(
                        _settings,
                        EmojiPlacementSetting,
                        _ => Refresh(),
                        Item("Au début : ✨ feat: …", Placement.BeforeType),
                        Item("Après les deux-points : feat: ✨ …", Placement.AfterColon)));

        // --- Projet
        _projectInput
            .Title("Projet")
            .CommandBarExtraContent(
                Stack()
                    .Horizontal()
                    .SmallSpacing()
                    .WithChildren(
                        _projectsMenu.Text("Projets").Icon(Icons.Font, Icons.History),
                        Button("gc-project-save").Icon(Icons.Font, Icons.Save).Text("Mémoriser").OnClick(OnRememberProject),
                        Button("gc-project-delete").Icon(Icons.Font, Icons.Delete).Text("Oublier").OnClick(OnForgetProject)))
            .Text(_project)
            .OnTextChanged(OnProjectChanged);
        RefreshProjectsMenu();

        // --- Type et gitmoji
        _typeList
            .WithItems(Catalog.Types.Select(t => Item($"{t.Name}  —  {t.Description}", t)).ToArray())
            .Select(Array.IndexOf(Catalog.Types, _type))
            .OnItemSelected(OnTypeSelected);

        _gitmojiList
            .WithItems(Catalog.Gitmojis.Select(g => Item($"{g.Emoji}   {g.Code}  —  {g.Description}", g)).ToArray())
            .Select(Array.IndexOf(Catalog.Gitmojis, _gitmoji))
            .OnItemSelected(OnGitmojiSelected);

        _gitmojiSetting
            .Title("Gitmoji")
            .Description("Proposé selon le type ; choisissez-en un autre si besoin.")
            .InteractiveElement(_gitmojiList);

        // --- Contenu
        _scopeInput
            .Title("Portée (scope) — facultative, ex : api, ui, auth")
            .OnTextChanged(t => { _scope = t; Refresh(); });

        _descriptionInput
            .Title("Description — courte, à l'impératif, sans point final")
            .OnTextChanged(t => { _description = t; Refresh(); });

        _breakingSwitch
            .OnText("Oui")
            .OffText("Non")
            .OnToggle(OnBreakingToggled);

        _breakingInput
            .Title("Description du changement cassant (pied de page « BREAKING CHANGE: »)")
            .OnTextChanged(t => { _breakingText = t; Refresh(); })
            .Hide();

        _bodyInput
            .Title("Corps — facultatif : le pourquoi et le comment")
            .AlwaysWrap()
            .OnTextChanged(t => { _body = t; Refresh(); });

        _footerInput
            .Title("Pied de page — facultatif, ex : Closes #123, Refs: #45, Co-authored-by: …")
            .OnTextChanged(t => { _footer = t; Refresh(); });

        // --- Résultat
        _warningBar.Warning().NonClosable().Title("À vérifier");
        _noticeBar.Success().Closable();

        _output
            .ReadOnly()
            .AlwaysWrap()
            .CommandBarExtraContent(
                Stack()
                    .Horizontal()
                    .SmallSpacing()
                    .WithChildren(
                        Button("gc-copy").AccentAppearance().Icon(Icons.Font, Icons.Copy).Text("Copier le message").OnClick(OnCopyMessageAsync),
                        DropDownButton("gc-copy-command")
                            .Icon(Icons.Font, Icons.Code)
                            .Text("Commande git")
                            .WithMenuItems(
                                DropDownMenuItem("gc-cmd-bash").Text("Copier pour Bash / Git Bash / zsh").OnClick(() => OnCopyCommandAsync(ShellKind.Bash)),
                                DropDownMenuItem("gc-cmd-ps").Text("Copier pour PowerShell").OnClick(() => OnCopyCommandAsync(ShellKind.PowerShell))),
                        Button("gc-reset").Icon(Icons.Font, Icons.Dismiss).Text("Nouveau").OnClick(OnReset)));

        Refresh();

        return new UIToolView(
            isScrollable: true,
            Stack()
                .Vertical()
                .MediumSpacing()
                .WithChildren(
                    options,
                    _projectInput,
                    Setting("gc-type-setting")
                        .Title("Type de commit")
                        .InteractiveElement(_typeList),
                    _gitmojiSetting,
                    _scopeInput,
                    _descriptionInput,
                    Setting("gc-breaking-setting")
                        .Title("Changement cassant (breaking change)")
                        .Description("Ajoute « ! » après le type, ex : feat(api)!: …")
                        .InteractiveElement(_breakingSwitch),
                    _breakingInput,
                    _bodyInput,
                    _footerInput,
                    _warningBar,
                    _noticeBar,
                    _output));
    }

    // ---------------------------------------------------------------- Événements

    private void OnProjectChanged(string text)
    {
        _project = text;
        _settings.SetSetting(LastProjectSetting, text.Trim());
        Refresh();
    }

    private void OnTypeSelected(IUIDropDownListItem? item)
    {
        if (item?.Value is not CommitType type)
            return;

        bool changed = type != _type;
        _type = type;
        _settings.SetSetting(LastTypeSetting, type.Name);

        // Le gitmoji suit le type ; l'utilisateur peut ensuite en choisir un autre.
        if (changed)
            SelectGitmoji(Catalog.FindGitmoji(type.DefaultGitmojiCode));

        Refresh();
    }

    private void OnGitmojiSelected(IUIDropDownListItem? item)
    {
        if (item?.Value is not Gitmoji gitmoji)
            return;

        _gitmoji = gitmoji;
        Refresh();
    }

    private void OnBreakingToggled(bool isOn)
    {
        _breaking = isOn;
        if (isOn)
            _breakingInput.Show();
        else
            _breakingInput.Hide();
        Refresh();
    }

    private void OnRememberProject()
    {
        string name = _project.Trim();
        if (name.Length == 0)
        {
            ShowNotice("Aucun projet à mémoriser", "Saisissez d'abord un nom de projet.");
            return;
        }

        bool added = _projects.AddOrPromote(name);
        RefreshProjectsMenu();
        ShowNotice(added ? "Projet mémorisé" : "Projet déjà dans la liste", name);
    }

    private void OnForgetProject()
    {
        string name = _project.Trim();
        if (_projects.Remove(name))
        {
            RefreshProjectsMenu();
            ShowNotice("Projet retiré de la liste", name);
        }
        else
        {
            ShowNotice("Projet absent de la liste", name.Length == 0 ? "Aucun projet saisi." : name);
        }
    }

    private void OnPickProject(string name)
    {
        _projectInput.Text(name);
        OnProjectChanged(name);
        _projects.AddOrPromote(name);
        RefreshProjectsMenu();
    }

    private async ValueTask OnCopyMessageAsync()
    {
        if (_description.Trim().Length == 0)
        {
            ShowNotice("Message incomplet", "La description est obligatoire.");
            return;
        }

        await _clipboard.SetClipboardTextAsync(_message);
        RememberProjectAfterCopy();
        ShowNotice("Message copié dans le presse-papiers", Header());
    }

    private async ValueTask OnCopyCommandAsync(ShellKind shell)
    {
        if (_description.Trim().Length == 0)
        {
            ShowNotice("Message incomplet", "La description est obligatoire.");
            return;
        }

        string command = CommitMessageBuilder.ToGitCommand(_message, shell);
        await _clipboard.SetClipboardTextAsync(command);
        RememberProjectAfterCopy();
        ShowNotice("Commande copiée dans le presse-papiers", command);
    }

    private void OnReset()
    {
        _scope = _description = _breakingText = _body = _footer = string.Empty;
        _scopeInput.Text(string.Empty);
        _descriptionInput.Text(string.Empty);
        _breakingInput.Text(string.Empty);
        _bodyInput.Text(string.Empty);
        _footerInput.Text(string.Empty);
        _breakingSwitch.Off();
        OnBreakingToggled(false);
        SelectGitmoji(Catalog.FindGitmoji(_type.DefaultGitmojiCode));
        _noticeBar.Close();
        Refresh();
    }

    // ---------------------------------------------------------------- Mise à jour

    private CommitRequest CurrentRequest() => new()
    {
        Type = _type.Name,
        Scope = _scope,
        Description = _description,
        Body = _body,
        Footer = _footer,
        Breaking = _breaking,
        BreakingDescription = _breakingText,
        Project = _settings.GetSetting(IncludeProjectSetting) ? _project : null,
        ProjectPlacement = _settings.GetSetting(ProjectPlacementSetting),
        Gitmoji = _settings.GetSetting(UseGitmojiSetting) ? _gitmoji : null,
        EmojiStyle = _settings.GetSetting(EmojiStyleSetting),
        EmojiPlacement = _settings.GetSetting(EmojiPlacementSetting),
    };

    private string Header() => _message.Split('\n')[0];

    private void Refresh()
    {
        if (_settings.GetSetting(UseGitmojiSetting))
            _gitmojiSetting.Show();
        else
            _gitmojiSetting.Hide();

        CommitRequest request = CurrentRequest();
        _message = CommitMessageBuilder.Build(request);
        string header = Header();
        int length = CommitMessageBuilder.VisibleLength(header);

        _output
            .Title($"Message de commit  ·  en-tête : {length}/{CommitMessageBuilder.RecommendedHeaderLength} caractères")
            .Text(_message);

        List<string> warnings = CommitMessageBuilder.Validate(request, header);
        if (warnings.Count == 0)
        {
            _warningBar.Close();
        }
        else
        {
            _warningBar.Description(string.Join(Environment.NewLine, warnings.Select(w => "• " + w))).Open();
        }
    }

    private void RefreshProjectsMenu()
    {
        IReadOnlyList<string> projects = _projects.Projects;
        IUIDropDownMenuItem[] items = projects.Count == 0
            ? [DropDownMenuItem().Text("(aucun projet mémorisé)")]
            : projects.Select(p => DropDownMenuItem().Text(p).OnClick(() => OnPickProject(p))).ToArray();
        _projectsMenu.WithMenuItems(items);
    }

    private void SelectGitmoji(Gitmoji gitmoji)
    {
        _gitmoji = gitmoji;
        _gitmojiList.Select(Array.IndexOf(Catalog.Gitmojis, gitmoji));
    }

    private void RememberProjectAfterCopy()
    {
        if (_settings.GetSetting(AutoRememberSetting)
            && _settings.GetSetting(IncludeProjectSetting)
            && _project.Trim().Length > 0)
        {
            _projects.AddOrPromote(_project);
            RefreshProjectsMenu();
        }
    }

    private void ShowNotice(string title, string description)
    {
        _noticeCts?.Cancel();
        _noticeCts?.Dispose();
        _noticeCts = new CancellationTokenSource();
        CancellationToken token = _noticeCts.Token;

        _noticeBar.Title(title).Description(description).Open();

        _ = Task.Run(async () =>
        {
            try
            {
                await Task.Delay(TimeSpan.FromSeconds(3), token);
                _noticeBar.Close();
            }
            catch (OperationCanceledException)
            {
            }
        });
    }
}

/// <summary>Codes des icônes de la police « FluentSystemIcons » fournie par DevToys.</summary>
internal static class Icons
{
    public const string Font = "FluentSystemIcons";
    public const char Code = '';
    public const char Copy = '';
    public const char Save = '';
    public const char Delete = '';
    public const char Dismiss = '';
    public const char History = '';
}
