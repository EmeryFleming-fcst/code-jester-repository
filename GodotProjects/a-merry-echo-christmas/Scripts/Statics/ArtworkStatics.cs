using Godot;
using System.Collections.Generic;
using Chimera.Utilities;
namespace Chimera.Statics;

/// <summary>
/// A static class that holds artwork data to be fed into various game systems.
/// <para>
/// <see cref="GetArtworkData"/> retrieves the Artwork Data 
/// <see cref="PrewarmArtworkStatics"/> prewarms the Artwork Data 
/// </para>
/// </summary>
/// <remarks>Prewarm the data to avoid hitches in frames</remarks>
public static class ArtworkStatics
{
    #region PRIVATE VARIABLES
    
    /// <summary>
    /// Holds the artwork data and the keys associated with the data.
    /// </summary>
    private static readonly Dictionary<string, ArtworkData> ArtworkDatabase = new()
    {
        {
            "Lyu",
            new ArtworkData
            {
                ArtWorkTexturePath = "res://Assets/Gifts/Lyu_gift_by_dolores669.png",
                CommissionerName = "Lyu",
                ArtistName = "Dolores669"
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
                ArtWorkTexturePath = "res://Assets/Gifts/doomturkey_gift_by_Nymph_rhythm_2.png",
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
                CommissionerName = "Jem and NushiSushi",
                ArtistName = "Haniriko"
            }
        },
        {
            "Nushi",
            new ArtworkData
            {
                ArtWorkTexturePath = "res://Assets/Gifts/NushiSushi_comms.jpg",
                CommissionerName = "NushiSushi",
                ArtistName = "Serearu"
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
            "Perpetual",
            new ArtworkData
            {
                ArtWorkTexturePath = "res://Assets/Gifts/Perpetual_gift_by_Psypolo.jpg",
                CommissionerName = "Perpetual****",
                ArtistName = "Psypolo"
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
            "Cheetah",
            new ArtworkData
            {
                ArtWorkTexturePath = "res://Assets/Gifts/platypustom_gift_by_mame.jpg",
                CommissionerName = "CheetahDude",
                ArtistName = "Mame"
            }
        },
        {
            "Gilcongane",
            new ArtworkData
            {
                ArtWorkTexturePath = "res://Assets/Gifts/gil_echo_gift.png",
                CommissionerName = "Gil",
                ArtistName = "zeranium17"
            }
        },
        {
            "Ace",
            new ArtworkData
            {
                ArtWorkTexturePath = "res://Assets/Gifts/Ace_EchoGift.png",
                CommissionerName = "Ace",
                ArtistName = "a_kiribey"
            }
        },
        {
            "Promising",
            new ArtworkData
            {
                ArtWorkTexturePath = "res://Assets/Gifts/RiverAxolotl_echo_gift.png",
                CommissionerName = "RiverAxolotl",
                ArtistName = "OG by Kumiko Takahashi"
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
        {
            "Aeon",
            new ArtworkData
            {
                ArtWorkTexturePath = "res://Assets/Gifts/Aeon_echo_gift.jpg",
                CommissionerName = "Aeon",
                ArtistName = "Aeon"
            }
        },
        {
            "Nailwind",
            new ArtworkData
            {
                ArtWorkTexturePath = "res://Assets/Gifts/nail_echo_gift.png",
                CommissionerName = "nailwind",
                ArtistName = "nailwind"
            }
        },
        {
            "Map1066",
            new ArtworkData
            {
                ArtWorkTexturePath = "res://Assets/Gifts/Map1066_gift_by_grennya.PNG",
                CommissionerName = "Map1066",
                ArtistName = "grennya"
            }
        },
        {
            "pallyden",
            new ArtworkData
            {
                ArtWorkTexturePath = "res://Assets/Gifts/pallyden_echo_gift.png",
                CommissionerName = "pallyden.",
                ArtistName = "pallyden."
            }
        },
        {
            "Sui",
            new ArtworkData
            {
                ArtWorkTexturePath = "res://Assets/Gifts/suimiru_echo_gift.jpg",
                CommissionerName = "スイミル (Suimiru)",
                ArtistName = "スイミル (Suimiru)"
            }
        },
        {
            "Dennis",
            new ArtworkData
            {
                ArtWorkTexturePath = "res://Assets/Gifts/dennis_gift.png",
                CommissionerName = "Dennis",
                ArtistName = "Umeicon on flaticon.com"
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