using Chimera.Actors;
namespace Chimera.Modules.Spawning;

/// <summary>
/// An abstract class that represents a SpawningFragment of type Node.
/// </summary>
public abstract partial class FActorSpawningFragment : AActor, ISpawningFragment
{
    /// <inheritdoc/>
    public abstract void OnFragmentSpawn();

    /// <inheritdoc/>
    public abstract void OnFragmentRelease();
    
} // end method