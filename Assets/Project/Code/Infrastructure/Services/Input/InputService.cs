using UnityEngine;

namespace Project.Code.Infrastructure.Services.Input
{
    public class InputService : IInputService
    {
        public bool ReadRestartKey()
        {
            return UnityEngine.Input.GetKeyDown(KeyCode.Space);
        }
    }
}