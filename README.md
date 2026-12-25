# CommitGenerator — DevToys extension

🇬🇧 English · [🇫🇷 Français](#français)

Generates commit messages that follow [Conventional Commits](https://www.conventionalcommits.org/),
with an optional [gitmoji](https://gitmoji.dev) and the project name in brackets, for [DevToys 2](https://devtoys.app).
The extension is available in **English and French** (it follows the DevToys language).

```text
[MyProject] ✨ feat(api)!: add CSV export

The body explains the why and the how.

BREAKING CHANGE: the old /export endpoint is removed
Closes #12
```

## Features

- **Commit type**: `feat`, `fix`, `docs`, `style`, `refactor`, `perf`, `test`, `build`, `ci`, `chore`, `revert`.
- **Automatic gitmoji** from the type (`feat` → ✨, `fix` → 🐛, `docs` → 📝…), changeable from the full gitmoji list.
  Unicode (✨) or shortcode (`:sparkles:`).
- **Project name** `[Project]`: last project restored between sessions, list of remembered projects
  (**Projects**, **Remember**, **Forget**), optional auto-remember on copy.
- **Scope**, **breaking change** (`!` + `BREAKING CHANGE:` footer), **body** and **footer**.
- **Position** of the project and gitmoji: at the start (`[Project] ✨ feat: …`) or after the colon
  (`feat: ✨ [Project] …`, accepted by commitlint).
- **Checks**: missing description, trailing period, leading capital, scope characters, header length (72 recommended, 100 max).
- **Copy** the message, or a `git commit -m … -m …` command for Bash or PowerShell.
- **Smart detection**: copy an existing Conventional Commits message, DevToys suggests the tool and prefills it.
- **Command line**:

  ```sh
  devtoys.cli commit --type fix --scope api --description "handle empty payload" --project MyApp
  devtoys.cli commit -t feat -d "add export" --gitmoji none --git-command bash
  ```

  Options: `--type/-t`, `--scope/-s`, `--description/-d` (required), `--body/-b`, `--footer/-f`, `--breaking`,
  `--breaking-description`, `--project/-p`, `--project-placement`, `--gitmoji/-g` (`auto`, `none` or a shortcode),
  `--emoji-style`, `--emoji-placement` (`BeforeType` / `AfterColon`), `--git-command` (`Bash` / `PowerShell`).

## Installation

1. Download the `.nupkg` from the GitHub Actions artifacts or build it: `dotnet pack src/CommitGenerator.DevToys -c Release -o artifacts`.
2. In DevToys: **Settings → Manage extensions → Install an extension**, then pick the `.nupkg`.
3. Restart DevToys: the **Git Commit** tool appears in the *Generators* group.

## Development

Every folder has a `README.md` describing its role and files: start with [src/CommitGenerator.DevToys](src/CommitGenerator.DevToys/README.md).

```text
CommitGenerator/
├── .github/workflows/          # CI: build, tests and .nupkg
├── assets/icon.png             # NuGet package icon
├── src/CommitGenerator.DevToys/
│   ├── Assets/Fonts/           # Embedded icon fonts (none for now)
│   ├── Core/                   # Pure logic: catalog, builder, validator, parser, git command
│   ├── Data/                   # Remembered projects (IProjectRepository + DevToys settings implementation)
│   ├── Models/                 # Records and enums
│   ├── Properties/             # launchSettings.json (debugging with DevToys.exe)
│   ├── Resources/              # Strings.resx (English) and Strings.fr.resx (French)
│   ├── SmartDetection/         # Clipboard detector
│   ├── UI/CommitGenerator/     # GUI tool and CLI command
│   └── Utils/                  # Constants, exceptions, logging
├── tests/CommitGenerator.DevToys.Tests/
├── tools/CommitGenerator.DocsGenerator/ # Takes the wiki screenshots (Playwright)
├── generate-docs.ps1           # Runs it against a local DevToys
└── CommitGenerator.DevToys.sln
```

- Targets `net8.0` (DevToys 2.x runs on .NET 8), `DevToys.Api` 2.0.10-preview.
- `dotnet test` runs the unit tests (xUnit).
- Translations: add every new key to **both** `Strings.resx` and `Strings.fr.resx` (a test checks that they match).
  The `CommitGenerator.Resources.Strings` class is generated at build time.
- Debugging: set `DevToysGuiDebugEntryPoint` (and `DevToysCliDebugEntryPoint`) to `DevToys.exe` (and `DevToys.CLI.exe`),
  then use the “Lancer DevToys Debug” VS Code profiles or the Visual Studio launch profiles.
- Wiki screenshots: `.\generate-docs.ps1` closes DevToys, then writes them to `../CommitGenerator.wiki/images`
  (clone the wiki next to this repository).

---

## Français

Génère des messages de commit conformes à [Conventional Commits](https://www.conventionalcommits.org/fr/),
avec [gitmoji](https://gitmoji.dev) optionnel et nom du projet entre crochets, pour [DevToys 2](https://devtoys.app).
L'extension est disponible **en anglais et en français** (elle suit la langue de DevToys).

- **Type de commit**, **gitmoji automatique** selon le type (modifiable), **nom du projet** `[Projet]` mémorisé.
- **Portée**, **changement cassant** (`!` + `BREAKING CHANGE:`), **corps** et **pied de page**.
- **Position** du projet et du gitmoji : au début ou après les deux-points (compatible commitlint).
- **Vérifications** : description, point final, majuscule, portée, longueur de l'en-tête (72 conseillés, 100 max).
- **Copie** du message ou d'une commande `git commit` pour Bash ou PowerShell.
- **Détection intelligente** : copiez un message Conventional Commits existant, DevToys propose l'outil prérempli.
- **Ligne de commande** : `devtoys.cli commit --type fix --description "corrige le cas vide" --project MonApp`.

**Installation** : `dotnet pack src/CommitGenerator.DevToys -c Release -o artifacts`, puis dans DevToys
**Paramètres → Gérer les extensions → Installer une extension** et redémarrer : l'outil **Commit Git** apparaît
dans le groupe *Générateurs*.
