using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HashTable_SAOD
{
    public static class PrimeGenerator
    {
        public static IEnumerable<int> GeneratePrimes(int minLimit = 0, int maxLimit = int.MaxValue)
        {
            if (minLimit <= 3)
            {
                yield return 2;
                yield return 3;
            }

            for (int n = 5; n <= maxLimit; n += 2)
            {
                if (IsPrime(n) && n >= minLimit)
                    yield return n;
            }
        }

        public static bool IsPrime(int n)
        {
            if (n <= 1) return false;
            if (n <= 3) return true;
            if (n % 2 == 0 || n % 3 == 0) return false;

            for (int i = 5; i * i <= n; i += 6)
            {
                if (n % i == 0 || n % (i + 2) == 0)
                    return false;
            }
            return true;
        }
    }
}
