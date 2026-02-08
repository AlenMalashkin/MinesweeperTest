using System;
using Project.Code.Infrastructure.Configs;
using Project.Code.Infrastructure.Factories;
using Project.Code.Logic.Cells;
using Project.Code.Views.FieldViews;
using UnityEngine;

namespace Project.Code.Logic.Field
{
    public class Field : IField
    {
        public CellView[,] CellViews => _cellViews;
        public CellModel[,] CellModels => _cellModels;
        
        private readonly CellView[,] _cellViews;
        private readonly CellModel[,] _cellModels;

        public Field(FieldConfig fieldConfig)
        {
            _cellViews = new CellView[fieldConfig.FieldWidth, fieldConfig.FieldHeight];
            _cellModels = new CellModel[fieldConfig.FieldWidth, fieldConfig.FieldHeight];
        }
    }
}