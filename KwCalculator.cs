using System;
using System.Collections.Generic;
using System.Linq;

public static class KwCalculator
{
    private static readonly Dictionary<char, int> CharToValue = new()
    {
        {'0',0}, {'1',1}, {'2',2}, {'3',3}, {'4',4}, {'5',5}, {'6',6}, {'7',7}, {'8',8}, {'9',9},
        {'X',10}, {'A',11}, {'B',12}, {'C',13}, {'D',14}, {'E',15}, {'F',16}, {'G',17}, {'H',18},
        {'I',19}, {'J',20}, {'K',21}, {'L',22}, {'M',23}, {'N',24}, {'O',25}, {'P',26},
        {'R',27}, {'S',28}, {'T',29}, {'U',30}, {'W',31}, {'Y',32}, {'Z',33}
    };

    private static readonly int[] Weights = { 1, 3, 7, 1, 3, 7, 1, 3, 7, 1, 3, 7 };

    public static int CalculateCheckDigit(string courtCode, string propertyId)
    {
        string fullPrefix = courtCode + propertyId; // 12 znaków
        int sum = 0;

        for (int i = 0; i < fullPrefix.Length; i++)
        {
            char c = char.ToUpperInvariant(fullPrefix[i]);
            if (!CharToValue.ContainsKey(c))
                throw new ArgumentException($"Nieobsługiwany znak: {c}");

            sum += CharToValue[c] * Weights[i];
        }

        return sum % 10;
    }
}