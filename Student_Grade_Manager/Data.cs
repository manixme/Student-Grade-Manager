using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_Grade_Manager
{
    internal class Data
    {

        public string Name { get; set; }
        public string Subject { get; set; }

        public decimal Marks { get; set; }

        public DateTime DateAdded { get; set; }

        public Data(string Name,string Subject,decimal Marks,DateTime DateAdded)
        {
            this.Name = Name;
            this.Subject = Subject;
            this.Marks = Marks;
            this.DateAdded = DateAdded;
        }

        public Data()
        {

        }




    }
}
