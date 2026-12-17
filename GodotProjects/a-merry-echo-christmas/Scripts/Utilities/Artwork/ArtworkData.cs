using Godot;
namespace Chimera.Utilities;

/// <summary>
/// A data record for storing information about a piece of artwork.
/// </summary>
public class ArtworkData
{
    public string ArtWorkTexturePath { get; init; }
    public string CommissionerName  { get; init; }
    public string ArtistName { get; init; }
    public Texture2D ArtWorkTexture { get; set; }

} // end method