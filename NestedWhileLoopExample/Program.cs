using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NestedWhileLoopExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
             Initialization;
While (condition)
{
Statements;
Increment /decrement;
}
            */

            Console.WriteLine("==================================");
            Console.WriteLine("Nested while loop example started");
            int i = 1;//intial value assign here
            while (i <= 3)//Inner while loop
            {
                int j = 1;//intial value assign here
                while (j <= 3)//outer while loop
                {
                  
                Console.WriteLine(i + " " + j);
                    j++;//increment the value
                }
                i++;//increment the value
            }
            Console.WriteLine("Nested while loop example ended");
            Console.ReadLine();
        }
    }
}

/*output:
 ==================================
Nested while loop example started
1 1
1 2
1 3
2 1
2 2
2 3
3 1
3 2
3 3
Nested while loop example ended

*/