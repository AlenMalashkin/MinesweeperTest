using Project.Code.Infrastructure.GameStateMachine.States;

namespace Project.Code.Infrastructure.GameStateMachine
{
    public interface IGameStateMachine
    {
        void Enter<T>() where T : IEnterableState;
    }
}