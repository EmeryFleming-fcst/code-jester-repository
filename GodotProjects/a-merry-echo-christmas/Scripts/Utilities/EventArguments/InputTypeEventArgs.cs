using System;
using Chimera.Enums;
namespace Chimera.Utilities;

/// <summary>
/// An event argument to pass InputType information.
/// </summary>
public class InputTypeEventArgs : EventArgs
{
    public EInputType InputType { get; private set; }

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="inputType">The input type associated with this argument</param>
    public InputTypeEventArgs(EInputType inputType)
    {
        InputType = inputType;
        
    } // end method

} // end class