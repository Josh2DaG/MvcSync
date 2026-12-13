using System.Collections.Generic;

namespace MvcSync.Models
{
    internal class CompareClassModel
    {
        public string Name { get; set; }
        internal List<CompareClassPropertyModel> Properties = new List<CompareClassPropertyModel>();
        public bool IsSynced { get; set; }
    }
}
