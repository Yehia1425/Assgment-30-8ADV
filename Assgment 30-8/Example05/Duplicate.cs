using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assgment_30_8.Example05
{
    internal class Duplicate
    {
        public static bool CheckDuplicate(int[] ints)
        {
            HashSet<int> set = new HashSet<int>();
            foreach (int item in ints)
            {
                if (set.Contains(item))
                {
                    return true; 
                }
                set.Add(item);
            }
            return false; 
        }
    }
}
