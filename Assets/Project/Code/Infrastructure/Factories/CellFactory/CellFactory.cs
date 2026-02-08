using Project.Code.Logic.Cells;
using Project.Code.Views.FieldViews;
using UnityEngine;

namespace Project.Code.Infrastructure.Factories
{
    public class CellFactory : ICellFactory
    {
        private readonly CellView _cellViewPrefab;

        public CellFactory(CellView cellViewPrefab)
        {
            _cellViewPrefab = cellViewPrefab;
        }

        public CellView CreateCellView()
        {
            return Object.Instantiate(_cellViewPrefab, Vector3.zero, Quaternion.identity);
        }

        public CellModel CreateCellModel()
        {
            return new CellModel(CellType.Empty, isOpened: false);
        }
    }
}