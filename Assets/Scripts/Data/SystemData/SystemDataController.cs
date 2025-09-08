using CodeBase.Data.Provider;
using Data.User;

namespace CodeBase.Data.SystemData
{
    public class SystemDataController: BaseController<SystemData>
    {
        private const string PATH_MODULE_DATA = "Data";
        
        public SystemDataController(IKeysProvider keysProvider, IDataProvider dataProvider) : base(keysProvider, dataProvider)
        {
        }

        protected override void SubscribeOnChanges()
        {
        }
    }
}