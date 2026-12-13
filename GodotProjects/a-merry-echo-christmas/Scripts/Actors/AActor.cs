using System;
using Godot;
namespace Chimera.Actors;

/// <summary>
/// An abstract class that all actors should inherit from.
/// </summary>
public abstract partial class AActor : CharacterBody2D
{
    #region EVENTS
    
    public virtual event EventHandler OnActorCreated;
    public virtual event EventHandler OnActorDestroyed;
    
    #endregion

    #region GODOT METHODS
    
    /// <summary>
    /// Called when the object exits the scene tree.
    /// </summary>
    public override void _ExitTree()
    {
        OnActorCreated = null;
        OnActorDestroyed = null;
        
        base._ExitTree();
        
    } // end method
    
    #endregion
    
} // end class