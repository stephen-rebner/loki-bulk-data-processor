using System;

namespace Loki.BulkDataProcessor.Mappings.Interfaces
{
    /// <summary>Reserved: primary-key mapping is not implemented and no mapping step returns this interface.</summary>
    [Obsolete(ObsoleteMessage)]
    public interface IAsPrimaryKey
    {
        /// <summary>
        /// Maps the object property / in-memory datatable column as the primary key
        /// </summary>
        void AsPrimaryKey();

        internal const string ObsoleteMessage =
            "IAsPrimaryKey was never implemented: no mapping step returns it and AsPrimaryKey has no effect. It will be removed in 10.0.";
    }
}
