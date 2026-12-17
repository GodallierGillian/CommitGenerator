namespace CommitGenerator.Data.Interfaces;

/// <summary>
/// Persistent list of the projects remembered by the user, most recent first.
/// Abstracted so that the storage can be replaced in unit tests.
/// </summary>
internal interface IProjectRepository
{
    /// <summary>
    /// Gets the remembered projects, most recently used first.
    /// </summary>
    /// <returns>The project names; empty when none is remembered.</returns>
    IReadOnlyList<string> GetAll();

    /// <summary>
    /// Adds a project to the top of the list, or moves it there if it is already remembered
    /// (comparison is case insensitive).
    /// </summary>
    /// <param name="name">Project name; surrounding whitespace is ignored.</param>
    /// <returns><c>true</c> when the project was not in the list yet.</returns>
    bool AddOrPromote(string name);

    /// <summary>
    /// Removes a project from the list (comparison is case insensitive).
    /// </summary>
    /// <param name="name">Project name; surrounding whitespace is ignored.</param>
    /// <returns><c>true</c> when the project was in the list.</returns>
    bool Remove(string name);
}
