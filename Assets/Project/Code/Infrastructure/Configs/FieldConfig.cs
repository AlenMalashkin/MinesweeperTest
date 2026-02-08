using Project.Code.Views.FieldViews;
using UnityEngine;

namespace Project.Code.Infrastructure.Configs
{
    [CreateAssetMenu(fileName = "FieldConfig", menuName = "Configs/Field", order = 0)]
    public class FieldConfig : ScriptableObject
    {
        public int FieldWidth => fieldWidth;
        public int FieldHeight => fieldHeight;
        public int MinesCount => minesCount;
        public float CellSize => cellSize;
        public CellView CellViewPrefab => cellViewPrefab;
        
        [Range(5, 10)] [SerializeField] private int fieldWidth;
        [Range(5, 10)] [SerializeField] private int fieldHeight;
        [Range(5, 10)] [SerializeField] private int minesCount;
        [SerializeField] private float cellSize;
        [SerializeField] private CellView cellViewPrefab;
    }
}