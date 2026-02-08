using Project.Code.Infrastructure.Configs;

namespace Project.Code.Logic.Field
{
    public class CellClickSubscriber : ICellClickSubscriber
    {
        private readonly FieldConfig _fieldConfig;
        private readonly IField _field;
        private readonly FieldClickHandler _fieldClickHandler;

        public CellClickSubscriber(FieldConfig fieldConfig, IField field, FieldClickHandler fieldClickHandler)
        {
            _fieldConfig = fieldConfig;
            _field = field;
            _fieldClickHandler = fieldClickHandler;
        }

        public void SubscribeOnCellLeftClicks()
        {
            for (var i = 0; i < _fieldConfig.FieldWidth; i++)
            {
                for (var j = 0; j < _fieldConfig.FieldHeight; j++)
                {
                    _field.CellViews[i, j].LeftClick += _fieldClickHandler.OnCellLeftClick;
                }
            }
        }

        public void UnSubscribeOnCellLeftClicks()
        {
            for (var i = 0; i < _fieldConfig.FieldWidth; i++)
            {
                for (var j = 0; j < _fieldConfig.FieldHeight; j++)
                {
                    _field.CellViews[i, j].LeftClick -= _fieldClickHandler.OnCellLeftClick;
                }
            }
        }

        public void SubscribeOnCellRightClicks()
        {
            for (var i = 0; i < _fieldConfig.FieldWidth; i++)
            {
                for (var j = 0; j < _fieldConfig.FieldHeight; j++)
                {
                    _field.CellViews[i, j].RightClick += _fieldClickHandler.OnCellRightClick;
                }
            }
        }

        public void UnSubscribeOnCellRightClicks()
        {
            for (var i = 0; i < _fieldConfig.FieldWidth; i++)
            {
                for (var j = 0; j < _fieldConfig.FieldHeight; j++)
                {
                    _field.CellViews[i, j].RightClick -= _fieldClickHandler.OnCellRightClick;
                }
            }
        }
    }
}