using System.Numerics;

namespace leetCode_twoSum
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> nums = new List<int> { 3,3 };
            int target = 6;
            int answer = 0;
            int index1 = -1;
            int index2 = -1;
            bool found = false;
            Console.WriteLine("hello");
                for (int i = 0; i < nums.Count; i++)
                {
                    for (int j = i + 1; j < nums.Count; j++)
                    {
                        answer = nums[i] + nums[j];
                        if (answer == target)
                        {
                        index1 = i;
                        index2 = j;
                        found = true;
                        }
                        break;
                    }
                        if (found) { break; }
                    
                }

            Console.WriteLine("["+index1+","+index2+"]");
            Console.WriteLine("Goodbye>");
        }
    }
}
