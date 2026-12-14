using Godot;
using System.Collections.Generic;
using Chimera.Utilities;
namespace Chimera.Statics;

/// <summary>
/// A static class that holds a database of Artwork Data.
/// </summary>
public static class ArtworkStatics
{
    #region PRIVATE VARIABLES
    
    private static readonly Dictionary<string, ArtworkData> ArtworkDatabase = new()
    {
        {
            "Narukane",
            new ArtworkData
            {
                ArtWorkTexture = GD.Load<Texture2D>("res://Assets/DELETELATER/6b1da446804fe_og.jpg"),
                CommissionerName = "Narukane",
                ArtistName = "Pipi"
            }
        }
    };
    
    #endregion
    
    #region PUBLIC METHODS

    /// <summary>
    /// Returns information about a piece of artwork.
    /// </summary>
    /// <param name="key">The key assigned to that artwork</param>
    /// <returns>An ArtworkData reference. Null if the key is invalid</returns>
    public static ArtworkData GetArtworkData(string key)
    {
        return ArtworkDatabase[key];
        
    } // end method
    
    #endregion

} // end class