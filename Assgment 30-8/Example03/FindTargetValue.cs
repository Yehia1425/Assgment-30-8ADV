using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Assgment_30_8.Example03
{
    internal class FindTargetValue
    {

        public void Findkeys(Hashtable hashtable , string Target)
        {

            bool find = false;

            foreach (DictionaryEntry item in hashtable)
            {
                if (item.Value==Target)
                {
                    Console.WriteLine(item.Key);
                    find = true;
                }

                if (!find )
                {
                    Console.WriteLine("Key not found");
                }

            }

        }
    }
}
