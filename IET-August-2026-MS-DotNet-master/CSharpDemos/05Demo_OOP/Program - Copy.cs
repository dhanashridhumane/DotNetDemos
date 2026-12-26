namespace _05demo_oop
{
    internal class program
    {
        // ui : srp 
        // dry - do not repeat yourself
        static void main(string[] args)
        {
            #region old approach 
            //insertintomysql();
            //updateintomysql();
            //deleteintomysql();
            //console.writeline("hi");
            #endregion

            while (true)
            {

                Console.WriteLine("enter your database choice: 1. mysql, 2. oracle");
                string ip = Console.ReadLine();
                int dbchoice = Convert.ToInt32(ip);

                databasefactory factory = new databasefactory();
               object somedbobject =  factory.getsomedatabase(dbchoice);

                switch (dbchoice)
                {
                    case 1:
                        // mysqlserver mysql = new mysqlserver();
                        mysqlserver mysql = somedbobject as mysqlserver;
                        Console.WriteLine("enter choice of dboperations: 1. insert, 2. update, 3. delete");
                        int opchoice = Convert.ToInt32(Console.ReadLine());
                        switch (opchoice)
                        {
                            case 1:
                                mysql.insert();
                                break;
                            case 2:
                                mysql.update();
                                break;
                            case 3:
                                mysql.delete();
                                break;
                            default:
                                Console.WriteLine("invalid db operation choice");
                                break;
                        }

                        break;
                    case 2:
                        //oracleserver oracle = new oracleserver();
                        oracleserver oracle = somedbobject as oracleserver;

                        Console.WriteLine("enter choice of dboperations: 1. insert, 2. update, 3. delete");
                        int opchoice2 = Convert.ToInt32(Console.ReadLine());
                        switch (opchoice2)
                        {
                            case 1:
                                oracle.insert();
                                break;
                            case 2:
                                oracle.update();
                                break;
                            case 3:
                                oracle.delete();
                                break;
                            default:
                                Console.WriteLine("invalid db operation choice");
                                break;
                        }
                        break;
                    default:
                        Console.WriteLine("invalid database choice!");
                        break;
                }


                Console.WriteLine("do you want to continue? y/n: ");
                string ynchoice = Console.ReadLine().ToLower();// y/n
                if (ynchoice == "n")
                {
                    break;
                }
            }
        }

    }

    public interface idatabase
    {
        void insert();
        void update();
        void delete();
    }

    public class databasefactory
    {
        public object getsomedatabase(int op)
        {
            object obj = null;
            switch (op)
            {
                case 1:
                     obj = new mysqlserver();
                    break;
                case 2:
                     obj = new oracleserver();
                    break;
                default:
                    Console.WriteLine("invalid db choice!");
                    break;
            }
            return obj;
        }
    }

    // single responsibilty principle (srp) : logic
    public class mysqlserver
    {
        public void insert()
        {
            //code here...
            Console.WriteLine("insert done in mysql db.");
        }
        public void update()
        {
            //code here...
            Console.WriteLine("update done in mysql db.");
        }
        public void delete()
        {
            //code here...
            Console.WriteLine("delete done in mysql db.");
        }
    }
    public class oracleserver // logic
    {
        public void insert()
        {
            //code here...
            Console.WriteLine("insert done in oracle db.");
        }
        public void update()
        {
            //code here...
            Console.WriteLine("update done in oracle db.");
        }
        public void delete()
        {
            //code here...
            Console.WriteLine("delete done in oracle db.");
        }
    }

}
