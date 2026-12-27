namespace FridgeRaider.Core
{
    /// <summary>A screen of the game loop.</summary>
    public interface IGameState
    {
        void Enter();
        void Tick(float dt);
        void Exit();
    }
}
