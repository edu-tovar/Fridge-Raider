namespace FridgeRaider.Core
{
    /// <summary>The main menu, the first screen of the game.</summary>
    public sealed class MainMenuState : IGameState
    {
        private readonly GameManager game;

        public MainMenuState(GameManager game)
        {
            this.game = game;
        }

        public void Enter()
        {
        }

        public void Tick(float dt)
        {
        }

        public void Exit()
        {
        }

        public void Play()
        {
            game.StartNewCampaign();
        }
    }
}
