using Chimera.Enums;
using Godot;
namespace Chimera.Modules.Input;

/// <summary>
/// An interface that represent a fragment that can be used to detect user input, run by the MInputModule.
/// </summary>
/// <see cref="MInputModule"/>
public interface IInputFragment
{
    [Export] public EInputType InputType { get; set; }

    /// <summary>
    /// Toggle whether the fragment is listening for input.
    /// </summary>
    /// <param name="isListening">True if the fragment should be listening, otherwise false</param>
    public void ToggleInputListening(bool isListening);

} // end interface