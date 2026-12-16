using Chimera.UI;
namespace Chimera.Utilities;

/// <summary>
/// A structure for serializing save data.
/// </summary>
public record struct SerializedSave(bool IsGalleryUnlocked, 
    float MasterVolume, float MusicVolume, float SfxVolume, 
    EWindowMode WindowMode, EWindowResolution Resolution)
{
    public static SerializedSave Default = new(false, 100.0f,
        75.0f, 75.0f, EWindowMode.Borderless, EWindowResolution.OneNineTwoZero);

} // end struct