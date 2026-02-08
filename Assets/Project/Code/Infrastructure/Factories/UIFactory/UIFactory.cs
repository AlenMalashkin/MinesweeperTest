using Project.Code.Infrastructure.Configs;
using Project.Code.UI.GameResultWindow;
using UnityEngine;

namespace Project.Code.Infrastructure.Factories.UIFactory
{
    public class UIFactory : IUIFactory
    {
        private readonly WindowConfig _windowConfig;

        public UIFactory(WindowConfig windowConfig)
        {
            _windowConfig = windowConfig;
        }

        public ResultWindow CreateResultWindow()
        {
            return Object.Instantiate(_windowConfig.ResultWindow);
        }
    }
}