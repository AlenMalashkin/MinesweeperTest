using System.Collections.Generic;
using Project.Code.Infrastructure.Configs;
using Project.Code.Logic.Cells;

namespace Project.Code.Logic.Field
{
    public class CellsOpener
    {
        private readonly IField _field;
        private readonly FieldConfig _fieldConfig;

        public CellsOpener(IField field, FieldConfig fieldConfig)
        {
            _field = field;
            _fieldConfig = fieldConfig;
        }

        public void OpenCellsWithoutMines(int startX, int startY)
        {
            var field = _field.CellModels;
            var width = _fieldConfig.FieldWidth;
            var height = _fieldConfig.FieldHeight;

            if (!InBounds(startX, startY, width, height))
            {
                return;
            }

            var start = field[startX, startY];

            if (start.IsOpened)
            {
                return;
            }

            if (start.Type == CellType.WithMine)
            {
                _field.CellModels[startX, startY].OpenCell();
                _field.CellViews[startX, startY].OpenCell(_field.CellModels[startX, startY].MinesInNeighbours, start.Type);
                return;
            }

            var queue = new Queue<(int x, int y)>();
            queue.Enqueue((startX, startY));

            while (queue.Count > 0)
            {
                var (x, y) = queue.Dequeue();
                var cell = field[x, y];

                if (cell.IsOpened)
                {
                    continue;
                }

                if (cell.Type == CellType.WithMine)
                {
                    continue;
                }

                cell.OpenCell();
                _field.CellViews[x, y].OpenCell(_field.CellModels[x, y].MinesInNeighbours, _field.CellModels[x, y].Type);

                if (cell.MinesInNeighbours != 0)
                {
                    continue;
                }

                for (var deltaY = -1; deltaY <= 1; deltaY++)
                {
                    for (var deltaX = -1; deltaX <= 1; deltaX++)
                    {
                        if (deltaX == 0 && deltaY == 0) continue;

                        var neighbourX = x + deltaX;
                        var neighbourY = y + deltaY;

                        if (!InBounds(neighbourX, neighbourY, width, height))
                        {
                            continue;
                        }

                        var neighbour = field[neighbourX, neighbourY];

                        if (!neighbour.IsOpened && neighbour.Type != CellType.WithMine)
                        {
                            queue.Enqueue((neighbourX, neighbourY));
                        }
                    }
                }
            }
        }

        private bool InBounds(int x, int y, int width, int height)
        {
          return x >= 0 && y >= 0 && x < width && y < height;
        } 
    }
}