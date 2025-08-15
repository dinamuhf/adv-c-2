using System;
using System.Collections.Generic;
using System.Xml;

namespace adv_c_2
{
    internal class Program
    {
        public static void Main()
        {

            #region q1

            Console.Write("Enter size of array: ");
            int n = int.Parse(Console.ReadLine());

            Console.Write("Enter number of queries: ");
            int q = int.Parse(Console.ReadLine());


            int[] arr = new int[n];
            Console.WriteLine("Enter array elements:");
            for (int i = 0; i < n; i++)
                arr[i] = int.Parse(Console.ReadLine());


            for (int i = 0; i < q; i++)
            {
                Console.Write($"Enter query {i + 1}: ");
                int x = int.Parse(Console.ReadLine());

                int count1 = 0;
                foreach (int num in arr)
                {
                    if (num > x)
                        count1++;
                }
                Console.WriteLine(count1);


            }
            #endregion

            #region q2
            Console.Write("Enter size of array: ");
            int m = int.Parse(Console.ReadLine());
            int[] arr2 = new int[m];
            Console.WriteLine("Enter array elements:");
            for (int i1 = 0; i1 < m; i1++)
                arr2[i1] = int.Parse(Console.ReadLine());

            bool isPalindrome = true;
            for (int i1 = 0; i1 < m / 2; i1++)
            {
                if (arr2[i1] != arr2[m - 1 - i1])
                {
                    isPalindrome = false;
                    break;
                }
            }

            Console.WriteLine(isPalindrome ? "YES" : "NO");

            #endregion

            #region q3

            Queue<int> queue = new Queue<int>();
            queue.Enqueue(1);
            queue.Enqueue(2);
            queue.Enqueue(3);
            queue.Enqueue(4);

            Console.WriteLine("Original Queue: " + string.Join(", ", queue));

            ReverseQueue(queue);

            Console.WriteLine("Reversed Queue: " + string.Join(", ", queue));


            static void ReverseQueue(Queue<int> q1)
            {
                Stack<int> stack = new Stack<int>();


                while (q1.Count > 0)
                    stack.Push(q1.Dequeue());

                while (stack.Count > 0)
                    q1.Enqueue(stack.Pop());
            }

            #endregion

            #region q4

            Console.WriteLine("Enter string: ");
            string input = Console.ReadLine();

            Console.WriteLine(IsBalanced(input) ? "Balanced" : "Not Balanced");


            static bool IsBalanced(string str)
            {
                Stack<char> stack = new Stack<char>();

                foreach (char c in str)
                {
                    if (c == '(' || c == '[' || c == '{')
                        stack.Push(c);
                    else if (c == ')' || c == ']' || c == '}')
                    {
                        if (stack.Count == 0) return false;

                        char open = stack.Pop();
                        if ((c == ')' && open != '(') ||
                            (c == ']' && open != '[') ||
                            (c == '}' && open != '{'))
                            return false;
                    }
                }
                return stack.Count == 0;
            }
           
        
            #endregion

            #region   q5

            int[] arr3 = { 1, 2, 2, 3, 4, 4, 5 };
        int[] unique = arr3.Distinct().ToArray();
        Console.WriteLine("Without duplicates: " + string.Join(", ", unique));

            #endregion

            #region q6
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7 };
            numbers.RemoveAll(n => n % 2 != 0);
            Console.WriteLine("Even numbers: " + string.Join(", ", numbers));
            #endregion

            
            #region 7
            Queue<object> queue2 = new Queue<object>();
            queue2.Enqueue(1);
            queue2.Enqueue("Apple");
            queue2.Enqueue(5.28);
            Console.WriteLine("Queue: " + string.Join(", ", queue2));
            #endregion

            #region q8
            Stack<int> stack = new Stack<int>();
            for (int i2 = 1; i2 <= 10; i2 ++) stack.Push(i2);
            Console.Write("Enter target number: ");
            int target = int.Parse(Console.ReadLine());
            int count = 0;
            foreach (var item in stack)
            {
                count++;
                if (item == target)
                {
                    Console.WriteLine($"Target was found successfully and the count = {count}");
                    return;
                }
            }
            Console.WriteLine("Target was not found");
            #endregion

            #region q9
            int[] arr4 = { 1, 2, 3, 4, 4 };
            int[] arr5 = { 10, 4, 4 };
            var result = arr4.Intersect(arr2).SelectMany(x => Enumerable.Repeat(x, Math.Min(arr4.Count(a => a == x), arr2.Count(b => b == x)))).ToArray();
            Console.WriteLine("Intersection: " + string.Join(", ", result));
            #endregion

            #region q10
            List<int> list = new List<int> { 1, 2, 3, 7, 5 };
            Console.Write("Enter target sum: ");
            int target1 = int.Parse(Console.ReadLine());
            for (int start = 0; start < list.Count; start++)
            {
                int sum = 0;
                for (int end = start; end < list.Count; end++)
                {
                    sum += list[end];
                    if (sum == target1)
                    {
                        Console.WriteLine("Sublist: " + string.Join(", ", list.Skip(start).Take(end - start + 1)));
                        return;
                    }
                }
            }
            Console.WriteLine("No sublist found");
            #endregion

            #region q11
            Queue<int> queue5 = new Queue<int>(new[] { 1, 2, 3, 4, 5 });
            Console.Write("Enter K: ");
            int k = int.Parse(Console.ReadLine());
            Stack<int> stack1 = new Stack<int>();
            for (int i = 0; i < k; i++) stack.Push(queue.Dequeue());
            while (stack.Count > 0) queue.Enqueue(stack.Pop());
            int size = queue.Count;
            for (int i = 0; i < size - k; i++) queue.Enqueue(queue.Dequeue());
            Console.WriteLine("Modified Queue: " + string.Join(", ", queue));
            #endregion
        }
    } 
    }


