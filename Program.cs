using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_82
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 10, 20, 30, 40, 50 };

            int right = numbers.Count - 1;
            for (int i = 0; i < numbers.Count / 2; ++i)
            {
                numbers[i] = numbers[i] + numbers[right];
                numbers[right] = numbers[i] - numbers[right];
                numbers[i] = numbers[i] - numbers[right];

                right--;
            }

            foreach (int item in numbers)
            {
                Console.WriteLine(item);
            }
        }
    }
}
