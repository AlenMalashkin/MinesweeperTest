using Project.Code.Infrastructure.Configs;
using Project.Code.Logic.Cells;

namespace Project.Code.Logic.Field
{
    internal sealed class MinesInNeighboursCounter
    {
        private readonly IField _field;
        private readonly FieldConfig _fieldConfig;

        internal MinesInNeighboursCounter(FieldConfig fieldConfig, IField field)
        {
            _field = field;
            _fieldConfig = fieldConfig;
        }

        internal void CountMinesInNeighbours()
        {
            var cells = _field.CellModels;
            var width = _fieldConfig.FieldWidth;
            var height = _fieldConfig.FieldHeight;
            
            for (var y = 0; y < height; y++)
            {
                for (var x = 0; x < width; x++)
                {
                    if (cells[x, y].Type == CellType.WithMine)
                    {
                        cells[x, y].UpdateMinesCountInNeighbours(0);
                        continue;
                    }

                    var count = 0;
                    
                    for (var deltaY = -1; deltaY <= 1; deltaY++)
                    {
                        for (var deltaX = -1; deltaX <= 1; deltaX++)
                        {
                            if (deltaX == 0 && deltaY == 0)
                            {
                                continue;
                            }

                            var neighbourX = x + deltaX;
                            var neighbourY = y + deltaY;
                            
                            if (neighbourX < 0 || neighbourY < 0 || neighbourX >= width || neighbourY >= height)
                            {
                                continue;
                            }

                            if (cells[neighbourX, neighbourY].Type == CellType.WithMine)
                            {
                                count++;
                            }
                        }
                    }

                    cells[x, y].UpdateMinesCountInNeighbours(count);
                }
            }
        }
    }
}