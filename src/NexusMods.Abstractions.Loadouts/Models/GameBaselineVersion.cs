using NexusMods.MnemonicDB.Abstractions.Attributes;
using NexusMods.MnemonicDB.Abstractions.Models;
using NexusMods.Sdk.Games;

namespace NexusMods.Abstractions.Loadouts;

/// <summary>
/// The game version (locator IDs, e.g. Steam depot manifest ids) that the <see cref="GameBaselineFile"/> entries of a
/// game installation were recorded for.
/// </summary>
/// <remarks>
/// When the installed version changes (e.g. a Steam update), the baseline is refreshed from the game folder.
/// Without this, every file changed by the update would be treated as an external change that has to be backed up,
/// which fails for large updates.
/// </remarks>
public partial class GameBaselineVersion : IModelDefinition
{
    private const string Namespace = "NexusMods.Loadouts.GameBaselineVersion";

    /// <summary>
    /// The game installation.
    /// </summary>
    public static readonly ReferenceAttribute<Sdk.Games.GameInstallMetadata> Game = new(Namespace, nameof(Game)) { IsIndexed = true };

    /// <summary>
    /// The locator IDs the baseline was recorded for.
    /// </summary>
    public static readonly LocatorIdsAttribute LocatorIds = new(Namespace, nameof(LocatorIds));
}
