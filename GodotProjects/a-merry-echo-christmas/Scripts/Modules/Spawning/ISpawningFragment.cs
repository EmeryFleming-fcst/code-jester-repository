namespace Chimera.Modules.Spawning;

/// <summary>
/// An interface that represents a fragment that can be spawned by a Spawning Module.
/// </summary>
/// <see cref="MActorSpawningModule"/>
public interface ISpawningFragment
{
    /// <summary>
    /// Called when the fragment first spawns.
    /// </summary>
    public void OnFragmentSpawn();
    
    /// <summary>
    /// Called when the fragment is released.
    /// </summary>
    public void OnFragmentRelease();

} // end interface