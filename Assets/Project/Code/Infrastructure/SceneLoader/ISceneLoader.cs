using System;
using System.Collections;
using UnityEngine;

namespace Project.Code.Infrastructure.SceneLoader
{
    public interface ICoroutineRunner
    {
        Coroutine StartCoroutine(IEnumerator enumerator);
    }
    
    public interface ISceneLoader
    {
        void LoadSceneAsync(string sceneId, Action onLoad = null);
    }
}