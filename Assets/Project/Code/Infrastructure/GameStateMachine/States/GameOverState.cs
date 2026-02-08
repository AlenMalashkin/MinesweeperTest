using Project.Code.Infrastructure.Factories.UIFactory;
using Project.Code.UI.GameResultWindow;

namespace Project.Code.Infrastructure.GameStateMachine.States
{
    public class GameOverState : IState
    {
        private readonly IGameStateMachine _gameStateMachine;
        private readonly IUIFactory _uiFactory;

        private ResultWindow _resultWindow;

        public GameOverState(IGameStateMachine gameStateMachine, IUIFactory uiFactory)
        {
            _gameStateMachine = gameStateMachine;
            _uiFactory = uiFactory;
        }

        public void Enter()
        {
            if (_resultWindow == null)
            {
                _resultWindow = _uiFactory.CreateResultWindow();
            }
            
            _resultWindow.Show();
            
            _resultWindow.RestartButton.onClick.AddListener(Restart);
        }

        public void Exit()
        {
            _resultWindow.Hide();
            
            _resultWindow.RestartButton.onClick.RemoveListener(Restart);
        }

        private void Restart()
        {
            _gameStateMachine.Enter<GamePrepareState>();
        }
    }
}