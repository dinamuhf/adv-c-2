namespace adv_c_2
{
    internal class Program
    {
        #region q1
        class Q1
        {
            static void Main()
            {
                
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

                    int count = 0;
                    foreach (int num in arr)
                    {
                        if (num > x)
                            count++;
                    }
                    Console.WriteLine(count);
                }
            }
        }

    }
}
#endregion 

