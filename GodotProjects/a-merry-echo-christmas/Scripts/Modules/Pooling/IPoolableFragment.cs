namespace Chimera.Modules.Pooling;

/// <summary>
/// An interface that represents a fragment that can be pooled.
/// </summary>
public interface IPoolableFragment
{
    public bool IsPooled { get; }
    public bool IsReadyForDeletion { get; set; }
    
    /// <summary>
    /// Called when the fragment is retrieved from the pool.
    /// </summary>
    public void ActivateFromPool();
    
    /// <summary>
    /// Called when the fragment is returned to the pool.
    /// </summary>
    public void DeactivateToPool();
    
} // end interface