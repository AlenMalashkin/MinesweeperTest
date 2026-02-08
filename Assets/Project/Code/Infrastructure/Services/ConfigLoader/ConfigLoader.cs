using UnityEngine;

namespace Project.Code.Infrastructure.Services.ConfigLoader
{
    public class ConfigLoader : IConfigLoader
    {
        private const string ConfigsDirectory = "Configs";
        
        public TConfig LoadScriptableObjectConfig<TConfig>(string path) where TConfig : ScriptableObject
        {
            return Resources.Load<TConfig>(ConfigsDirectory + "/" + path);
        }
    }
}