using Project.Code.Infrastructure.Services;

namespace Project.Code.Logic.Field
{
    public interface ICellClickSubscriber : IService
    {
        void SubscribeOnCellLeftClicks();
        void UnSubscribeOnCellLeftClicks();
        void SubscribeOnCellRightClicks();
        void UnSubscribeOnCellRightClicks();
    }
}