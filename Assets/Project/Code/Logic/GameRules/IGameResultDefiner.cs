using Project.Code.Infrastructure.Services;
using Project.Code.Logic.Cells;

namespace Project.Code.Logic.GameRules
{
    public interface IGameResultDefiner : IService
    {
        GameResult ReturnGameResult(CellType cellType);
    }
}