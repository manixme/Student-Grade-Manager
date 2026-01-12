using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Student_Grade_Manager
{
    internal class Student_Manager
    {
        List<Data> Students = new List<Data>();

        public Student_Manager()
        {
            Data pre = new Data("John" , "english" , 40 , DateTime.Now);
            Data pre1 = new Data("kane", "english", 40, DateTime.Now);
            Data pre2 = new Data("liam", "Maths", 30, DateTime.Now);
            Data pre3 = new Data("jisen", "Maths", 99, DateTime.Now);
            Students.Add(pre);
            Students.Add(pre1);
            Students.Add(pre2);
            Students.Add(pre3);



        }

        public void AddStudent(string name, string subject, decimal marks, DateTime dateAdded)
        {
            Data s = new Data(name,subject,marks,dateAdded);
            Students.Add(s);


        }

        public List<Data> ListAll()
        {
            return Students;
        }

        public List<Data> FilterBySubject(string subject)
        {
            List<Data> Fliterbysub = Students.Where(m => m.Subject == subject).ToList();
            return Fliterbysub;

        }

        public decimal AverageMarks()
        {
            decimal summ = Students.Sum(m => m.Marks);
            int number = Students.Count;
            decimal sum2 = summ / number;



            return sum2;





        }

        public Data Topscorer()
        {
            return Students.OrderByDescending(m => m.Marks).FirstOrDefault();




        }

        public bool Delete(int index)
        {
            if(index < 0 || index >= Students.Count)
            {
                return false;
            }

            Students.RemoveAt(index);
            return true;


        }

        public void Load()
        {

        }

        public void save()
        {
            List<string> lines = new List<string>();

            foreach (Data o in Students)
            {
                string line = $"{o.Name} | {o.Subject} | {o.Marks}";
                lines.Add(line);

            }

            File.WriteAllLines("students.txt", lines);


        }

    }
}
