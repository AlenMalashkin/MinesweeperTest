using Project.Code.Logic.Field;
using Project.Code.Logic.GameRules;
using Project.Code.Views.FieldViews;

namespace Project.Code.Infrastructure.GameStateMachine.States
{
    public class GameState : IState
    {
        private readonly GameStateMachine _gameStateMachine;
        private readonly IFieldInitializer _fieldInitializer;
        private readonly ICellClickSubscriber _cellClickSubscriber;
        private readonly IField _field;
        private readonly IGameResultDefiner _gameResultDefiner;

        public GameState(GameStateMachine gameStateMachine, IFieldInitializer fieldInitializer,
            ICellClickSubscriber cellClickSubscriber, IField field, IGameResultDefiner gameResultDefiner)
        {
            _gameStateMachine = gameStateMachine;
            _fieldInitializer = fieldInitializer;
            _cellClickSubscriber = cellClickSubscriber;
            _field = field;
            _gameResultDefiner = gameResultDefiner;
        }

        public void Enter()
        {
            _cellClickSubscriber.SubscribeOnCellLeftClicks();
            _cellClickSubscriber.SubscribeOnCellRightClicks();
            
            _fieldInitializer.InitializeGameField();

            SubscribeOnResultDefinition();
        }

        public void Exit()
        {
            _cellClickSubscriber.UnSubscribeOnCellLeftClicks();
            _cellClickSubscriber.UnSubscribeOnCellRightClicks();

            _field.ShowMines();
            
            UnSubscribeOnResultDefinition();
        }

        private void SubscribeOnResultDefinition()
        {
            for (int i = 0; i < _field.CellViews.GetLength(0); i++)
            {
                for (int j = 0; j < _field.CellViews.GetLength(1); j++)
                {
                    _field.CellViews[i, j].LeftClick += DefineResult;
                }
            }
        }

        private void UnSubscribeOnResultDefinition()
        {
            for (int i = 0; i < _field.CellViews.GetLength(0); i++)
            {
                for (int j = 0; j < _field.CellViews.GetLength(1); j++)
                {
                    _field.CellViews[i, j].LeftClick -= DefineResult;
                }
            }
        }

        private void DefineResult(Coordinate coordinates)
        {
            var gameResult = _gameResultDefiner.ReturnGameResult(_field.CellModels[coordinates.Row, coordinates.Column].Type);

            if (gameResult != GameResult.None)
            {
                _gameStateMachine.Enter<GameOverState>();
            }
        }
    }
}