using MvcSync.Enums;

namespace MvcSync.Models
{
    internal class CompareClassPropertyModel
    {
        public string Name { get; set; }
        public string DataTypeName { get; set; }
        public DataType DataType { get; set; }
        public SyncType SyncStatus { get; set; } = SyncType.DeSynced;
    }
}
