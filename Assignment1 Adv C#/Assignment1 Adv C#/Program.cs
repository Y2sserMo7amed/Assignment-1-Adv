namespace Assignment1_Adv_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Container<int> c = new Container<int>();
            c.Add(10);
            Console.WriteLine(c.Get());

            Pair<int, string> p = new Pair<int, string>(1, "Ali");
            Console.WriteLine(p.Value);

            int a = 5, b = 10;
            GenericMethods.Swap(ref a, ref b);
            Console.WriteLine(a);

            SafeList<int> list = new SafeList<int>();
            list.Add(7);
            Console.WriteLine(list.Get(0));

            Cache<int, string> cache = new Cache<int, string>();
            cache.Add(1, "Hello", 60);
            Console.WriteLine(cache.Get(1));
        }
    }
}
