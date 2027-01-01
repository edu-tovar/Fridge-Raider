using FridgeRaider.Campaign;

namespace FridgeRaider.Core
{
    /// <summary>The choice of tonight's house.</summary>
    public sealed class HouseSelectState : IGameState
    {
        private readonly GameManager game;

        public HouseSelectState(GameManager game)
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

        /// <summary>Opens the map of the house. Houses that are closed or have no entries left are ignored.</summary>
        public void Select(HouseRecord house)
        {
            if (!house.CanEnter())
            {
                return;
            }

            game.ChangeState(new EntrySelectState(game, house));
        }

        /// <summary>Returns to the den.</summary>
        public void Back()
        {
            game.ChangeState(new HubState(game));
        }
    }
}
