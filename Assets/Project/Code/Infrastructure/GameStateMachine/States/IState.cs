namespace Project.Code.Infrastructure.GameStateMachine.States
{
    public interface IState : IExitableState, IEnterableState
    {
    }
    
    public interface IEnterableState
    {
        void Enter();
    }

    public interface IExitableState
    {
        void Exit();
    }
}