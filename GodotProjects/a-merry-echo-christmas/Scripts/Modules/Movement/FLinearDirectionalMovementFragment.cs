using System;
using Godot;
using Chimera.Actors;
using Chimera.Enums;
namespace Chimera.Modules.Movement;

/// <summary>
/// A movement fragment that moves an actor in a linear direction
/// without acceleration or deacceleration.
/// </summary>
/// <remarks>Ensure that initialize is called before running the fragment</remarks>
public partial class FLinearDirectionalMovementFragment : Node, IMovementFragment
{
    #region EVENTS
    
    public event EventHandler OnMovementStarted;
    public event EventHandler OnMovementStopped;
    
    #endregion
    
    #region EXPORT VARIABLES
    
    [Export] private EMovementType movementType;
    
    #endregion
    
    #region PRIVATE VARIABLES

    private AMovingActor characterBody;
    private float movementSpeed;
    
    #endregion
    
    #region GODOT METHODS

    /// <summary>
    /// Called when the object exits the tree.
    /// </summary>
    public override void _ExitTree()
    {
        OnMovementStarted = null;
        OnMovementStopped = null;
        
    } // end method

    #endregion
    
    #region INTERFACE METHODS
    
    /// <inheritdoc/>
    public void Initialize(AMovingActor movingBody, float moveSpeed = 0)
    {
        characterBody = movingBody;
        movementSpeed = moveSpeed;
        
    } // end method
    
    /// <inheritdoc/>
    public void SetMovementSpeed(float moveSpeed)
    {
        movementSpeed = moveSpeed;
        
    } // end method
    
    /// <inheritdoc/>
    public EMovementType GetMovementType()
    {
        return movementType;
        
    } // end method

    /// <inheritdoc/>
    public void Move(Vector2 direction, double delta = 0)
    { 
        characterBody.Velocity = direction * movementSpeed;
        characterBody.HandleSpriteFlipH(); 
        characterBody.MoveAndSlide();

    } // end methods

    /// <inheritdoc/>
    public void RegisterForOnMovementStarted(EventHandler eventCallback)
    {
        OnMovementStarted += eventCallback;
        
    } // end method

    /// <inheritdoc/>
    public void UnregisterFromOnMovementStarted(EventHandler eventCallback)
    {
        OnMovementStarted -= eventCallback;
        
    } // end method

    /// <inheritdoc/>
    public void RegisterForOnMovementStopped(EventHandler eventCallback)
    {
        OnMovementStopped += eventCallback;
        
    } // end method

    /// <inheritdoc/>
    public void UnregisterFromOnMovementStopped(EventHandler eventCallback)
    {
        OnMovementStopped -= eventCallback;
        
    } // end method
    
    #endregion
    
} // end class