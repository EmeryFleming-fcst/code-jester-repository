using Godot;
namespace Chimera.Components;

public partial class CDepthSorterComponent : Node2D
{
    #region EXPORT VARIABLES
    
    [ExportGroup("Depth Settings")]
    [Export] private float minimumDepth;
    [Export] private float maximumDepth;
    [Export] private float startingDepth;

    [ExportGroup("Sorting Options")] 
    [Export] private EDepthSortingOrder order;

    #endregion

    #region GODOT METHODS

    /// <inheritdoc/>
    public override void _Ready()
    {
        GlobalPosition = new Vector2(
            GlobalPosition.X,
            startingDepth
        );
        
        base._Ready();
        
    } // end method

    #endregion
    
    #region PUBLIC METHODS

    /// <summary>
    /// Sorts the actor based on a target's depth. If set to BehindAll or BetweenMinAndMax,
    /// the sorting will place the actor behind the component. If InFrontOfAll is selected,
    /// the actor will be placed in front of the target.
    /// </summary>
    /// <param name="targetsDepth"></param>
    public void SortForTarget(float targetsDepth)
    {
        GlobalPosition = new Vector2(
            GlobalPosition.X,
            order == EDepthSortingOrder.InFrontOfAll ? targetsDepth + 1 : targetsDepth - 1
        );

    } // end method
    
    #endregion

} // end class