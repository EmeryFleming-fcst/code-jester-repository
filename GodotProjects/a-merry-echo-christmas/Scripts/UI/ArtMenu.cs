using Godot;
using System;
using Chimera.Statics;
using Chimera.Utilities;

/// <summary>
/// A class used by the art system menu to display information about
/// art, the artist, and the commissioner.
/// </summary>
public partial class ArtMenu : CanvasLayer
{
    #region EVENTS

    public event EventHandler OnReadyToClose;

    #endregion
    
    #region CONSTANT VARIABLES

    private const string CommissionerSuffix = "Commissioner: ";
    private const string ArtistSuffix = "Artist: ";
    
    #endregion
    
    #region EXPORT VARIABLES

    [Export] private TextureRect artTexture;
    [Export] private Label commissionerName;
    [Export] private Label artistName;
    [Export] private TextureButton returnBtn;

    #endregion
    
    #region GODOT METHODS

    /// <inheritdoc/>
    public override void _Ready()
    {
        returnBtn.Pressed += HandleOnReturnButtonPressed;
        SetArtworkInformation("Narukane");
        
        base._Ready();
        
    } // end method

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        returnBtn.Pressed -= HandleOnReturnButtonPressed;
        OnReadyToClose = null;
        
        base._ExitTree();
        
    } // end method

    #endregion
    
    #region PUBLIC METHODS

    /// <summary>
    /// Sets the artwork information associated with the provided key.
    /// If the key is invalid, no artwork information will be set.
    /// </summary>
    /// <param name="key">The key associated with the artwork information</param>
    public void SetArtworkInformation(string key)
    {
        ArtworkData data = ArtworkStatics.GetArtworkData(key);

        if (data == null) return;

        artTexture.Texture = data.ArtWorkTexture;
        commissionerName.Text = CommissionerSuffix + data.CommissionerName;
        artistName.Text = ArtistSuffix + data.ArtistName;

    } // end method
    
    #endregion
    
    #region PRIVATE METHODS

    /// <summary>
    /// Handler for when the button pressed event is fired by close button.
    /// </summary>
    private void HandleOnReturnButtonPressed()
    {
        OnReadyToClose?.Invoke(this, EventArgs.Empty);
        
    } // end method
    
    #endregion

} // end method