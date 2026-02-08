using Project.Code.UI.GameResultWindow;
using UnityEngine;

namespace Project.Code.Infrastructure.Configs
{
    [CreateAssetMenu(fileName = "WindowsConfig", menuName = "Windows", order = 0)]
    public class WindowConfig : ScriptableObject
    {
        public ResultWindow ResultWindow => resultWindow;
        [SerializeField] private ResultWindow resultWindow;
    }
}