using CodeBase.Data.Provider;

namespace Data.User
{
    public class UserController : BaseController<User>
    {
        public UserController(KeysProviderPrefixDecorator keysProvider, IDataProvider dataProvider) : base(keysProvider, dataProvider)
        {
        }

        protected override void SubscribeOnChanges()
        {
        }
    }
}