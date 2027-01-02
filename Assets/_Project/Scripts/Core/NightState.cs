using FridgeRaider.Campaign;

namespace FridgeRaider.Core
{
    /// <summary>The night in the house, until NightEnded arrives.</summary>
    public sealed class NightState : IGameState
    {
        private readonly GameManager game;
        private readonly HouseRecord house;
        private readonly int entry;

        public NightState(GameManager game, HouseRecord house, int entry)
        {
            this.game = game;
            this.house = house;
            this.entry = entry;
        }

        public void Enter()
        {
            game.Events.Subscribe<NightEnded>(OnNightEnded);
        }

        public void Tick(float dt)
        {
        }

        public void Exit()
        {
            game.Events.Unsubscribe<NightEnded>(OnNightEnded);
        }

        public void OnNightEnded(NightEnded ended)
        {
            game.ChangeState(new NightResultState(game, ended.Result));
        }

        /// <summary>
        /// Temporary: ends the night as NightController will, until NightBuilder sets up the real one. As
        /// there, the points are lost if the raccoon does not escape.
        /// </summary>
        public void SimulateEnd(int points, bool escaped)
        {
            var result = new NightResult(house, entry, escaped ? points : 0, escaped);
            game.Events.Publish(new NightEnded(result));
        }
    }
}
