using Chimera.Enums;
using Godot;
namespace Chimera.Modules.Input;

/// <summary>
/// A fragment for detecting movement input. The updated movement information is stored in MovementVector.
/// </summary>
/// <remarks>Input listening defaults to false. Call ToggleInputListening to enable<br/></remarks>
/// <remarks><b>Setup must be called before using this fragment</b></remarks>
public partial class FMoveInputFragment : Node, IInputFragment
{
    #region EXPORT VARIABLES
    
    [Export] public EInputType InputType { get; set; }
    [Export] private EInputType upInput;
    [Export] private EInputType downInput;
    [Export] private EInputType leftInput;
    [Export] private EInputType rightInput;
    
    #endregion
    
    #region PRIVATE VARIABLES
    
    private MInputModule inputModule;
    private string upInputName;
    private string downInputName;
    private string leftInputName;
    private string rightInputName;
    
    #endregion
    
    #region GODOT METHODS

    /// <inheritdoc/>
    public override void _Ready()
    {
        SetProcessUnhandledInput(false);
        upInputName = upInput.ToString();
        downInputName = downInput.ToString();
        leftInputName = leftInput.ToString();
        rightInputName = rightInput.ToString();
        
    } // end method

    /// <inheritdoc/>
    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsAction(leftInputName) ||
            @event.IsAction(rightInputName) ||
            @event.IsAction(upInputName) ||
            @event.IsAction(downInputName))
        {
            inputModule.MovementDirection = Godot.Input.GetVector(leftInputName, rightInputName, 
                upInputName, downInputName);
        }
        
    } // end method
    
    #endregion

    #region PUBLIC METHODS

    /// <summary>
    /// Sets up the preconditions for the fragment.
    /// </summary>
    /// <param name="module">The input module running this fragment.</param>
    public void Setup(MInputModule module)
    {
        inputModule = module;
        
    } // end method
    
    /// <inheritdoc/>
    public void ToggleInputListening(bool isListening)
    {
        SetProcessUnhandledInput(isListening);
        
    } // end method
    
    #endregion
    
} // end class