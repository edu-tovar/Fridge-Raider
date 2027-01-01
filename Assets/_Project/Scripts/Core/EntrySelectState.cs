using FridgeRaider.Campaign;

namespace FridgeRaider.Core
{
    /// <summary>The map of a house, where the raccoon chooses its entry.</summary>
    public sealed class EntrySelectState : IGameState
    {
        private readonly GameManager game;

        public EntrySelectState(GameManager game, HouseRecord house)
        {
            this.game = game;
            House = house;
        }

        public HouseRecord House { get; }

        public void Enter()
        {
        }

        public void Tick(float dt)
        {
        }

        public void Exit()
        {
        }

        /// <summary>Returns to the choice of house, to compare it with the others.</summary>
        public void Back()
        {
            game.ChangeState(new HouseSelectState(game));
        }
    }
}
