namespace FridgeRaider.Core
{
    /// <summary>The end of the campaign, won or lost.</summary>
    public sealed class GameOverState : IGameState
    {
        private readonly GameManager game;

        public GameOverState(GameManager game, bool won)
        {
            this.game = game;
            Won = won;
        }

        public bool Won { get; }

        public void Enter()
        {
        }

        public void Tick(float dt)
        {
        }

        public void Exit()
        {
        }

        public void PlayAgain()
        {
            game.StartNewCampaign();
        }
    }
}
