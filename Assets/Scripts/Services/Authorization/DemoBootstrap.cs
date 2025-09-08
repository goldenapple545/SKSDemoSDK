using System;
using UnityEngine;

namespace Services.Authorization
{
    public class DemoBootstrap: MonoBehaviour
    {
        [SerializeField] private AppAuthorizationCanvas appAuthorizationCanvas;

        private void Start()
        {
            appAuthorizationCanvas.Show();
        }
    }
}