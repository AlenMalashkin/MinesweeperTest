using Project.Code.Infrastructure.Services;
using Project.Code.UI.GameResultWindow;

namespace Project.Code.Infrastructure.Factories.UIFactory
{
    public interface IUIFactory : IService
    {
        ResultWindow CreateResultWindow();
    }
}