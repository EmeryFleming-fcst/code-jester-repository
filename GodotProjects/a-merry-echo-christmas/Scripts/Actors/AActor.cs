using System;
using Godot;
namespace Chimera.Actors;

/// <summary>
/// An abstract class that all actors inherit from.
/// </summary>
public abstract partial class AActor : CharacterBody2D
{
    #region Events
    
    public event EventHandler OnActorCreated;
    public event EventHandler OnActorDestroyed;
    
    #endregion

    #region Protected Methods
    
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