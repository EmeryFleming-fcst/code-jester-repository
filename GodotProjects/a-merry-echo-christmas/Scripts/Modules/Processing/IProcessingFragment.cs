using Chimera.Enums;
namespace Chimera.Modules.Processing;

/// <summary>
/// An interface that represents a fragment that can be processed by the processing module.
/// </summary>
/// <see cref="MProcessingModule"/>
public interface IProcessingFragment
{
    /// <summary>
    /// Called every frame.
    /// </summary>
    /// <param name="delta">The delta time value</param>
    public void Process(double delta);
    
    /// <summary>
    /// Called at a fixed rate.
    /// </summary>
    /// <param name="delta">The delta time value</param>
    public void PhysicsProcess(double delta);
    
    /// <summary>
    /// Returns the Processing type of the fragment. 
    /// </summary>
    /// <returns>An enum representing the type of processing the fragment undergoes</returns>
    public EProcessingFragmentType GetProcessingFragmentType();
    
} // end interface