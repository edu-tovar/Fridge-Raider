using FridgeRaider.Campaign;

namespace FridgeRaider.Core
{
    /// <summary>The result of the night, already applied to the campaign when it is shown.</summary>
    public sealed class NightResultState : IGameState
    {
        private readonly GameManager game;

        public NightResultState(GameManager game, NightResult result)
        {
            this.game = game;
            Result = result;
        }

        public NightResult Result { get; }

        public void Enter()
        {
            game.Campaign.Apply(Result);
        }

        public void Tick(float dt)
        {
        }

        public void Exit()
        {
        }

        /// <summary>
        /// Moves on to the end of the game or back to the den. Victory goes before defeat: reaching the
        /// quota on the last night is a win.
        /// </summary>
        public void Evaluate()
        {
            if (game.Campaign.IsQuotaMet())
            {
                game.ChangeState(new GameOverState(game, won: true));
            }
            else if (!game.Campaign.HasAnyEntryLeft())
            {
                game.ChangeState(new GameOverState(game, won: false));
            }
            else
            {
                game.ChangeState(new HubState(game));
            }
        }
    }
}
