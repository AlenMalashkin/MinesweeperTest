using UnityEngine;
using UnityEngine.UI;

namespace Project.Code.UI.GameResultWindow
{
    public class ResultWindow : MonoBehaviour
    {
        public Button RestartButton => restartButon;
        
        [SerializeField] private Button restartButon;
        
        public void Show()
        {
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}