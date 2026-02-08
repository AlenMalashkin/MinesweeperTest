using Project.Code.Infrastructure.SceneLoader;
using Project.Code.Logic.Camera;
using Project.Code.Logic.Field;
using Project.Code.Views.FieldViews;

namespace Project.Code.Infrastructure.GameStateMachine.States
{
    public class GamePrepareState : IState
    {
        private const string MainSceneId = "Main";
        
        private readonly GameStateMachine _gameStateMachine;
        private readonly ISceneLoader _sceneLoader;
        private readonly IFieldInitializer _fieldInitializer;
        private readonly IField _field;
        private readonly ICameraFitter _cameraFitter;

        public GamePrepareState(GameStateMachine gameStateMachine, ISceneLoader sceneLoader,
            IFieldInitializer fieldInitializer, IField field, ICameraFitter cameraFitter)
        {
            _gameStateMachine = gameStateMachine;
            _sceneLoader = sceneLoader;
            _fieldInitializer = fieldInitializer;
            _field = field;
            _cameraFitter = cameraFitter;
        }

        public void Enter()
        {
            _sceneLoader.LoadSceneAsync(MainSceneId, OnLoad);
        }

        public void Exit()
        {
            UnSubscribeOnStarGame();
        }

        private void OnLoad()
        {
            _fieldInitializer.InitializeStartField();

            SubscribeOnStartGame();

            _cameraFitter.Fit();
        }

        private void SubscribeOnStartGame()
        {
            for (int i = 0; i < _field.CellViews.GetLength(0); i++)
            {
                for (int j = 0; j < _field.CellViews.GetLength(1); j++)
                {
                    _field.CellViews[i, j].LeftClick += StartGame;
                }
            }
        }

        private void UnSubscribeOnStarGame()
        {
            for (int i = 0; i < _field.CellViews.GetLength(0); i++)
            {
                for (int j = 0; j < _field.CellViews.GetLength(1); j++)
                {
                    _field.CellViews[i, j].LeftClick -= StartGame;
                }
            }
        }

        private void StartGame(Coordinate coordinate)
        {
            _field.CellModels[coordinate.Row, coordinate.Column].OpenCell();
            
            _gameStateMachine.Enter<GameState>();
        }
    }
}