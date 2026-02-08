namespace Project.Code.Infrastructure.Services.Input
{
    public interface IInputService : IService
    {
        bool ReadRestartKey();
    }
}