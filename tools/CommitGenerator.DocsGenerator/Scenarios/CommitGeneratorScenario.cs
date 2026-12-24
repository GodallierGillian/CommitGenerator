using Microsoft.Playwright;

namespace CommitGenerator.DocsGenerator.Scenarios;

/// <summary>
/// Screenshots of the Git Commit tool. A commit message must have been copied before DevToys started: smart detection
/// opens the tool and fills the form with it.
/// </summary>
internal static class CommitGeneratorScenario
{
    private const int Width = 1920;

    public static async Task RunAsync(DevToysSession devToys, UiTexts texts)
    {
        IPage page = devToys.Page;
        ILocator popover = page.Locator(".popover-open");
        ILocator project = Input(page, "gc-project");
        ILocator description = Input(page, "gc-description");
        ILocator output = Input(page, "gc-output");
        ILocator notice = page.Locator(".info-bar.severity-success");

        // Full screen width, and high enough to show the generated message without scrolling.
        await devToys.SetViewportAsync(Width, 1270);
        await devToys.WaitForSmartDetectionAsync();
        await devToys.OpenToolAsync(texts["LongDisplayTitle"]);
        await Assertions.Expect(output).ToContainTextAsync("BREAKING");
        await devToys.CaptureAsync("git-commit-overview.png", page.Locator("nav"), page.GetByRole(AriaRole.Main));

        await page.Locator("#gc-gitmoji-setting .combo-box-button").ClickAsync();
        await popover.WaitForAsync();
        await devToys.CaptureAsync("git-commit-gitmoji.png", popover);
        await ClosePopoverAsync(page, popover);

        // Remembered projects: the last one is the first of the list.
        foreach (string name in new[] { "Website", "MobileApp", "MyProject" })
        {
            await FillAsync(project, name, output);
            await page.Locator("#gc-project-save").ClickAsync();
            await Assertions.Expect(notice).ToContainTextAsync(name);
        }

        await page.Locator("#gc-projects-menu").ClickAsync();
        await popover.WaitForAsync();
        await devToys.CaptureAsync("git-commit-projects.png", project, popover);
        await ClosePopoverAsync(page, popover);

        await notice.WaitForAsync(new() { State = WaitForSelectorState.Hidden });
        await page.Locator("#gc-copy-command").ClickAsync();
        await popover.WaitForAsync();
        await devToys.CaptureAsync("git-commit-copy.png", output, popover);
        await ClosePopoverAsync(page, popover);

        // Capital letter and trailing period. Higher view: the warnings, then the options, lengthen the form.
        await devToys.SetViewportAsync(Width, 1600);
        await FillAsync(description, "Add CSV export.", output);
        ILocator warnings = page.Locator(".info-bar.severity-warning");
        await Assertions.Expect(warnings).ToContainTextAsync(texts["Warning_DescriptionTrailingPeriod"]);
        await devToys.CaptureAsync("git-commit-checks.png", warnings, output);

        ILocator options = page.Locator(".expander").Filter(new() { Has = page.Locator("#gc-opt-project") });
        await options.Locator(".expander-card").ClickAsync();
        await page.Locator("#gc-opt-emoji-placement").WaitForAsync();
        await devToys.CaptureAsync("git-commit-options.png", options);
    }

    /// <summary>
    /// Finds a text input: DevToys appends a random suffix to its identifier.
    /// </summary>
    private static ILocator Input(IPage page, string id)
        => page.Locator($".ui-text-input-wrapper[id^='{id}-f']");

    /// <summary>
    /// Replaces the content of a text input in one go (Blazor loses keys typed while it renders) and waits for the
    /// generated message to contain it.
    /// </summary>
    private static async Task FillAsync(ILocator input, string text, ILocator output)
    {
        await input.GetByRole(AriaRole.Textbox).FillAsync(text);
        await Assertions.Expect(output).ToContainTextAsync(text);
    }

    private static async Task ClosePopoverAsync(IPage page, ILocator popover)
    {
        await page.Keyboard.PressAsync("Escape");
        await Assertions.Expect(popover).ToHaveCountAsync(0);
    }
}
