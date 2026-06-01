namespace HomeWork_N6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //N1
            Console.Write("Enter array size: ");
            int n1 = int.Parse(Console.ReadLine());
            int[] arr1 = new int[n1];
            for (int i = 0; i < n1; i++)
            {
                Console.Write($"Enter element {i + 1}: ");
                arr1[i] = int.Parse(Console.ReadLine());
            }
            int[] evens = arr1.Where(x => x % 2 == 0).ToArray();
            int[] odds = arr1.Where(x => x % 2 != 0).ToArray();
            Console.WriteLine("Array1 : " + string.Join(" ", evens));
            Console.WriteLine("Array2 : " + string.Join(" ", odds));

            //N2
            var contacts = new Dictionary<string, string>();
            contacts["Gio"] = "555-100-123";
            contacts["Nino"] = "555-200-456";
            contacts["Mari"] = "555-300-789";
            Console.WriteLine("\n-- Contact List --");
            foreach (var c in contacts.OrderBy(c => c.Key))
                Console.WriteLine($"  {c.Key}: {c.Value}");
            contacts["Nino"] = "555-999-456";
            contacts.Remove("Mari");
            Console.WriteLine("\n-- Updated List --");
            foreach (var c in contacts.OrderBy(c => c.Key))
                Console.WriteLine($"  {c.Key}: {c.Value}");

            //N3
            Console.Write("\nEnter element count: ");
            int n3 = int.Parse(Console.ReadLine());
            int[] arr3 = new int[n3];
            for (int i = 0; i < n3; i++)
            {
                Console.Write($"Enter element {i + 1}: ");
                arr3[i] = int.Parse(Console.ReadLine());
            }
            var grouped = arr3
                .GroupBy(x => x)
                .OrderBy(g => g.Key)
                .Select(g => new { Value = g.Key, Count = g.Count(), Sum = g.Sum() });
            foreach (var r in grouped)
                Console.WriteLine($"{r.Value} appears {r.Count} times sum {r.Sum}");

            //N4
            int[] scores = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            Console.Write("\nEnter N: ");
            int n4 = int.Parse(Console.ReadLine());
            int[] top = scores.OrderByDescending(x => x).Take(n4).OrderBy(x => x).ToArray();
            Console.WriteLine("Top " + n4 + ": " + string.Join(" ", top));
        }
    }
}
