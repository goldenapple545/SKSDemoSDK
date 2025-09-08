using System.Collections.Generic;
using Data.User;

namespace CodeBase.Data.SystemData
{
    public class SystemData: IAbstractData
    {
        public string AppKey { get; set; }
        public List<string> LocalKeys { get; set; }

        public SystemData()
        {
            LocalKeys = new();
        }
        
        public void SetValuesAsFromStart()
        {
            LocalKeys.Clear();
            AppKey = null;
        }
    }
}