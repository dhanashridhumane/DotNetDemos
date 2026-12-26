using System.ComponentModel;

namespace _14Demo_Implicit_Interface_Num
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cmath math = new Cmath();
            Console.WriteLine(math.Add(32,23));
            Console.WriteLine(math.sub(65,34));
            Console.WriteLine(math.mul(4,5));

           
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
        

        public class Cmath : IX , IY 
        {
            public int  Add(int x, int y)
            {
                return x + y; 
            }

           /* public int Add(int x, int y)
            {
                return x + y + 100;
            }*/

            public int sub(int x,int y)
            {
                return x - y;
            }

            public int mul(int x, int y)
            {
                return  x * y;
            }

            
        }
    }
}
