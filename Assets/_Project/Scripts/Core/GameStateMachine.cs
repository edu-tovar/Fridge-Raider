namespace FridgeRaider.Core
{
    /// <summary>Keeps the current screen of the game loop and moves from one to the next.</summary>
    public sealed class GameStateMachine
    {
        /// <summary>Null until the first change of state.</summary>
        public IGameState Current { get; private set; }

        /// <summary>Exits the current state before entering the next one.</summary>
        public void ChangeState(IGameState next)
        {
            Current?.Exit();
            Current = next;
            Current.Enter();
        }

        public void Tick(float dt)
        {
            Current?.Tick(dt);
        }
    }
}
