using System;
using System.Collections.Generic;
using Project.Code.Infrastructure.Factories.UIFactory;
using Project.Code.Infrastructure.GameStateMachine.States;
using Project.Code.Infrastructure.SceneLoader;
using Project.Code.Infrastructure.Services;
using Project.Code.Logic.Camera;
using Project.Code.Logic.Field;
using Project.Code.Logic.GameRules;

namespace Project.Code.Infrastructure.GameStateMachine
{
    public class GameStateMachine : IGameStateMachine
    {
        private readonly Dictionary<Type, IEnterableState> _states;

        private IEnterableState _currentState;

        public GameStateMachine(ISceneLoader sceneLoader)
        {
            _states = new Dictionary<Type, IEnterableState>
            {
                [typeof(BootstrapState)] = new BootstrapState(this, sceneLoader),

                [typeof(GamePrepareState)] = new GamePrepareState(this, sceneLoader,
                    ServiceLocator.Container.Resolve<IFieldInitializer>(),
                    ServiceLocator.Container.Resolve<IField>(), ServiceLocator.Container.Resolve<ICameraFitter>()),

                [typeof(GameState)] = new GameState(this, ServiceLocator.Container.Resolve<IFieldInitializer>(),
                    ServiceLocator.Container.Resolve<ICellClickSubscriber>(),
                    ServiceLocator.Container.Resolve<IField>(),
                    ServiceLocator.Container.Resolve<IGameResultDefiner>()),

                [typeof(GameOverState)] = new GameOverState(this, ServiceLocator.Container.Resolve<IUIFactory>())
            };
        }

        public void Enter<T>() where T : IEnterableState
        {
            ChangeState<T>();
        }

        private void ChangeState<T>() where T : IEnterableState
        {
            if (_currentState is IExitableState exitableState)
            {
                exitableState.Exit();
            }

            var newState = _states[typeof(T)];
            _currentState = newState;
            newState?.Enter();
        }
    }
}