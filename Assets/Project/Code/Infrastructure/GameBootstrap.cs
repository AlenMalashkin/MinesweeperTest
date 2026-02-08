using Project.Code.Infrastructure.SceneLoader;
using UnityEngine;

namespace Project.Code.Infrastructure
{
    public class GameBootstrap : MonoBehaviour, ICoroutineRunner
    {
        private Game _game;
        
        private void Awake()
        {
            DontDestroyOnLoad(this);

            _game = new Game();
            _game.Start(this);
        }

        private void Update()
        {
            _game.Update();
        }
    }
}