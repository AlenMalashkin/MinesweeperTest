using UnityEngine;

namespace Project.Code.Infrastructure.Services.ConfigLoader
{
    public interface IConfigLoader : IService
    {
        TConfig LoadScriptableObjectConfig<TConfig>(string path) where TConfig : ScriptableObject;
    }
}