using Project.Code.Infrastructure.Configs;
using Project.Code.Infrastructure.Factories;
using Project.Code.Infrastructure.SceneLoader;
using Project.Code.Infrastructure.Services;
using Project.Code.Infrastructure.Services.ConfigLoader;

namespace Project.Code.Infrastructure.GameStateMachine.States
{
    public class BootstrapState : IState
    {
        private const string BootstrapSceneId = "Bootstrap";

        private readonly IGameStateMachine _gameStateMachine;
        private readonly ISceneLoader _sceneLoader;

        public BootstrapState(IGameStateMachine gameStateMachine, ISceneLoader sceneLoader)
        {
            _gameStateMachine = gameStateMachine;
            _sceneLoader = sceneLoader;
        }

        public void Enter()
        {
            _sceneLoader.LoadSceneAsync(BootstrapSceneId, OnLoad);
        }

        private void OnLoad()
        {
            _gameStateMachine.Enter<GamePrepareState>();
        }

        public void Exit()
        {
            
        }
    }
}