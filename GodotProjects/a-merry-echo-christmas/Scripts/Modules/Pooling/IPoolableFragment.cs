namespace Chimera.Modules.Pooling;

/// <summary>
/// An interface that represents a fragment that can be pooled.
/// </summary>
public interface IPoolableFragment
{
    public bool IsPooled { get; }
    public bool IsReadyForDeletion { get; set; }
    public void ActivateFromPool();
    public void DeactivateToPool();
    
} // end interface