using System;

namespace CostOfStaying.Domain
{
    /// <summary>
    /// A negative effect with a value, a remaining duration and a transferability
    /// flag (GLOSSARY: Debuff). Transfer moves the whole debuff including its
    /// remaining duration and decay contribution (RULE-02: Move, not Copy).
    /// Remaining duration is advanced only by the Domain aggregate (Match.Tick).
    /// </summary>
    public sealed class Debuff
    {
        public string Id { get; }

        /// <summary>Extra vitality decay per second while this debuff is active.</summary>
        public double DecayBonusPerSecond { get; }

        /// <summary>
        /// Seconds remaining. Advanced only through <see cref="ApplyElapsed"/> by Match.Tick.
        /// </summary>
        public double RemainingSeconds { get; private set; }

        /// <summary>Whether this debuff can be moved by Suffering Transfer.</summary>
        public bool Transferable { get; }

        public Debuff(string id, double decayBonusPerSecond, double durationSeconds, bool transferable)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Debuff id must not be null, empty, or whitespace.", nameof(id));
            if (!IsFinite(decayBonusPerSecond) || decayBonusPerSecond < 0)
                throw new ArgumentOutOfRangeException(nameof(decayBonusPerSecond), decayBonusPerSecond, "Must be finite and non-negative.");
            if (!IsFinite(durationSeconds) || durationSeconds <= 0)
                throw new ArgumentOutOfRangeException(nameof(durationSeconds), durationSeconds, "Must be finite and positive.");

            Id = id;
            DecayBonusPerSecond = decayBonusPerSecond;
            RemainingSeconds = durationSeconds;
            Transferable = transferable;
        }

        private static bool IsFinite(double value)
        {
            return !double.IsNaN(value) && !double.IsInfinity(value);
        }

        /// <summary>
        /// Decrements remaining duration by a positive finite elapsed segment.
        /// Called only from Match tick processing inside the Domain assembly.
        /// </summary>
        internal void ApplyElapsed(double elapsedSeconds)
        {
            if (!IsFinite(elapsedSeconds) || elapsedSeconds <= 0)
                return;
            RemainingSeconds = Math.Max(0.0, RemainingSeconds - elapsedSeconds);
        }

        /// <summary>
        /// Test-seam only: sets remaining duration when the value is finite and non-negative.
        /// Visible to Domain.Tests via InternalsVisibleTo; not part of the public API.
        /// </summary>
        internal void SetRemainingSecondsForTests(double remainingSeconds)
        {
            if (!IsFinite(remainingSeconds) || remainingSeconds < 0)
                throw new ArgumentOutOfRangeException(nameof(remainingSeconds), remainingSeconds, "Must be finite and non-negative.");
            RemainingSeconds = remainingSeconds;
        }

        internal Debuff Clone()
        {
            return new Debuff(Id, DecayBonusPerSecond, RemainingSeconds, Transferable);
        }
    }
}
