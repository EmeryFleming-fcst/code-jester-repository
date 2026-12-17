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
            "Cheetah",
            new ArtworkData // TODO
            {
                ArtWorkTexturePath = "res://Assets/DELETELATER/6b1da446804fe_og.jpg",
                CommissionerName = "CheetahDude",
                ArtistName = "Pipi"
            }
        },
        {
            "Cixia",
            new ArtworkData
            {
                ArtWorkTexturePath = "res://Assets/Gifts/cixevyn_volts_gift_by_genie.jpg",
                CommissionerName = "Cixia",
                ArtistName = "Genie"
            }
        },
        {
            "Doom",
            new ArtworkData
            {
                ArtWorkTexturePath = "res://Assets/Gifts/Doomturkey_gift_by_Nymph_Rhythm.png",
                CommissionerName = "Doomturkey",
                ArtistName = "Nymph Rhythm"
            }
        },
        {
            "Hunter",
            new ArtworkData
            {
                ArtWorkTexturePath = "res://Assets/Gifts/WeaponHunterX.jpg",
                CommissionerName = "WeaponHunterX",
                ArtistName = "WeaponHunterX"
            }
        },
        {
            "Jem",
            new ArtworkData
            {
                ArtWorkTexturePath = "res://Assets/Gifts/44jem44_AND_NushiSushi_gift_by_Haniriko.png",
                CommissionerName = "44jem44 and NushiSushi",
                ArtistName = "Haniriko"
            }
        },
        {
            "Nushi",
            new ArtworkData
            {
                ArtWorkTexturePath = "res://Assets/Gifts/44jem44_AND_NushiSushi_gift_by_Haniriko.png",
                CommissionerName = "NushiSushi and 44jem44",
                ArtistName = "Haniriko"
            }
        },
        {
            "Orange",
            new ArtworkData
            {
                ArtWorkTexturePath = "res://Assets/Gifts/Orange_gift_by_himeyamayuri.png",
                CommissionerName = "Orange",
                ArtistName = "Himeyamayuri"
            }
        },
        {
            "Perpetual", // TODO
            new ArtworkData
            {
                ArtWorkTexturePath = "res://Assets/DELETELATER/6b1da446804fe_og.jpg",
                CommissionerName = "PerpetualFlaw",
                ArtistName = "Pipi"
            }
        },
        {
            "Ryzen",
            new ArtworkData
            {
                ArtWorkTexturePath = "res://Assets/Gifts/ryzen_gift_by_ZinniaFloof.png",
                CommissionerName = "Ryzen",
                ArtistName = "ZinniaFloof"
            }
        },
        {
            "Platy",
            new ArtworkData
            {
                ArtWorkTexturePath = "res://Assets/Gifts/platypustom_gift_by_mame.jpg",
                CommissionerName = "Platyplustom",
                ArtistName = "Mame"
            }
        },
        {
            "Gilcongane", // TODO
            new ArtworkData
            {
                ArtWorkTexturePath = "res://Assets/DELETELATER/6b1da446804fe_og.jpg",
                CommissionerName = "Gilcongane",
                ArtistName = "Pipi"
            }
        },
        {
            "ActualSatan", // TODO
            new ArtworkData
            {
                ArtWorkTexturePath = "res://Assets/DELETELATER/6b1da446804fe_og.jpg",
                CommissionerName = "ActualSatan",
                ArtistName = "Pipi"
            }
        },
        {
            "Ace", // TODO
            new ArtworkData
            {
                ArtWorkTexturePath = "res://Assets/DELETELATER/6b1da446804fe_og.jpg",
                CommissionerName = "Ace",
                ArtistName = "Pipi"
            }
        },
        {
            "Promising", // TODO
            new ArtworkData
            {
                ArtWorkTexturePath = "res://Assets/DELETELATER/6b1da446804fe_og.jpg",
                CommissionerName = "Promi-sing",
                ArtistName = "Pipi"
            }
        },
        {
            "Konzu",
            new ArtworkData
            {
                ArtWorkTexturePath = "res://Assets/Gifts/Konzu_gift_Echo_Smores.png",
                CommissionerName = "Konzu",
                ArtistName = "Konzu"
            }
        },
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
        if (!ArtworkDatabase.TryGetValue(key, out ArtworkData artworkData)) return null;

        artworkData.ArtWorkTexture ??= GD.Load<Texture2D>(artworkData.ArtWorkTexturePath);
        
        return ArtworkDatabase[key];
        
    } // end method

    /// <summary>
    /// Prewarms the artwork statics and loads them into memory.
    /// </summary>
    public static void PrewarmArtworkStatics()
    {
        foreach (ArtworkData artworkData in ArtworkDatabase.Values)
        {
            artworkData.ArtWorkTexture ??= GD.Load<Texture2D>(artworkData.ArtWorkTexturePath);
        }
        
    } // end method
    
    #endregion

} // end class