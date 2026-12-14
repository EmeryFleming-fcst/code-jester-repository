using System.Collections.Generic;
using Chimera.Enums;
using Godot;
namespace Chimera.Modules.Processing;

/// <summary>
/// The master processing unit by which all frame-by-frame processes are executed.
/// <remarks>Set processing enabled start in the inspector</remarks>
/// </summary>
public partial class MProcessingModule : Node
{
	#region EXPORT VARIABLES

	[Export] private bool processingEnabledOnStart;
	
	#endregion
	
	#region PRIVATE VARIABLES
	
	private readonly List<IProcessingFragment> processingFragments = new();
	private readonly List<IProcessingFragment> physicsProcessingFragments = new();
	private readonly List<IProcessingFragment> pendingRemovals = new();
	private readonly List<PendingRegistration> pendingAdditions = new();
	
	#endregion
	
	#region PRIVATE STRUCTS

	private readonly record struct PendingRegistration(
		IProcessingFragment Fragment,
		EProcessingFragmentType ProcessingType
	);
	
	#endregion
	
	#region GODOT METHODS

	/// <summary>
	/// Called when the object is ready in the scene.
	/// </summary>
	public override void _Ready()
	{
		EnableAllProcessing(processingEnabledOnStart);
		
	} // end method

	/// <summary>
	/// The normal process method called every frame.
	/// </summary>
	/// <param name="delta">The delta time variable</param>
	public override void _Process(double delta)
	{
		foreach (IProcessingFragment processingFragment in processingFragments)
		{
			processingFragment.Process(delta);
		}
		
		FlushPendingRemovals();
		FlushPendingAdditions();

	} // end method

	/// <summary>
	/// The process method for physics. Runs at a fixed tick rate.
	/// </summary>
	/// <param name="delta">The delta time variables</param>
	public override void _PhysicsProcess(double delta)
	{
		foreach (IProcessingFragment processingFragment in physicsProcessingFragments)
		{
			processingFragment.PhysicsProcess(delta);
		}
		
		FlushPendingRemovals();
		FlushPendingAdditions();
		
	} // end method

	/// <summary>
	/// Called when the object exits the tree.
	/// </summary>
	public override void _ExitTree()
	{
		processingFragments.Clear();
		physicsProcessingFragments.Clear();
		pendingRemovals.Clear();
		base._ExitTree();
		
	} // end method

	#endregion
	
	#region PUBLIC METHODS

	/// <summary>
	/// Registers a processing fragment to be processed by the module.
	/// </summary>
	/// <param name="processingFragment">The fragment to be processed</param>
	/// <param name="processingType">The type of processing the fragment should go through</param>
	public void RegisterFragment(IProcessingFragment processingFragment, EProcessingFragmentType processingType)
	{
		pendingAdditions.Add(
			new PendingRegistration(processingFragment, processingType)
			);
		
	} // end method

	/// <summary>
	/// Unregisters a processing fragment from the processing module.
	/// </summary>
	/// <param name="processingFragment">The fragment to remove</param>
	public void UnregisterFragment(IProcessingFragment processingFragment)
	{
		if (pendingRemovals.Contains(processingFragment)) return;
		pendingRemovals.Add(processingFragment);
		
	} // end method

	/// <summary>
	/// Called to enable and disable all processing.
	/// </summary>
	/// <param name="allProcessingEnabled">A bool that determines if all processing is enabled</param>
	public void EnableAllProcessing(bool allProcessingEnabled)
	{
		EnableProcessing(allProcessingEnabled);
		EnablePhysicsProcessing(allProcessingEnabled);
		
	} // end method

	/// <summary>
	/// Called to enable and disable the normal processing.
	/// </summary>
	/// <param name="processingEnabled">A bool that determines if the normal processing is enabled</param>
	public void EnableProcessing(bool processingEnabled)
	{
		SetProcess(processingEnabled);
		
	} // end method

	/// <summary>
	/// Called to enable and disable the physics processing.
	/// </summary>
	/// <param name="physicsProcessingEnabled">A bool that determines if the physics processing is enabled</param>
	public void EnablePhysicsProcessing(bool physicsProcessingEnabled)
	{
		SetPhysicsProcess(physicsProcessingEnabled);
		
	} // end method

	/// <summary>
	/// Sets the processing mode for the processing module.
	/// </summary>
	/// <param name="processingMode">The processing mode of the module</param>
	public void SetProcessingMode(EProcessingModuleMode processingMode)
	{
		switch (processingMode)
		{
			case EProcessingModuleMode.InheritProcessing:
				ProcessMode = ProcessModeEnum.Inherit;
				break; 
			case EProcessingModuleMode.AlwaysProcess:
				ProcessMode = ProcessModeEnum.Always;
				break;
			case EProcessingModuleMode.PausableProcessing:
				ProcessMode = ProcessModeEnum.Pausable;
				break;
			case EProcessingModuleMode.ProcessWhenPaused:
				ProcessMode = ProcessModeEnum.WhenPaused;
				break;
			case EProcessingModuleMode.NeverProcess:
				ProcessMode = ProcessModeEnum.Disabled;
				break;
			default:
				ProcessMode = ProcessModeEnum.Inherit;
				break;
		}
		
	} // end method
	
	#endregion
	
	#region PRIVATE METHODS

	/// <summary>
	/// Flushes all the pending removals from the processing lists.
	/// </summary>
	private void FlushPendingRemovals()
	{
		if (pendingRemovals.Count == 0) return;
		
		foreach (IProcessingFragment processingFragment in pendingRemovals)
		{
			processingFragments.Remove(processingFragment);
			physicsProcessingFragments.Remove(processingFragment);
		}
		
		// Clear the removal list.
		pendingRemovals.Clear();
		
	} // end method

	/// <summary>
	/// Flushes all the pending additions from the processing lists.
	/// </summary>
	private void FlushPendingAdditions()
	{
		foreach (PendingRegistration registration in pendingAdditions)
		{
			switch (registration.ProcessingType)
			{
				case EProcessingFragmentType.Normal:
					processingFragments.Add(registration.Fragment);
					break;
				case EProcessingFragmentType.Physics:
					physicsProcessingFragments.Add(registration.Fragment);
					break;
				default:
					processingFragments.Add(registration.Fragment);
					break;
			}
		}
		
		pendingAdditions.Clear();
		
	} // end method
	
	#endregion
	
} // end class
