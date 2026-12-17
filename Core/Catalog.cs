namespace CommitGenerator.Core;

/// <summary>Un type de commit Conventional Commits et le gitmoji proposé par défaut.</summary>
internal sealed record CommitType(string Name, string Description, string DefaultGitmojiCode);

/// <summary>Un gitmoji (https://gitmoji.dev).</summary>
internal sealed record Gitmoji(string Emoji, string Code, string Description);

internal static class Catalog
{
    /// <summary>Types de la convention Angular / commitlint (config-conventional).</summary>
    public static readonly CommitType[] Types =
    [
        new("feat", "Nouvelle fonctionnalité", ":sparkles:"),
        new("fix", "Correction de bug", ":bug:"),
        new("docs", "Documentation uniquement", ":memo:"),
        new("style", "Mise en forme, sans impact sur le code (espaces, formatage…)", ":art:"),
        new("refactor", "Refactorisation (ni correctif ni fonctionnalité)", ":recycle:"),
        new("perf", "Amélioration des performances", ":zap:"),
        new("test", "Ajout ou correction de tests", ":white_check_mark:"),
        new("build", "Système de build ou dépendances externes", ":package:"),
        new("ci", "Configuration de l'intégration continue", ":construction_worker:"),
        new("chore", "Tâches diverses (configuration, outillage…)", ":wrench:"),
        new("revert", "Annulation d'un commit précédent", ":rewind:"),
    ];

    /// <summary>Liste des gitmojis (https://gitmoji.dev), descriptions traduites.</summary>
    public static readonly Gitmoji[] Gitmojis =
    [
        new("✨", ":sparkles:", "Nouvelle fonctionnalité"),
        new("🐛", ":bug:", "Corriger un bug"),
        new("🚑️", ":ambulance:", "Correctif critique (hotfix)"),
        new("🩹", ":adhesive_bandage:", "Correctif simple pour un problème non critique"),
        new("📝", ":memo:", "Ajouter ou mettre à jour la documentation"),
        new("🎨", ":art:", "Améliorer la structure / le format du code"),
        new("♻️", ":recycle:", "Refactoriser le code"),
        new("⚡️", ":zap:", "Améliorer les performances"),
        new("✅", ":white_check_mark:", "Ajouter, mettre à jour ou faire passer des tests"),
        new("🧪", ":test_tube:", "Ajouter un test qui échoue"),
        new("📦️", ":package:", "Ajouter ou mettre à jour des fichiers compilés ou des paquets"),
        new("👷", ":construction_worker:", "Ajouter ou mettre à jour le système de CI"),
        new("💚", ":green_heart:", "Corriger le build de la CI"),
        new("🔧", ":wrench:", "Ajouter ou mettre à jour des fichiers de configuration"),
        new("🔨", ":hammer:", "Ajouter ou mettre à jour des scripts de développement"),
        new("⏪️", ":rewind:", "Annuler des modifications (revert)"),
        new("🔥", ":fire:", "Supprimer du code ou des fichiers"),
        new("🚀", ":rocket:", "Déployer"),
        new("💄", ":lipstick:", "Ajouter ou mettre à jour l'UI et les styles"),
        new("🎉", ":tada:", "Commencer un projet"),
        new("🔒️", ":lock:", "Corriger un problème de sécurité ou de confidentialité"),
        new("🔐", ":closed_lock_with_key:", "Ajouter ou mettre à jour des secrets"),
        new("🔖", ":bookmark:", "Publier une version / tag"),
        new("🚨", ":rotating_light:", "Corriger des avertissements du compilateur / linter"),
        new("🚧", ":construction:", "Travail en cours"),
        new("⬇️", ":arrow_down:", "Rétrograder des dépendances"),
        new("⬆️", ":arrow_up:", "Mettre à jour des dépendances"),
        new("📌", ":pushpin:", "Figer des dépendances à des versions précises"),
        new("📈", ":chart_with_upwards_trend:", "Ajouter ou mettre à jour l'analytique ou le suivi"),
        new("➕", ":heavy_plus_sign:", "Ajouter une dépendance"),
        new("➖", ":heavy_minus_sign:", "Supprimer une dépendance"),
        new("🌐", ":globe_with_meridians:", "Internationalisation et traduction"),
        new("✏️", ":pencil2:", "Corriger des fautes de frappe"),
        new("💩", ":poop:", "Écrire du mauvais code à améliorer"),
        new("🔀", ":twisted_rightwards_arrows:", "Fusionner des branches"),
        new("👽️", ":alien:", "Adapter le code à un changement d'API externe"),
        new("🚚", ":truck:", "Déplacer ou renommer des ressources"),
        new("📄", ":page_facing_up:", "Ajouter ou mettre à jour la licence"),
        new("💥", ":boom:", "Introduire des changements cassants"),
        new("🍱", ":bento:", "Ajouter ou mettre à jour des assets"),
        new("♿️", ":wheelchair:", "Améliorer l'accessibilité"),
        new("💡", ":bulb:", "Ajouter ou mettre à jour des commentaires dans le code"),
        new("🍻", ":beers:", "Écrire du code en état d'ébriété"),
        new("💬", ":speech_balloon:", "Ajouter ou mettre à jour des textes et libellés"),
        new("🗃️", ":card_file_box:", "Modifications liées à la base de données"),
        new("🔊", ":loud_sound:", "Ajouter ou mettre à jour des logs"),
        new("🔇", ":mute:", "Supprimer des logs"),
        new("👥", ":busts_in_silhouette:", "Ajouter ou mettre à jour des contributeurs"),
        new("🚸", ":children_crossing:", "Améliorer l'expérience utilisateur / l'ergonomie"),
        new("🏗️", ":building_construction:", "Modifications d'architecture"),
        new("📱", ":iphone:", "Travailler sur le responsive design"),
        new("🤡", ":clown_face:", "Créer des mocks"),
        new("🥚", ":egg:", "Ajouter ou mettre à jour un easter egg"),
        new("🙈", ":see_no_evil:", "Ajouter ou mettre à jour un fichier .gitignore"),
        new("📸", ":camera_flash:", "Ajouter ou mettre à jour des snapshots"),
        new("⚗️", ":alembic:", "Réaliser des expérimentations"),
        new("🔍️", ":mag:", "Améliorer le référencement (SEO)"),
        new("🏷️", ":label:", "Ajouter ou mettre à jour des types"),
        new("🌱", ":seedling:", "Ajouter ou mettre à jour des fichiers de seed"),
        new("🚩", ":triangular_flag_on_post:", "Ajouter, modifier ou supprimer des feature flags"),
        new("🥅", ":goal_net:", "Intercepter des erreurs"),
        new("💫", ":dizzy:", "Ajouter ou mettre à jour des animations et transitions"),
        new("🗑️", ":wastebasket:", "Déprécier du code à nettoyer"),
        new("🛂", ":passport_control:", "Code lié aux autorisations, rôles et permissions"),
        new("🧐", ":monocle_face:", "Exploration / inspection de données"),
        new("⚰️", ":coffin:", "Supprimer du code mort"),
        new("👔", ":necktie:", "Ajouter ou mettre à jour la logique métier"),
        new("🩺", ":stethoscope:", "Ajouter ou mettre à jour un healthcheck"),
        new("🧱", ":bricks:", "Modifications liées à l'infrastructure"),
        new("🧑‍💻", ":technologist:", "Améliorer l'expérience développeur"),
        new("💸", ":money_with_wings:", "Sponsoring ou infrastructure liée à l'argent"),
        new("🧵", ":thread:", "Code lié au multithreading ou à la concurrence"),
        new("🦺", ":safety_vest:", "Code lié à la validation"),
        new("✈️", ":airplane:", "Améliorer le support hors ligne"),
        new("🦖", ":t-rex:", "Code de rétrocompatibilité"),
    ];

    public static CommitType FindType(string? name)
        => Types.FirstOrDefault(t => string.Equals(t.Name, name, StringComparison.OrdinalIgnoreCase)) ?? Types[0];

    public static Gitmoji FindGitmoji(string? code)
        => Gitmojis.FirstOrDefault(g => g.Code == code) ?? Gitmojis[0];
}
