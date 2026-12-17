# CommitGenerator — extension DevToys

Générateur de messages de commit conformes à [Conventional Commits](https://www.conventionalcommits.org/fr/),
avec [gitmoji](https://gitmoji.dev) optionnel et nom du projet entre crochets, pour [DevToys 2](https://devtoys.app).

```text
[MonProjet] ✨ feat(api)!: ajoute l'export CSV

Le corps explique le pourquoi et le comment.

BREAKING CHANGE: l'ancien endpoint /export est supprimé
Closes #12
```

## Fonctionnalités

- **Type de commit** : `feat`, `fix`, `docs`, `style`, `refactor`, `perf`, `test`, `build`, `ci`, `chore`, `revert`.
- **Gitmoji automatique** selon le type (`feat` → ✨, `fix` → 🐛, `docs` → 📝, `refactor` → ♻️…), modifiable
  dans la liste complète des gitmojis. Format Unicode (✨) ou code court (`:sparkles:`).
- **Nom du projet** `[Projet]` dans l'en-tête :
  - le dernier projet saisi est retenu d'une session à l'autre ;
  - bouton **Projets** : liste des projets mémorisés (le plus récent en premier) ;
  - **Mémoriser** / **Oublier** : ajoute ou retire le projet saisi de la liste ;
  - option pour mémoriser automatiquement le projet quand vous copiez le message.
- **Portée (scope)**, **changement cassant** (`!` + pied de page `BREAKING CHANGE:`), **corps** et **pied de page**.
- **Position** du projet et du gitmoji : au début (`[Projet] ✨ feat: …`) ou après les deux-points
  (`feat: ✨ [Projet] …`, en-tête accepté par commitlint).
- **Vérifications** : description manquante, point final, majuscule initiale, espace dans le scope,
  longueur de l'en-tête (72 conseillés, 100 maximum).
- **Copie** du message, ou d'une commande `git commit -m … -m …` prête pour Bash ou PowerShell.

## Installation

1. `dotnet pack -c Release` : le paquet est créé dans `bin/Release/CommitGenerator.DevToys.1.0.0.nupkg`.
2. Dans DevToys : **Paramètres → Gérer les extensions → Installer une extension**, puis choisir le `.nupkg`.
3. Redémarrer DevToys : l'outil **Commit Git** apparaît dans le groupe *Générateurs*.

## Développement

- Ciblage : `net8.0` (DevToys 2.x tourne sur .NET 8), `DevToys.Api` 2.0.9-preview.
- `Core/` : catalogue des types et gitmojis, construction et validation du message, liste des projets.
- Débogage : la variable d'environnement `DevToysGuiDebugEntryPoint` doit pointer vers `DevToys.exe`. Lancez ensuite
  le profil « Lancer DevToys Debug » de VS Code, qui passe `EXTRAPLUGIN=bin/Debug/net8.0`.
- `_archive/` contient les anciens fichiers du projet de démonstration ; ils ne sont pas compilés.
