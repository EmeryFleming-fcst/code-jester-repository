using Chimera.Enums;
namespace Chimera.Modules.Processing;

/// <summary>
/// An interface that represents an item processed by the processing module.
/// </summary>
public interface IProcessingFragment
{
    public void Process(double delta);
    public void PhysicsProcess(double delta);
    public EProcessingFragmentType GetProcessingFragmentType();
    
} // end interface