namespace Project.Code.Logic.Cells
{
    public class CellModel
    {
        public CellType Type => _type;
        public int MinesInNeighbours => _minesInNeighbours;
        public bool IsOpened => _isOpened;
        
        private CellType _type;
        private int _minesInNeighbours;
        private bool _isOpened;

        public CellModel(CellType type, bool isOpened)
        {
            _type = type;
            _isOpened = isOpened;
        }

        public void UpdateCellType(CellType cellType)
        {
            _type = cellType;
        }

        public void UpdateMinesCountInNeighbours(int count)
        {
            _minesInNeighbours = count;
        }

        public void OpenCell()
        {
            _isOpened = true;
        }

        public void ResetCell()
        {
            _isOpened = false;
            _minesInNeighbours = 0;
            _type = CellType.Empty;
        }
    }
}