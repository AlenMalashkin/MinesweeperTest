using UnityEngine;

namespace Project.Code.Infrastructure
{
    public class GameRunner : MonoBehaviour
    {
        [SerializeField] private GameBootstrap gameBootstrapPrefab;
        
        private void Awake()
        {
            if (FindObjectOfType<GameBootstrap>() == null)
            {
                Instantiate(gameBootstrapPrefab);
            }
        }
    }
}
