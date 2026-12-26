namespace _14Demo_Interface
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("1. Cold Drink, 2. Hot Drink ");
            int ch = Convert.ToInt32(Console.ReadLine());
            IDrink obj = null;
            if(ch == 1)
            {
                obj = new ColdDrink();
                obj.GetDrink();
            }
            else
            {
                obj = new HotDrink();
                obj.GetDrink();
            }

            
            
        }

        public interface IDrink
        {
            void GetDrink();
        }

        public class ColdDrink: IDrink
        {
            public void GetDrink()
            {
                Console.WriteLine("Enjoy r cold Drink");
            }
        }

        public class HotDrink :IDrink
        {
            public void GetDrink()
            {
                Console.WriteLine("Enjoy Ur  Hot drink");
            }
        }
    }
}
