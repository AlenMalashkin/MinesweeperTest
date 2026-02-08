using System;
using System.Collections.Generic;
using System.Linq;
using Project.Code.Logic.Cells;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Project.Code.Views.FieldViews
{
    [Serializable]
    public class CellSprite
    {
        public int Number => number;
        public Sprite Sprite => sprite;
        
        [SerializeField] private int number;
        [SerializeField] private Sprite sprite;
    }

    [RequireComponent(typeof(SpriteRenderer))]
    public class CellView : MonoBehaviour, IPointerClickHandler
    {
        public event Action<Coordinate> LeftClick;
        public event Action<Coordinate> RightClick;

        public bool IsFlagged => _isFlagged;

        [SerializeField] private CellSprite[] sprites;
        [SerializeField] private Sprite defaultSprite;
        [SerializeField] private Sprite mineSprite;

        private Coordinate _cellCoordinates;
        private SpriteRenderer _renderer;
        private bool _isFlagged;
        private Dictionary<int, Sprite> _cellViews;

        private void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
            _cellViews = sprites.ToDictionary(x => x.Number, x => x.Sprite);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                LeftClick?.Invoke(_cellCoordinates);
            }

            if (eventData.button == PointerEventData.InputButton.Right)
            {
                RightClick?.Invoke(_cellCoordinates);
            }
        }

        public void SetCoordinates(Coordinate coordinates)
        {
            _cellCoordinates = coordinates;
        }

        public void OpenCell(int minesCount, CellType cellType)
        {
            _renderer.sprite = cellType switch
            {
                CellType.Empty => _cellViews[minesCount],
                CellType.WithMine => mineSprite,
                _ => throw new ArgumentOutOfRangeException(nameof(cellType), cellType, null)
            };
        }

        public void SwitchFlag()
        {
            _isFlagged = !_isFlagged;

            _renderer.color = _isFlagged ? Color.red : Color.white;
        }

        public void ShowMine()
        {
            _renderer.sprite = mineSprite;
        }

        public void ResetCell()
        {
            _renderer.sprite = defaultSprite;
            _renderer.color = Color.white;
            _isFlagged = false;
        }
    }
}