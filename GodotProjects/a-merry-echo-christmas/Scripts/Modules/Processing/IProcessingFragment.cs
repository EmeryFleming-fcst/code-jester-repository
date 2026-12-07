using System;

namespace Chimera.Modules.Processing;

/// <summary>
/// An interface that represents an item processed by the processing module.
/// </summary>
public interface IProcessingFragment
{
    public event EventHandler RemoveProcessor;
    public void Process(double delta);
    public void PhysicsProcess(double delta);
    
} // end interface