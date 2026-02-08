using Project.Code.Infrastructure.Configs;
using Project.Code.Logic.Cells;
using Project.Code.Views.FieldViews;

namespace Project.Code.Logic.Field
{
    public class Field : IField
    {
        public CellView[,] CellViews => _cellViews;
        public CellModel[,] CellModels => _cellModels;
        
        private readonly CellView[,] _cellViews;
        private readonly CellModel[,] _cellModels;

        public Field(FieldConfig fieldConfig)
        {
            _cellViews = new CellView[fieldConfig.FieldWidth, fieldConfig.FieldHeight];
            _cellModels = new CellModel[fieldConfig.FieldWidth, fieldConfig.FieldHeight];
        }
        
        public void ShowMines()
        {
            for (int i = 0; i < _cellModels.GetLength(0); i++)
            {
                for (int j = 0; j < _cellModels.GetLength(1); j++)
                {
                    if (_cellModels[i, j].Type == CellType.WithMine)
                    {
                        _cellViews[i, j].ShowMine();
                    }
                }
            }
        }
    }
}