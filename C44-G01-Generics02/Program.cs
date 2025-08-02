using System.Collections;

namespace C44_G01_Generics02
{
    internal class Program
    {
        public static void SolveProblem1()
        {
            int[] arr = { 11, 5, 3 };
            int[] queries = { 1, 5, 13 };

            foreach (int x in queries)
            {
                int count = 0;
                foreach (int num in arr)
                {
                    if (num > x)
                    {
                        count++;
                    }
                }
                Console.WriteLine(count);
            }
        }

        public static void SolveProblem2()
        {
            int[] arr = { 1, 3, 2, 3, 1 };

            bool isPalindrome = true;
            int left = 0;
            int right = arr.Length - 1;

            while (left < right)
            {
                if (arr[left] != arr[right])
                {
                    isPalindrome = false;
                    break;
                }
                left++;
                right--;
            }

            Console.WriteLine(isPalindrome ? "YES" : "NO");
        }
        public static void SolveProblem3()
        {
            Queue<int> myQueue = new Queue<int>();
            myQueue.Enqueue(1);
            myQueue.Enqueue(2);
            myQueue.Enqueue(3);

            Stack<int> stack = new Stack<int>();
            while (myQueue.Count > 0)
            {
                stack.Push(myQueue.Dequeue());
            }
            while (stack.Count > 0)
            {
                myQueue.Enqueue(stack.Pop());
            }
            Console.WriteLine(string.Join(", ", myQueue));
        }

        public static void SolveProblem5()
        {
            int[] arr = { 1, 2, 2, 3, 4, 4, 4, 5 };
            HashSet<int> uniqueElements = new HashSet<int>(arr);
            int[] result = uniqueElements.ToArray();
            Console.WriteLine(string.Join(", ", result));
        }
        public static void SolveProblem6()
        {
            ArrayList list = new ArrayList { 1, 2, 3, 4, 5, 6, 7 };
            for (int i = list.Count - 1; i >= 0; i--)
            {
                if (list[i] is int num && num % 2 != 0)
                {
                    list.RemoveAt(i);
                }
            }
            Console.WriteLine(string.Join(", ", list.ToArray()));
        }
        public static void SolveProblem7()
        {
            Queue myQueue = new Queue();
            myQueue.Enqueue(1);
            myQueue.Enqueue("Apple");
            myQueue.Enqueue(5.28);

            foreach (var item in myQueue)
            {
                Console.WriteLine(item);
            }
        }
        public static void SolveProblem9()
        {
            int[] arr1 = { 1, 2, 3, 4, 4 };
            int[] arr2 = { 10, 4, 4 };

            Dictionary<int, int> counts = new Dictionary<int, int>();
            List<int> result = new List<int>();

            foreach (int num in arr1)
            {
                if (counts.ContainsKey(num))
                {
                    counts[num]++;
                }
                else
                {
                    counts[num] = 1;
                }
            }

            foreach (int num in arr2)
            {
                if (counts.ContainsKey(num) && counts[num] > 0)
                {
                    result.Add(num);
                    counts[num]--;
                }
            }

            Console.WriteLine($"[{string.Join(", ", result)}]");
        }
        public static void SolveProblem10()
        {
            List<int> list = new List<int> { 1, 2, 3, 7, 5 };
            int targetSum = 12;

            bool found = false;
            for (int i = 0; i < list.Count; i++)
            {
                int currentSum = 0;
                for (int j = i; j < list.Count; j++)
                {
                    currentSum += list[j];
                    if (currentSum == targetSum)
                    {
                        Console.WriteLine($"[{string.Join(", ", list.GetRange(i, j - i + 1))}]");
                        found = true;
                        break;
                    }
                }
                if (found) break;
            }

            if (!found)
            {
                Console.WriteLine("No sublist found with the target sum.");
            }
        }
        static void Main(string[] args)
        {
            #region 1. Given an array consists of N numbers with size N and number of queries, in each query you will be given an integer X, and you should print how many numbers in array that is greater than X.
            //SolveProblem1();

            #endregion

            #region 2. Given a number N and an array of N numbers. Determine if it's palindrome or not.
            // SolveProblem2();
            #endregion

            #region 3. Given a Queue, implement a function to reverse the elements of a queue using a stack.
            //SolveProblem3();
            #endregion

            #region 5. Given an array, implement a function to remove duplicate elements from an array.
            //SolveProblem5();
            #endregion

            #region 6. Given an array list , implement a function to remove all odd numbers from it.
            //SolveProblem6();
            #endregion

            #region 7. Implement a queue that can hold different data types. And insert the following data: queue.Enqueue(1), queue.Enqueue(“Apple”), queue.Enqueue(5.28)
            // SolveProblem7();
            #endregion

            #region 9. Given two arrays, find their intersection. Each element in the result should appear as many times as it shows in both arrays.
            //SolveProblem9();
            #endregion

            #region 10. Given an ArrayList of integers and a target sum, find if there is a contiguous sub list that sums up to the target.
            //SolveProblem10();
            #endregion

    }
}
}
