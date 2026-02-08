using Project.Code.Infrastructure.Services;

namespace Project.Code.Logic.Field
{
    public interface IFieldInitializer : IService
    {
        void InitializeStartField();
        void InitializeGameField();
    }
}