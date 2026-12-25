using System.ComponentModel.Composition;
using System.Globalization;
using CommitGenerator.Core;
using CommitGenerator.Core.Messages;
using CommitGenerator.Data;
using CommitGenerator.Data.Interfaces;
using CommitGenerator.Models;
using CommitGenerator.Resources;
using CommitGenerator.Utils.Constants;
using CommitGenerator.Utils.Logging;
using DevToys.Api;
using Microsoft.Extensions.Logging;
using static DevToys.Api.GUI;
using Icons = CommitGenerator.Utils.Constants.AppConstants.Icons;
using Keys = CommitGenerator.Utils.Constants.AppConstants.SettingKeys;

namespace CommitGenerator.UI.CommitGenerator;

/// <summary>
/// Graphical tool that composes a Conventional Commits message with an optional gitmoji and project name.
/// </summary>
[Export(typeof(IGuiTool))]
[Name(AppConstants.GuiToolName)]
[ToolDisplayInformation(
    IconFontName = Icons.Font,
    IconGlyph = Icons.Code,
    GroupName = PredefinedCommonToolGroupNames.Generators,
    ResourceManagerAssemblyIdentifier = AppConstants.ResourceAssemblyIdentifierName,
    ResourceManagerBaseName = AppConstants.ResourceBaseName,
    ShortDisplayTitleResourceName = nameof(Strings.ShortDisplayTitle),
    LongDisplayTitleResourceName = nameof(Strings.LongDisplayTitle),
    DescriptionResourceName = nameof(Strings.Description),
    AccessibleNameResourceName = nameof(Strings.AccessibleName),
    SearchKeywordsResourceName = nameof(Strings.SearchKeywords))]
[AcceptedDataTypeName(AppConstants.ConventionalCommitDataType)]
internal sealed class CommitGeneratorGuiTool : IGuiTool, IDisposable
{
    // ---------------------------------------------------------------- Persisted settings

    private static readonly SettingDefinition<string> LastProjectSetting = new(name: Keys.LastProject, defaultValue: string.Empty);
    private static readonly SettingDefinition<string> LastTypeSetting = new(name: Keys.LastType, defaultValue: "feat");
    private static readonly SettingDefinition<bool> IncludeProjectSetting = new(name: Keys.IncludeProject, defaultValue: true);
    private static readonly SettingDefinition<bool> AutoRememberSetting = new(name: Keys.AutoRemember, defaultValue: true);
    private static readonly SettingDefinition<bool> UseGitmojiSetting = new(name: Keys.UseGitmoji, defaultValue: true);
    private static readonly SettingDefinition<Placement> ProjectPlacementSetting = EnumSetting(Keys.ProjectPlacement, Placement.BeforeType);
    private static readonly SettingDefinition<Placement> EmojiPlacementSetting = EnumSetting(Keys.EmojiPlacement, Placement.BeforeType);
    private static readonly SettingDefinition<EmojiStyle> EmojiStyleSetting = EnumSetting(Keys.EmojiStyle, EmojiStyle.Unicode);

    // ---------------------------------------------------------------- Services and controls

    private readonly ISettingsProvider _settings;
    private readonly IClipboard _clipboard;
    private readonly IProjectRepository _projects;
    private readonly ILogger _logger;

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

    // ---------------------------------------------------------------- Form state

    private CommitType _type = CommitCatalog.Types[0];
    private Gitmoji _gitmoji = CommitCatalog.Gitmojis[0];
    private string _project = string.Empty;
    private string _scope = string.Empty;
    private string _description = string.Empty;
    private bool _breaking;
    private string _breakingText = string.Empty;
    private string _body = string.Empty;
    private string _footer = string.Empty;
    private string _message = string.Empty;

    private UIToolView? _view;
    private CommitRequest? _pendingImport;
    private CancellationTokenSource? _noticeCts;

    /// <summary>
    /// Initializes a new instance of the <see cref="CommitGeneratorGuiTool"/> class. Called by MEF.
    /// </summary>
    /// <param name="settings">DevToys settings, used for the options and the remembered projects.</param>
    /// <param name="clipboard">DevToys clipboard service.</param>
    [ImportingConstructor]
    public CommitGeneratorGuiTool(ISettingsProvider settings, IClipboard clipboard)
    {
        _settings = settings;
        _clipboard = clipboard;
        _logger = this.Log();
        _projects = new SettingsProjectRepository(settings, _logger);
    }

    /// <summary>
    /// Gets the tool view, built on first access.
    /// </summary>
    public UIToolView View => _view ??= BuildView();

    /// <summary>
    /// Receives a commit message detected in the clipboard by
    /// <see cref="SmartDetection.ConventionalCommitDataTypeDetector"/> and loads it into the form.
    /// </summary>
    /// <param name="dataTypeName">Detected data type name.</param>
    /// <param name="parsedData">The parsed <see cref="CommitRequest"/>.</param>
    public void OnDataReceived(string dataTypeName, object? parsedData)
    {
        if (dataTypeName != AppConstants.ConventionalCommitDataType || parsedData is not CommitRequest request)
            return;

        if (_view is null)
            _pendingImport = request; // Applied once the controls exist.
        else
            LoadRequest(request);
    }

    /// <summary>
    /// Cancels the pending auto-close of the notification bar.
    /// </summary>
    public void Dispose()
    {
        _noticeCts?.Cancel();
        _noticeCts?.Dispose();
    }

    // ---------------------------------------------------------------- View construction

    /// <summary>
    /// Builds the whole tool view and restores the last session values.
    /// </summary>
    private UIToolView BuildView()
    {
        _type = CommitCatalog.FindType(_settings.GetSetting(LastTypeSetting));
        _gitmoji = CommitCatalog.DefaultGitmojiFor(_type);
        _project = _settings.GetSetting(LastProjectSetting);

        IUIElement options = BuildOptions();
        BuildProjectInput();
        BuildTypeAndGitmojiLists();
        BuildContentInputs();
        BuildOutput();

        if (_pendingImport is not null)
        {
            LoadRequest(_pendingImport);
            _pendingImport = null;
        }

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
                        .Title(Strings.Type_Title)
                        .InteractiveElement(_typeList),
                    _gitmojiSetting,
                    _scopeInput,
                    _descriptionInput,
                    Setting("gc-breaking-setting")
                        .Title(Strings.Breaking_Title)
                        .Description(Strings.Breaking_Description)
                        .InteractiveElement(_breakingSwitch),
                    _breakingInput,
                    _bodyInput,
                    _footerInput,
                    _warningBar,
                    _noticeBar,
                    _output));
    }

    /// <summary>
    /// Builds the collapsible group of persisted options (project, gitmoji, positions).
    /// </summary>
    private IUIElement BuildOptions()
        => SettingGroup("gc-options")
            .Title(Strings.Options_Title)
            .Description(Strings.Options_Description)
            .WithSettings(
                Setting("gc-opt-project")
                    .Title(Strings.Opt_Project_Title)
                    .Description(Strings.Opt_Project_Description)
                    .Handle(_settings, IncludeProjectSetting, _ => Refresh()),
                Setting("gc-opt-project-placement")
                    .Title(Strings.Opt_ProjectPlacement_Title)
                    .Handle(
                        _settings,
                        ProjectPlacementSetting,
                        _ => Refresh(),
                        Item(Strings.Opt_ProjectPlacement_BeforeType, Placement.BeforeType),
                        Item(Strings.Opt_ProjectPlacement_AfterColon, Placement.AfterColon)),
                Setting("gc-opt-remember")
                    .Title(Strings.Opt_Remember_Title)
                    .Description(Strings.Opt_Remember_Description)
                    .Handle(_settings, AutoRememberSetting, _ => { }),
                Setting("gc-opt-gitmoji")
                    .Title(Strings.Opt_Gitmoji_Title)
                    .Description(Strings.Opt_Gitmoji_Description)
                    .Handle(_settings, UseGitmojiSetting, _ => Refresh()),
                Setting("gc-opt-emoji-style")
                    .Title(Strings.Opt_EmojiStyle_Title)
                    .Handle(
                        _settings,
                        EmojiStyleSetting,
                        _ => Refresh(),
                        Item(Strings.Opt_EmojiStyle_Unicode, EmojiStyle.Unicode),
                        Item(Strings.Opt_EmojiStyle_Shortcode, EmojiStyle.Shortcode)),
                Setting("gc-opt-emoji-placement")
                    .Title(Strings.Opt_EmojiPlacement_Title)
                    .Description(Strings.Opt_EmojiPlacement_Description)
                    .Handle(
                        _settings,
                        EmojiPlacementSetting,
                        _ => Refresh(),
                        Item(Strings.Opt_EmojiPlacement_BeforeType, Placement.BeforeType),
                        Item(Strings.Opt_EmojiPlacement_AfterColon, Placement.AfterColon)));

    /// <summary>
    /// Builds the project input with its "Projects", "Remember" and "Forget" buttons.
    /// </summary>
    private void BuildProjectInput()
    {
        _projectInput
            .Title(Strings.Project_Title)
            .CommandBarExtraContent(
                Stack()
                    .Horizontal()
                    .SmallSpacing()
                    .WithChildren(
                        _projectsMenu.Text(Strings.Project_Menu).Icon(Icons.Font, Icons.History),
                        Button("gc-project-save").Icon(Icons.Font, Icons.Save).Text(Strings.Project_Save).OnClick(OnRememberProject),
                        Button("gc-project-delete").Icon(Icons.Font, Icons.Delete).Text(Strings.Project_Delete).OnClick(OnForgetProject)))
            .Text(_project)
            .OnTextChanged(OnProjectChanged);
        RefreshProjectsMenu();
    }

    /// <summary>
    /// Fills the commit type and gitmoji drop-down lists with their localized descriptions.
    /// </summary>
    private void BuildTypeAndGitmojiLists()
    {
        _typeList
            .WithItems(CommitCatalog.Types.Select(t => Item($"{t.Name}  —  {CommitCatalog.Describe(t)}", t)).ToArray())
            .Select(Array.IndexOf(CommitCatalog.Types, _type))
            .OnItemSelected(OnTypeSelected);

        _gitmojiList
            .WithItems(CommitCatalog.Gitmojis.Select(g => Item($"{g.Emoji}   {g.Code}  —  {CommitCatalog.Describe(g)}", g)).ToArray())
            .Select(Array.IndexOf(CommitCatalog.Gitmojis, _gitmoji))
            .OnItemSelected(OnGitmojiSelected);

        _gitmojiSetting
            .Title(Strings.Gitmoji_Title)
            .Description(Strings.Gitmoji_Description)
            .InteractiveElement(_gitmojiList);
    }

    /// <summary>
    /// Builds the scope, description, breaking change, body and footer inputs.
    /// </summary>
    private void BuildContentInputs()
    {
        _scopeInput
            .Title(Strings.Scope_Title)
            .OnTextChanged(t => { _scope = t; Refresh(); });

        _descriptionInput
            .Title(Strings.Description_Title)
            .OnTextChanged(t => { _description = t; Refresh(); });

        _breakingSwitch
            .OnText(Strings.Breaking_On)
            .OffText(Strings.Breaking_Off)
            .OnToggle(OnBreakingToggled);

        _breakingInput
            .Title(Strings.BreakingText_Title)
            .OnTextChanged(t => { _breakingText = t; Refresh(); })
            .Hide();

        _bodyInput
            .Title(Strings.Body_Title)
            .AlwaysWrap()
            .OnTextChanged(t => { _body = t; Refresh(); });

        _footerInput
            .Title(Strings.Footer_Title)
            .OnTextChanged(t => { _footer = t; Refresh(); });
    }

    /// <summary>
    /// Builds the read-only result area with its copy and reset buttons, and the info bars.
    /// </summary>
    private void BuildOutput()
    {
        _warningBar.Warning().NonClosable().Title(Strings.Warnings_Title);
        _noticeBar.Success().Closable();

        _output
            .ReadOnly()
            .AlwaysWrap()
            .CommandBarExtraContent(
                Stack()
                    .Horizontal()
                    .SmallSpacing()
                    .WithChildren(
                        Button("gc-copy").AccentAppearance().Icon(Icons.Font, Icons.Copy).Text(Strings.Copy_Message).OnClick(OnCopyMessageAsync),
                        DropDownButton("gc-copy-command")
                            .Icon(Icons.Font, Icons.Code)
                            .Text(Strings.Copy_Command)
                            .WithMenuItems(
                                DropDownMenuItem("gc-cmd-bash").Text(Strings.Copy_Bash).OnClick(() => OnCopyCommandAsync(ShellKind.Bash)),
                                DropDownMenuItem("gc-cmd-ps").Text(Strings.Copy_PowerShell).OnClick(() => OnCopyCommandAsync(ShellKind.PowerShell))),
                        Button("gc-reset").Icon(Icons.Font, Icons.Dismiss).Text(Strings.Reset).OnClick(OnReset)));
    }

    // ---------------------------------------------------------------- Event handlers

    /// <summary>
    /// Stores the typed project name and remembers it as the last used one.
    /// </summary>
    private void OnProjectChanged(string text)
    {
        _project = text;
        _settings.SetSetting(LastProjectSetting, text.Trim());
        Refresh();
    }

    /// <summary>
    /// Switches the commit type; the gitmoji follows the type, the user can then pick another one.
    /// </summary>
    private void OnTypeSelected(IUIDropDownListItem? item)
    {
        if (item?.Value is not CommitType type)
            return;

        bool changed = type != _type;
        _type = type;
        _settings.SetSetting(LastTypeSetting, type.Name);

        if (changed)
            SelectGitmoji(CommitCatalog.DefaultGitmojiFor(type));

        Refresh();
    }

    /// <summary>
    /// Stores the gitmoji picked by the user.
    /// </summary>
    private void OnGitmojiSelected(IUIDropDownListItem? item)
    {
        if (item?.Value is not Gitmoji gitmoji)
            return;

        _gitmoji = gitmoji;
        Refresh();
    }

    /// <summary>
    /// Toggles the breaking change flag and shows or hides its description input.
    /// </summary>
    private void OnBreakingToggled(bool isOn)
    {
        _breaking = isOn;
        if (isOn)
            _breakingInput.Show();
        else
            _breakingInput.Hide();
        Refresh();
    }

    /// <summary>
    /// Adds the typed project to the remembered list.
    /// </summary>
    private void OnRememberProject()
    {
        string name = _project.Trim();
        if (name.Length == 0)
        {
            ShowNotice(Strings.Notice_NoProjectToSave_Title, Strings.Notice_NoProjectToSave_Description);
            return;
        }

        bool added = _projects.AddOrPromote(name);
        RefreshProjectsMenu();
        ShowNotice(added ? Strings.Notice_ProjectSaved : Strings.Notice_ProjectAlreadySaved, name);
    }

    /// <summary>
    /// Removes the typed project from the remembered list.
    /// </summary>
    private void OnForgetProject()
    {
        string name = _project.Trim();
        if (_projects.Remove(name))
        {
            RefreshProjectsMenu();
            ShowNotice(Strings.Notice_ProjectForgotten, name);
        }
        else
        {
            ShowNotice(Strings.Notice_ProjectNotInList, name.Length == 0 ? Strings.Notice_NoProjectEntered : name);
        }
    }

    /// <summary>
    /// Uses a project picked from the "Projects" menu and moves it to the top of the list.
    /// </summary>
    private void OnPickProject(string name)
    {
        _projectInput.Text(name);
        OnProjectChanged(name);
        _projects.AddOrPromote(name);
        RefreshProjectsMenu();
    }

    /// <summary>
    /// Copies the commit message to the clipboard.
    /// </summary>
    private async ValueTask OnCopyMessageAsync()
    {
        if (!EnsureDescription())
            return;

        if (await TryCopyAsync(_message))
        {
            RememberProjectAfterCopy();
            ShowNotice(Strings.Notice_MessageCopied, CommitMessageBuilder.GetHeader(_message));
        }
    }

    /// <summary>
    /// Copies the equivalent <c>git commit</c> command for the given shell to the clipboard.
    /// </summary>
    private async ValueTask OnCopyCommandAsync(ShellKind shell)
    {
        if (!EnsureDescription())
            return;

        string command = GitCommandFormatter.ToGitCommand(_message, shell);
        if (await TryCopyAsync(command))
        {
            RememberProjectAfterCopy();
            ShowNotice(Strings.Notice_CommandCopied, command);
        }
    }

    /// <summary>
    /// Clears the message content while keeping the project, the type and the options.
    /// </summary>
    private void OnReset()
    {
        SetContent(scope: string.Empty, description: string.Empty, breaking: false, breakingText: string.Empty, body: string.Empty, footer: string.Empty);
        SelectGitmoji(CommitCatalog.DefaultGitmojiFor(_type));
        _noticeBar.Close();
        Refresh();
    }

    // ---------------------------------------------------------------- Helpers

    /// <summary>
    /// Creates a setting that persists an enum value by name.
    /// </summary>
    private static SettingDefinition<T> EnumSetting<T>(string name, T defaultValue)
        where T : struct, Enum
        => new(
            name: name,
            defaultValue: defaultValue,
            serialize: v => v.ToString(),
            deserialize: s => Enum.TryParse(s, out T v) ? v : defaultValue);

    /// <summary>
    /// Loads a parsed commit message (from the clipboard) into the form.
    /// </summary>
    private void LoadRequest(CommitRequest request)
    {
        _type = CommitCatalog.FindType(request.Type);
        _typeList.Select(Array.IndexOf(CommitCatalog.Types, _type));
        SelectGitmoji(request.Gitmoji ?? CommitCatalog.DefaultGitmojiFor(_type));

        if (!string.IsNullOrWhiteSpace(request.Project))
        {
            _projectInput.Text(request.Project);
            _project = request.Project;
        }

        SetContent(request.Scope, request.Description, request.Breaking, request.BreakingDescription, request.Body, request.Footer);
        Refresh();
    }

    /// <summary>
    /// Writes the content fields both in the form state and in the controls.
    /// </summary>
    private void SetContent(string scope, string description, bool breaking, string breakingText, string body, string footer)
    {
        _scope = scope;
        _description = description;
        _breakingText = breakingText;
        _body = body;
        _footer = footer;

        _scopeInput.Text(scope);
        _descriptionInput.Text(description);
        _breakingInput.Text(breakingText);
        _bodyInput.Text(body);
        _footerInput.Text(footer);

        if (breaking)
            _breakingSwitch.On();
        else
            _breakingSwitch.Off();
        OnBreakingToggled(breaking);
    }

    /// <summary>
    /// Builds the request from the current form state and the persisted options.
    /// </summary>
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

    /// <summary>
    /// Regenerates the message, its title (header length) and the validation warnings.
    /// </summary>
    private void Refresh()
    {
        if (_settings.GetSetting(UseGitmojiSetting))
            _gitmojiSetting.Show();
        else
            _gitmojiSetting.Hide();

        CommitRequest request = CurrentRequest();
        _message = CommitMessageBuilder.Build(request);
        string header = CommitMessageBuilder.GetHeader(_message);
        int length = CommitMessageBuilder.VisibleLength(header);

        _output
            .Title(string.Format(CultureInfo.CurrentCulture, Strings.Output_Title, length, AppConstants.RecommendedHeaderLength))
            .Text(_message);

        IReadOnlyList<CommitWarning> warnings = CommitMessageValidator.Validate(request, header);
        if (warnings.Count == 0)
            _warningBar.Close();
        else
            _warningBar.Description(string.Join(Environment.NewLine, warnings.Select(w => "• " + CommitWarningTexts.ToText(w)))).Open();
    }

    /// <summary>
    /// Rebuilds the "Projects" menu from the remembered list.
    /// </summary>
    private void RefreshProjectsMenu()
    {
        IReadOnlyList<string> projects = _projects.GetAll();
        IUIDropDownMenuItem[] items = projects.Count == 0
            ? [DropDownMenuItem().Text(Strings.Project_None)]
            : projects.Select(p => DropDownMenuItem().Text(p).OnClick(() => OnPickProject(p))).ToArray();
        _projectsMenu.WithMenuItems(items);
    }

    /// <summary>
    /// Selects a gitmoji both in the form state and in the drop-down list.
    /// </summary>
    private void SelectGitmoji(Gitmoji gitmoji)
    {
        _gitmoji = gitmoji;
        _gitmojiList.Select(Array.IndexOf(CommitCatalog.Gitmojis, gitmoji));
    }

    /// <summary>
    /// Shows a notice when the description is empty.
    /// </summary>
    /// <returns><c>true</c> when the message can be copied.</returns>
    private bool EnsureDescription()
    {
        if (_description.Trim().Length > 0)
            return true;

        ShowNotice(Strings.Notice_Incomplete_Title, Strings.Warning_DescriptionMissing);
        return false;
    }

    /// <summary>
    /// Writes a text to the clipboard, reporting failures to the user and to the log.
    /// </summary>
    /// <returns><c>true</c> when the text has been copied.</returns>
    private async ValueTask<bool> TryCopyAsync(string text)
    {
        try
        {
            await _clipboard.SetClipboardTextAsync(text);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogClipboardFailed(ex);
            ShowNotice(Strings.Notice_CopyFailed, ex.Message);
            return false;
        }
    }

    /// <summary>
    /// Remembers the current project after a copy, when the matching option is enabled.
    /// </summary>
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

    /// <summary>
    /// Shows a notification bar that closes itself after <see cref="AppConstants.NoticeDuration"/>.
    /// </summary>
    private void ShowNotice(string title, string description)
    {
        _noticeCts?.Cancel();
        _noticeCts?.Dispose();
        _noticeCts = new CancellationTokenSource();
        CancellationToken token = _noticeCts.Token;

        _noticeBar.Title(title).Description(description).Open();

        _ = Task.Run(
            async () =>
            {
                try
                {
                    await Task.Delay(AppConstants.NoticeDuration, token);
                    _noticeBar.Close();
                }
                catch (OperationCanceledException)
                {
                    // A newer notice replaced this one.
                }
            },
            CancellationToken.None);
    }
}
