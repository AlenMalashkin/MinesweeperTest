using System;
using System.Collections;
using UnityEngine.SceneManagement;

namespace Project.Code.Infrastructure.SceneLoader
{
    public class SceneLoader : ISceneLoader
    {
        private ICoroutineRunner _coroutineRunner;

        public SceneLoader(ICoroutineRunner coroutineRunner)
        {
            _coroutineRunner = coroutineRunner;
        }

        public void LoadSceneAsync(string sceneId, Action onLoad = null)
        {
            if (SceneManager.GetActiveScene().name == sceneId)
            {
                onLoad?.Invoke();
                return;
            }
            
            _coroutineRunner.StartCoroutine(LoadScene(sceneId, onLoad));
        }

        private IEnumerator LoadScene(string sceneId, Action onLoad)
        {
            var handle = SceneManager.LoadSceneAsync(sceneId);

            while (!handle.isDone)
            {
                yield return null;
            }
            
            onLoad?.Invoke();
        }

        public void LoadSceneAsync(string sceneId)
        {
            throw new NotImplementedException();
        }
    }
}