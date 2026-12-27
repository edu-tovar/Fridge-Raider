namespace FridgeRaider.Shared
{
    /// <summary>The raccoon's stats for the current night, with upgrades and penalties applied.</summary>
    public interface IStatProvider
    {
        float Speed { get; }

        /// <summary>Pieces of food the raccoon can carry, whatever their points.</summary>
        int Capacity { get; }

        /// <summary>Multiplies the radius of the noise the raccoon makes.</summary>
        float NoiseFactor { get; }

        /// <summary>Seconds between two sniffs.</summary>
        float SniffCooldown { get; }

        float SniffRadius { get; }

        /// <summary>Whether the colour of a scent trail tells the category of the food.</summary>
        bool SniffShowsCategory { get; }
    }
}
