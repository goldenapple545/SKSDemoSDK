using CodeBase.Data.Provider;
using Data.User;
using Services.Authorization;
using DIService = Services.DI;
using UnityEngine;

namespace Services
{
    public class Registrator : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod]
        static void RegisterAllSystems()
        {
            DIService.Register<UserController>(new UserController(new KeysProviderPrefixDecorator("Base", new SaveDataKeysProvider()),
                new LocalDataProvider()));
            DIService.Register<AuthorizationService>(new AuthorizationService());
        }
    }
}