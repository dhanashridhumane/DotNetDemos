namespace _14Demo_Explicit_Interface
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ILogger ilog = new Cmath();
            ilog.log("Dhanu");

            IX xobj = new Cmath();
            Console.WriteLine(xobj.Add(5, 98));

            //  xobj.Add(5, 98);
                        Console.WriteLine(xobj.sub(67, 98)); 
            IY yobj = new Cmath();
            Console.WriteLine(yobj.Add(75,47));
            Console.WriteLine(yobj.mul(6, 7)); 
            

        }

        public interface IX
        {
            int Add(int x, int y);
            int sub(int x, int y);

        }

        public interface IY
        {
            int Add(int x, int y);
            int mul(int x, int y);

        }

        public interface ILogger
        {
            void log(String msg);
        }


        public class Cmath : IX, IY , ILogger
        {
             int IX.Add(int x, int y)
            {
                return x + y;
            }

             int IY.Add(int x, int y)
            {
                return x + y + 100;
            }

             int IX.sub(int x, int y)
            {
                return x - y;
            }

            int IY.mul(int x, int y)
            {
                return x * y;
            }


            void ILogger.log(string msg)
            {
                Console.WriteLine($"Hello From LOgger Cldsdd,{msg}");
            }

        }
    }
}

