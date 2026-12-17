using System;
namespace Chimera.Utilities;

/// <summary>
/// An event argument to pass save data information.
/// </summary>
public class SerializedSaveEventArgs : EventArgs
{
    #region PROPERTIES

    public SerializedSave SaveData { get; private set; }

    #endregion
    
    #region PUBLIC METHODS

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="data">The data to be passed</param>
    public SerializedSaveEventArgs(SerializedSave data)
    {
        SaveData = data;
        
    } // end method
    
    #endregion
    
} // end class