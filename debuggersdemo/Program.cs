namespace debuggersdemo
{
    internal class Program
    {
        //f10 -  line by line exeution
        //f11 - go details / inside method code need to debug
                //without putting break point
        //f5  - contiune
        static void Main(string[] args)
        {
            Console.WriteLine("In Main");
            Add(10, 20);
            Mul(10, 20);
            Console.WriteLine("Hello, World!");
        }

        static void Add(int a, int b)
        {
            int c=a+b;
            Console.WriteLine("Additioin is : " +c);
        }

        static void Mul(int a, int b)
        {
            int c = a*b;
            Console.WriteLine("Mul is : " + c);
        }
    }
}
