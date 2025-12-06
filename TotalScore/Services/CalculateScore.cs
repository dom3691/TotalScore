using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TotalScore.Services
{
    public static class CalculateScore
    {
        public static int ComputeTotalScore(int[] numbers)
        {
            if (numbers == null || numbers.Length == 0)
                return 0;

            int score = 0;

            foreach (var num in numbers)
            {
                score += (num % 2 == 0) ? 1 : 3;

                if (num == 8)
                    score += 5;
            }

            return score;
        }
    }
}
