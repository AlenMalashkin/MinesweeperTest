using Project.Code.Infrastructure.Configs;
using Project.Code.Infrastructure.Factories;
using Project.Code.Infrastructure.Factories.UIFactory;
using Project.Code.Infrastructure.GameStateMachine;
using Project.Code.Infrastructure.GameStateMachine.States;
using Project.Code.Infrastructure.SceneLoader;
using Project.Code.Infrastructure.Services;
using Project.Code.Infrastructure.Services.ConfigLoader;
using Project.Code.Infrastructure.Services.Input;
using Project.Code.Logic.Camera;
using Project.Code.Logic.Field;
using Project.Code.Logic.GameRules;

namespace Project.Code.Infrastructure
{
    public class Game
    {
        private IGameStateMachine _gameStateMachine;
        private IInputService _inputService;
        
        public void Start(ICoroutineRunner coroutineRunner)
        {
            RegisterServices();
         
            _gameStateMachine = new GameStateMachine.GameStateMachine(new SceneLoader.SceneLoader(coroutineRunner));
            
            _gameStateMachine.Enter<BootstrapState>();
        }

        public void Update()
        {
            if (_inputService.ReadRestartKey())
            {
                _gameStateMachine.Enter<GamePrepareState>();
            }
        }

        private void RegisterServices()
        {
            RegisterInputService();
            var configLoader = RegisterConfigLoader();
            var fieldConfig = configLoader.LoadScriptableObjectConfig<FieldConfig>("FieldConfig");
            var cellFactory = RegisterCellFactory(fieldConfig);
            var windowsConfig = configLoader.LoadScriptableObjectConfig<WindowConfig>("WindowsConfig");
            RegisterUIFactory(windowsConfig);
            RegisterField(fieldConfig, cellFactory);
            RegisterCamera(fieldConfig);
            RegisterGameResultDefiner(fieldConfig, ServiceLocator.Container.Resolve<IField>());
        }

        private void RegisterInputService()
        {
            _inputService = new InputService();
            ServiceLocator.Container.RegisterSingle(_inputService);
        }

        private IConfigLoader RegisterConfigLoader()
        {
            IConfigLoader configLoader = new ConfigLoader();
            ServiceLocator.Container.RegisterSingle(configLoader);
            return configLoader;
        }

        private ICellFactory RegisterCellFactory(FieldConfig fieldConfig)
        {
            ICellFactory cellFactory = new CellFactory(fieldConfig.CellViewPrefab);
            ServiceLocator.Container.RegisterSingle(cellFactory);
            return cellFactory;
        }

        private void RegisterField(FieldConfig fieldConfig, ICellFactory cellFactory)
        {
            IField field = new Field(fieldConfig);
            IFieldInitializer fieldInitializer = new FieldInitializer(cellFactory, fieldConfig, field);
            var fieldLogic = new FieldClickHandler(field, new CellsOpener(field, fieldConfig));
            ICellClickSubscriber cellClickSubscriber = new CellClickSubscriber(fieldConfig, field, fieldLogic);
            
            ServiceLocator.Container.RegisterSingle(field);
            ServiceLocator.Container.RegisterSingle(fieldInitializer);
            ServiceLocator.Container.RegisterSingle(cellClickSubscriber);
        }

        private void RegisterCamera(FieldConfig fieldConfig)
        {
            ICameraFitter cameraFitter = new CameraFitter(fieldConfig);
            ServiceLocator.Container.RegisterSingle(cameraFitter);
        }

        private void RegisterGameResultDefiner(FieldConfig fieldConfig, IField field)
        {
            IGameResultDefiner gameResultDefiner = new GameResultDefiner(fieldConfig, field);
            ServiceLocator.Container.RegisterSingle(gameResultDefiner);
        }

        private void RegisterUIFactory(WindowConfig windowConfig)
        {
            IUIFactory uiFactory = new UIFactory(windowConfig);
            ServiceLocator.Container.RegisterSingle(uiFactory);
        }
    }
}