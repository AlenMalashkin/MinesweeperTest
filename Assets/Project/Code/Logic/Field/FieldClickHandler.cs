using Project.Code.Views.FieldViews;

namespace Project.Code.Logic.Field
{
    public class FieldClickHandler
    {
        private readonly IField _field;
        private readonly CellsOpener _cellsOpener;

        public FieldClickHandler(IField field, CellsOpener cellsOpener)
        {
            _field = field;
            _cellsOpener = cellsOpener;
        }

        public void OnCellLeftClick(Coordinate coordinate)
        {
            var cellView = _field.CellViews[coordinate.Row, coordinate.Column];
            var cellModel = _field.CellModels[coordinate.Row, coordinate.Column];

            if (cellView.IsFlagged || cellModel.IsOpened)
            {
                return;
            }

            _cellsOpener.OpenCellsWithoutMines(coordinate.Row, coordinate.Column);
        }

        public void OnCellRightClick(Coordinate coordinate)
        {
            var cellView = _field.CellViews[coordinate.Row, coordinate.Column];
            var cellModel = _field.CellModels[coordinate.Row, coordinate.Column];

            if (cellModel.IsOpened)
            {
                return;
            }

            cellView.SwitchFlag();
        }
    }
}