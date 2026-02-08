namespace Project.Code.Views.FieldViews
{
    public struct Coordinate
    {
        public readonly int Column;
        public readonly int Row;

        public Coordinate(int column, int row)
        {
            Column = column;
            Row = row;
        }
    }
}