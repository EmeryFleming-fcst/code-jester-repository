using Godot;
namespace Chimera.Utilities;

/// <summary>
/// A data record for storing information about a piece of artwork.
/// </summary>
public class ArtworkData
{
    public Texture2D ArtWorkTexture { get; set; }
    public string CommissionerName  { get; set; }
    public string ArtistName { get; set; }

} // end method