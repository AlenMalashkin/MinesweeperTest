using System.Linq;
using Project.Code.Infrastructure.Configs;
using Project.Code.Infrastructure.GameStateMachine.States;
using Project.Code.Logic.Cells;
using Project.Code.Logic.Field;

namespace Project.Code.Logic.GameRules
{
    public class GameResultDefiner : IGameResultDefiner
    {
        private readonly IField _field;
        private readonly int _totalSafeCells;

        public GameResultDefiner(FieldConfig fieldConfig, IField field)
        {
            _field = field;
            _totalSafeCells = fieldConfig.FieldWidth * fieldConfig.FieldHeight - fieldConfig.MinesCount;
        }

        public GameResult ReturnGameResult(CellType cellType)
        {
            if (cellType == CellType.WithMine)
            {
                return GameResult.Lose;
            }

            var counter = _field.CellModels.Cast<CellModel>().Count(cellModel => cellModel.IsOpened);

            return counter >= _totalSafeCells ? GameResult.Win : GameResult.None;
        }
    }
}