using Chimera.UI;
namespace Chimera.Utilities;

/// <summary>
/// A structure for serializing save data.
/// </summary>
public record struct SerializedSave(bool IsGalleryUnlocked, 
    float MasterVolume, float MusicVolume, float SfxVolume, 
    EWindowMode WindowMode, EWindowResolution Resolution)
{
    public static SerializedSave Default = new(false, 1.0f,
        0.75f, 0.75f, EWindowMode.Borderless, EWindowResolution.OneNineTwoZero);

} // end struct