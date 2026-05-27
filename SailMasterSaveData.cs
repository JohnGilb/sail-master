using System;
using System.Collections.Generic;

namespace SailMaster
{
    /// <summary>
    /// Serializable container for SailMaster data persisted via ModSaveBackups.
    /// </summary>
    [Serializable]
    public class SailMasterSaveData
    {
        /// <summary>
        /// One list per group (indices 0–5).  Each inner list holds the
        /// transform-path identifiers of the sails that belong to that group.
        /// </summary>
        public List<List<string>> groups;
    }
}
