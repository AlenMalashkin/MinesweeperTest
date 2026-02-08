using Project.Code.Infrastructure.Services;
using Project.Code.Logic.Cells;
using Project.Code.Views.FieldViews;

namespace Project.Code.Logic.Field
{
    public interface IField : IService
    {
        public CellView[,] CellViews { get; }
        public CellModel[,] CellModels { get; }
        public void ShowMines();
    }
}