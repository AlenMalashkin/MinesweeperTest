using Project.Code.Infrastructure.Services;
using Project.Code.Logic.Cells;
using Project.Code.Views.FieldViews;
using UnityEngine;

namespace Project.Code.Infrastructure.Factories
{
    public interface ICellFactory : IService
    {
        CellView CreateCellView();
        CellModel CreateCellModel();
    }
}