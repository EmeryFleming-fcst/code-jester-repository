using Chimera.Modules.Processing;
namespace Chimera.Enums;

/// <summary>
/// <para>The type of mode a processing module should use.</para>
/// <see cref="MProcessingModule"/>
/// </summary>
public enum EProcessingModuleMode
{
    InheritProcessing,
    PausableProcessing,
    ProcessWhenPaused,
    AlwaysProcess,
    NeverProcess
    
} // end enum