using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public static class DictionaryExtensions
{
    public static TKey GetWeightedRandomElement<TKey>(this Dictionary<TKey, int> weightDictionary, Random R)
    {
        int probabilitySum = weightDictionary.Sum(x => x.Value);
        int rng = R.Next(probabilitySum);
        int tmpSum = 0;
        foreach (var kvp in weightDictionary)
        {
            tmpSum += kvp.Value;
            if (rng < tmpSum)
                return kvp.Key;
        }
        throw new System.Exception("No element selected. Check the dictionary for valid weights.");
    }
}