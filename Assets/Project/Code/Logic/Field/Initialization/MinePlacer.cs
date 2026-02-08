using System.Collections.Generic;
using Project.Code.Infrastructure.Configs;
using Project.Code.Logic.Cells;
using UnityEngine;

namespace Project.Code.Logic.Field
{
    internal sealed class MinePlacer
    {
        private readonly FieldConfig _fieldConfig;
        private readonly IField _field;
        private readonly System.Random _random;

        internal MinePlacer(FieldConfig fieldConfig, IField field, int? seed = null)
        {
            _fieldConfig = fieldConfig;
            _field = field;
            _random = seed.HasValue ? new System.Random(seed.Value) : new System.Random();
        }

        internal void PlaceMines(int startX, int startY)
        {
            var cells = _field.CellModels;
            var fieldWidth = _fieldConfig.FieldWidth;
            var fieldHeight = _fieldConfig.FieldHeight;
            var minesCount = Mathf.Clamp(_fieldConfig.MinesCount, 0, fieldWidth * fieldHeight - 1);

            var forbidden = CollectForbiddenCells(startX, startY);

            var candidates = CollectMineCellCandidates(forbidden);

            ShuffleMineCellCandidates(candidates);

            for (var i = 0; i < minesCount; i++)
            {
                FromFieldIndex(candidates[i], fieldWidth, out int coordinateX, out int coordinateY);
                cells[coordinateX, coordinateY].UpdateCellType(CellType.WithMine);
            }
        }

        private HashSet<int> CollectForbiddenCells(int startX, int startY)
        {
            var fieldWidth = _fieldConfig.FieldWidth;
            var fieldHeight = _fieldConfig.FieldHeight;

            var forbidden = new HashSet<int>
            {
                ToFieldIndex(startX, startY, fieldWidth)
            };

            for (var deltaY = -1; deltaY <= 1; deltaY++)
            {
                for (var deltaX = -1; deltaX <= 1; deltaX++)
                {
                    var neighbourX = startX + deltaX;
                    var neighbourY = startY + deltaY;

                    if (deltaX == 0 && deltaY == 0)
                    {
                        continue;
                    }

                    if (neighbourX < 0 || neighbourY < 0 || neighbourX >= fieldWidth || neighbourY >= fieldHeight)
                    {
                        continue;
                    }

                    forbidden.Add(ToFieldIndex(neighbourX, neighbourY, fieldWidth));
                }
            }

            return forbidden;
        }

        private List<int> CollectMineCellCandidates(HashSet<int> forbidden)
        {
            var fieldWidth = _fieldConfig.FieldWidth;
            var fieldHeight = _fieldConfig.FieldHeight;
            var candidates = new List<int>(fieldWidth * fieldHeight);

            for (var y = 0; y < fieldHeight; y++)
            {
                for (var x = 0; x < fieldWidth; x++)
                {
                    var candidateIndex = ToFieldIndex(x, y, fieldWidth);

                    if (!forbidden.Contains(candidateIndex))
                    {
                        candidates.Add(candidateIndex);
                    }
                }
            }

            return candidates;
        }

        private void ShuffleMineCellCandidates(List<int> list)
        {
            for (var i = list.Count - 1; i > 0; i--)
            {
                var j = _random.Next(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }

        private int ToFieldIndex(int x, int y, int width)
        {
            return y * width + x;
        }

        private void FromFieldIndex(int index, int width, out int x, out int y)
        {
            y = index / width;
            x = index - y * width;
        }
    }
}