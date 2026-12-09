using Godot;
using System;
using Chimera.Enums;
using Chimera.Modules.Processing;
namespace Chimera.Modules.Spawning;

/// <summary>
/// A class that handles the spawning of Spawning Fragments.
/// </summary>
public partial class CSpawningModule : Marker2D, IProcessingFragment
{
    #region Events

    public event EventHandler RemoveProcessor;
    
    #endregion
    
    #region Export Variables

    [ExportGroup("Settings")] 
    [Export] private bool oneShot;
    [Export] private bool destroyOnFinish;
    [Export] private bool pooled;
    [Export] private bool spawnRandom;
    [Export] private double minDelay;
    [Export] private double maxDelay;

    #endregion
    
    #region Private Variables

    private Vector2 spawnPosition;
    private double timeElapsed;
    private double currentDelay;

    #endregion
    
    #region Godot Methods

    /// <summary>
    /// Called when the object is ready in the scene.
    /// </summary>
    public override void _Ready()
    {
        spawnPosition = GlobalPosition;
        currentDelay = CalculateDelay();
        
    } // end method
    
    #endregion

    #region Interface Methods
    
    /// <summary>
    /// The main process method of the Spawning Module.
    /// </summary>
    /// <param name="delta">The delta value</param>
    public void Process(double delta)
    {
        timeElapsed += delta;
        if (timeElapsed >= currentDelay)
        {
            // Spawn Object.
            
            if(oneShot) CleanupModule();
        }

    } // end method

    /// <summary>
    /// Not implemented. No physics processing is needed in this class.
    /// </summary>
    /// <param name="delta">The delta time variable</param>
    public void PhysicsProcess(double delta)
    {
        // Not Implemented
        
    }

    public EProcessingFragmentType GetProcessingFragmentType()
    {
        return EProcessingFragmentType.Normal;
    }
    // end method
    
    #endregion
    
    #region Private Methods

    /// <summary>
    /// Calculates a delay and returns the value.
    /// </summary>
    /// <returns>The calculated delay</returns>
    private double CalculateDelay()
    {
        if(Math.Abs(minDelay - maxDelay) < 0.0001)
        {
            return maxDelay;
        }

        return GD.RandRange(minDelay, maxDelay);

    } // end method

    /// <summary>
    /// Handles any cleanup for the module.
    /// </summary>
    private void CleanupModule()
    {
        RemoveProcessor?.Invoke(this, EventArgs.Empty);
        if (destroyOnFinish)
        {
            QueueFree();
        }
        
    } // end method
    
    #endregion
    
} // end class
