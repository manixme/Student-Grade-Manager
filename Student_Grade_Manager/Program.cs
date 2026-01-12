namespace Student_Grade_Manager
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student_Manager Manager = new Student_Manager();
            while (true)
            {
                Console.WriteLine("Welcome To Student Manager");
                Console.WriteLine("1. Add Student Record");
                Console.WriteLine("2. List all Records");
                Console.WriteLine("3. Filter by Subject");
                Console.WriteLine("4. Average Marks");
                Console.WriteLine("5. Top Scorer");
                Console.WriteLine("6. Delete Record");
                Console.WriteLine("7. Exit");

                string j = Console.ReadLine();
                int Choice;
                bool S = int.TryParse(j, out Choice);
                if(S == false)
                {
                    Console.WriteLine("Please Type Number Choice");
                    continue;
                }

                switch (Choice)
                {
                    case 1:
                        Console.WriteLine("Enter Student Name");
                        string name = Console.ReadLine();
                        Console.WriteLine("Enter Subject");
                        string subject = Console.ReadLine();
                        Console.WriteLine("Enter Marks");
                        string inputmarks = Console.ReadLine();
                        decimal marks;
                        bool ss = decimal.TryParse(inputmarks, out marks);
                        if (ss == false)
                        {
                            Console.WriteLine("Wrong Input Please Type Number");
                            break;
                        }
                        DateTime date = DateTime.Now;
                        Manager.AddStudent(name,subject,marks,date);
                        break;

                    case 2:
                        List<Data> list = Manager.ListAll();
                        foreach (Data o in list)
                        {
                            Console.WriteLine($"Student's Name       ===  {o.Name}");
                            Console.WriteLine($"Subject Name         ===  {o.Subject}");
                            Console.WriteLine($"Marks Obtained       ===  {o.Marks}");
                            Console.WriteLine($"Time of Registration ===  {o.DateAdded}");


                        }
                        break;

                    case 3:
                        Console.WriteLine("Enter The Subject To search");
                        string sub = Console.ReadLine();
                        List<Data> search = Manager.FilterBySubject(sub);
                        foreach(Data p in search)
                        {
                            Console.WriteLine($"Student's Name       ===  {p.Name}");
                            Console.WriteLine($"Subject Name         ===  {p.Subject}");
                            Console.WriteLine($"Marks Obtained       ===  {p.Marks}");
                            Console.WriteLine($"Time of Registration ===  {p.DateAdded}");
                        }


                        break;

                    case 4:
                        decimal sum = Manager.AverageMarks();
                        Console.WriteLine($"The Average of all marks = {sum}");

                        

                        break;

                    case 5:
                        Data m = Manager.Topscorer();
                        
                        
                            Console.WriteLine($"Student's Name       ===  {m.Name}");
                            Console.WriteLine($"Subject Name         ===  {m.Subject}");
                            Console.WriteLine($"Marks Obtained       ===  {m.Marks}");
                            Console.WriteLine($"Time of Registration ===  {m.DateAdded}");

                        

                        break;


                    case 6:
                        List<Data> Listed = Manager.ListAll();
                        int oop = 1;
                        foreach (Data k in Listed)
                        {
                            Console.WriteLine($"{oop}.  {k.Name}   ");
                            oop = oop + 1;
                        }
                        string inDelete = Console.ReadLine();
                        int inputDelete;
                        bool er = int.TryParse(inDelete, out inputDelete);
                        if (er == false)
                        {
                            Console.WriteLine("Error Enter a number");
                            break;
                        }
                        bool deleted = Manager.Delete(inputDelete - 1);

                        if (deleted)
                        {
                            Console.WriteLine("Delete Successfully");
                        }
                        else
                            Console.WriteLine("Invalid index");

                            break;

                    case 7:
                        Manager.save();
                        Console.WriteLine("Data saved bye bye bye ");
                        break;
                    default:
                        Console.WriteLine("Wrong Input");
                        break;
                }













            }



        }
    }
}
