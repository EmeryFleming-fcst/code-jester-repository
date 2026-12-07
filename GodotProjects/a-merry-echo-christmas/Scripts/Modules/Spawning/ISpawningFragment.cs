namespace Chimera.Modules.Spawning;

/// <summary>
/// An interface that represents a fragment that can be spawned by a Spawning Module.
/// </summary>
public interface ISpawningFragment
{
    public void SetupSpawningFragment();
    public void ReleaseSpawningFragment();

} // end interface