using Godot;
using System;
using Chimera.Modules;

/// <summary>
/// A component for a non-animated texture button.
/// </summary>
public partial class CStaticTextureButton : TextureButton
{
    #region EVENTS

    public event EventHandler<string> OnButtonPressed;
    
    #endregion
    
    #region EXPORT VARIABLES

    [Export] public string GiftTag { get; private set; }
    [Export] private float modulationAlphaValue;
    [Export] protected string buttonPressedSound = "res://Assets/Audio/UI_Btn_Click.wav";

    #endregion
    
    #region GODOT METHODS

    /// <inheritdoc/>
    public override void _Ready()
    {
        Pressed += HandleOnButtonPressed;
        MouseEntered += HandleOnMouseEntered;
        MouseExited += HandleOnMouseExited;
        FocusEntered += HandleOnFocusEntered;
        FocusExited += HandleOnFocusExited;
            
        base._Ready();
        
    } // end method

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        Pressed -= HandleOnButtonPressed;
        MouseEntered -= HandleOnMouseEntered;
        MouseExited -= HandleOnMouseExited;
        FocusEntered -= HandleOnFocusEntered;
        FocusExited -= HandleOnFocusExited;
        OnButtonPressed = null;
        
        base._ExitTree();
        
    } // end method

    #endregion
    
    #region PROTECTED METHODS
    
    /// <summary>
    /// Handler for the OnButtonPressed event.
    /// </summary>
    protected virtual void HandleOnButtonPressed()
    {
        OnButtonPressed?.Invoke(this, GiftTag);
        AudioModule.Instance.PlayButtonClickChannel(buttonPressedSound);
        
    } // end method
    
    #endregion
    
    #region PRIVATE METHODS
    
    /// <summary>
    /// Handler for the OnFocusExited event.
    /// </summary>
    private void HandleOnFocusExited()
    {
        Modulate = new Color(Modulate);
        
    } // end method

    /// <summary>
    /// Handler for the OnFocusEntered event.
    /// </summary>
    private void HandleOnFocusEntered()
    {
        Modulate = new Color(Modulate, modulationAlphaValue);
        
    } // end method

    /// <summary>
    /// Handler for the OnMouseExited event.
    /// </summary>
    private void HandleOnMouseExited()
    {
        Modulate = new Color(Modulate);
        
    } // end method

    /// <summary>
    /// Handler for the OnMouseEntered event.
    /// </summary>
    private void HandleOnMouseEntered()
    {
        Modulate = new Color(Modulate, modulationAlphaValue);
        AudioModule.Instance.PlayButtonHoverChannel("res://Assets/Audio/UI_Btn_Hover.wav", true);

    } // end method
    
    #endregion
    
} // end class