using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assgment_30_8.Example02
{
    internal class GetMaxValue
    {

        public static Object GetMaxValueMain(Hashtable hashtable)
        {
            object MaxKey = null;
            int MaxValue = int.MinValue;
            
            foreach (DictionaryEntry item in hashtable)
            {
                int value = (int)item.Value;
                if (value > MaxValue)
                {
                    MaxValue = (int)item.Value;
                    MaxKey = item.Key;
                }
            }

            return MaxKey;

        }
    }
}
