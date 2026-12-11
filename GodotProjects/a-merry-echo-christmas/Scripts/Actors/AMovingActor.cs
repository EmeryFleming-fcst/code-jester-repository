using Chimera.Enums;
using Godot;
using Chimera.Modules.Movement;
using Chimera.Modules.Pooling;
using Chimera.Modules.Processing;
namespace Chimera.Actors;

/// <summary>
/// An implementation of AActor that moves, requiring a movement module and sprite visual.
/// </summary>
public abstract partial class AMovingActor : FPoolableActorFragment, IProcessingFragment
{
    #region EXPORT VARIABLES
    
    [ExportCategory("Component References")] 
    [Export] protected Sprite2D baseSprite;
    [Export] protected MMovementModule movementModule;
    
    [ExportCategory("Processor Settings")]
    [Export] protected EProcessingFragmentType processingFragmentType;
    
    [ExportCategory("Movement Settings")]
    [Export] protected Vector2 movementDirection;
    [Export] protected float movementSpeed;
    
    #endregion 
    
    #region PROTECTED VARIABLES

    protected bool lastFacingLeft;
    
    #endregion
    
    #region GODOT METHODS

    /// <summary>
    /// Called when the object is ready in the scene.
    /// </summary>
    public override void _Ready()
    {
        movementModule.Setup(this, movementSpeed);
        
    } // end method
    
    #endregion
    
    #region INTERFACE METHODS
    
    /// <summary>
    /// A virtual method for normal processing.
    /// </summary>
    /// <param name="delta">The delta time value</param>
    public virtual void Process(double delta) {}

    /// <summary>
    /// A virtual method for physics processing.
    /// </summary>
    /// <param name="delta">The delta time value</param>
    public virtual void PhysicsProcess(double delta) {}

    /// <summary>
    /// Returns the type of processing the Processing Fragment uses.
    /// </summary>
    /// <returns>An EProcessingFragmentType</returns>
    public EProcessingFragmentType GetProcessingFragmentType()
    {
        return processingFragmentType;
        
    } // end method

    #endregion
    
    #region PUBLIC METHODS

    /// <summary>
    /// Handles sprite flipping horizontally based on the movement direction.
    /// </summary>
    public void HandleSpriteFlipH()
    {
        // It no movement is occuring, face the last moving direction. Prevents sprite flickering.
        if (movementDirection.X == 0)
        {
            baseSprite.FlipH = lastFacingLeft;
        }
        else
        {
            baseSprite.FlipH = (movementDirection.X < 0);
            lastFacingLeft = (movementDirection.X < 0);
        }

    } // end method

    /// <summary>
    /// Handles sprite flipping horizontally based on the passed value.
    /// </summary>
    /// <param name="flipLeft">True if the sprite should flip left, otherwise false</param>
    public void HandleSpriteFlipH(bool flipLeft)
    {
        baseSprite.FlipH = flipLeft;
        lastFacingLeft = (movementDirection.X < 0);
        
    } // end method

    /// <summary>
    /// Toggles the movement of the moving actor.
    /// </summary>
    /// <param name="movementEnabled">True if the actor can move, otherwise false</param>
    public void ToggleMovement(bool movementEnabled)
    {
        movementModule.ToggleMovementEnabled(movementEnabled);
        
    } // end method
    
    #endregion
    
} // end class