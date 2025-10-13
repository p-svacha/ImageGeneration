using FlagGeneration;
using System;

/// <summary>
/// Provides convenience extension methods for System.Random to simplify common operations.
/// </summary>
public static class RandomExtensions
{
    /// <summary>
    /// Returns true with the given probability (0–1).
    /// </summary>
    public static bool Check(this Random random, float chance)
    {
        if (random == null) throw new ArgumentNullException(nameof(random));
        return random.NextDouble() <= chance;
    }

    /// <summary>
    /// Returns a random integer in the inclusive range [min, max].
    /// </summary>
    public static int Range(this Random random, int min, int max)
    {
        if (random == null) throw new ArgumentNullException(nameof(random));
        if (max < min)
        {
            FlagGenerator.DebugMessage("max should be >= min in R.Range(). max was " + max + ", min was " + min + ". Returning max now.");
            return max;
        }

        // Random.Next upper bound is exclusive, so +1 to make it inclusive
        return random.Next(min, max + 1);
    }

    /// <summary>
    /// Returns a random float in the inclusive range [min, max).
    /// </summary>
    public static float Range(this Random random, float min, float max)
    {
        if (random == null) throw new ArgumentNullException(nameof(random));
        if (max < min)
        {
            FlagGenerator.DebugMessage("max should be >= min in R.Range(). max was " + max + ", min was " + min + ". Returning max now.");
            return max;
        }

        return (float)(random.NextDouble() * (max - min) + min);
    }

    /// <summary>
    /// Returns a random boolean value (true or false).
    /// </summary>
    public static bool Bool(this Random random)
    {
        return random.NextDouble() < 0.5f;
    }
}