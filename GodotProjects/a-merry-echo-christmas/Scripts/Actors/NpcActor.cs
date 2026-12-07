using Godot;
using Chimera.Modules.Movement;
namespace Chimera.Actors;

/// <summary>
/// An actor class for NPCs. Contains the NPCs Character Controller, Movement Module, as well as any data
/// associated with them.
/// </summary>
public partial class NpcActor : CharacterBody2D
{
    #region Export Variables
    
    // Character Controller
    [Export] private CMovementModule movementModule;

    #endregion

} // end class