using Project.Code.Infrastructure.Configs;
using Project.Code.Infrastructure.Factories;
using Project.Code.Logic.Cells;
using Project.Code.Utils;
using Project.Code.Views.FieldViews;
using UnityEngine;

namespace Project.Code.Logic.Field
{
    public class FieldInitializer : IFieldInitializer
    {
        private readonly ICellFactory _cellFactory;
        private readonly FieldConfig _fieldConfig;
        private readonly IField _field;
        private readonly MinePlacer _minePlacer;
        private readonly MinesInNeighboursCounter _minesInNeighboursCounter;

        public FieldInitializer(ICellFactory cellFactory, FieldConfig fieldConfig, IField field)
        {
            _cellFactory = cellFactory;
            _fieldConfig = fieldConfig;
            _field = field;
            _minePlacer = new MinePlacer(fieldConfig, field);
            _minesInNeighboursCounter = new MinesInNeighboursCounter(fieldConfig, field);
        }

        public void InitializeStartField()
        {
            var cellViewsPool = new Pool<CellView>(_cellFactory.CreateCellView, onRelease: cellView =>
            {
                cellView.ResetCell();
            });
            var cellModelsPool = new Pool<CellModel>(_cellFactory.CreateCellModel, onRelease: model =>
            {
                model.ResetCell();
            });

            foreach (var cellView in _field.CellViews)
            {
                cellViewsPool.Release(cellView);
            }
            
            foreach (var cellModel in _field.CellModels)
            {
                cellModelsPool.Release(cellModel);
            }
            
            for (var i = 0; i < _fieldConfig.FieldWidth; i++)
            {
                for (var j = 0; j < _fieldConfig.FieldHeight; j++)
                {
                    var cellView = cellViewsPool.Get();
                    cellView.transform.position = new Vector2(i * _fieldConfig.CellSize, j * _fieldConfig.CellSize);
                    cellView.SetCoordinates(new Coordinate(column: j, row: i));
                    
                    _field.CellViews[i, j] = cellView;
                    _field.CellModels[i, j] = cellModelsPool.Get();
                }
            }
        }

        public void InitializeGameField()
        {
            CalculateStartCoordinates(out var startX, out var startY);

            _minePlacer.PlaceMines(startX, startY);
            
            _minesInNeighboursCounter.CountMinesInNeighbours();
            
            _field.CellViews[startX, startY].OpenCell(_field.CellModels[startX, startY].MinesInNeighbours, CellType.Empty);
        }
        
        private void CalculateStartCoordinates(out int startX, out int startY)
        {
            startX = 0;
            startY = 0;

            for (var i = 0; i < _field.CellModels.GetLength(0); i++)
            {
                for (var j = 0; j < _field.CellModels.GetLength(1); j++)
                {
                    if (!_field.CellModels[i, j].IsOpened)
                    {
                        continue;
                    }

                    startX = i;
                    startY = j;
                    break;
                }
            }
        }
    }
}