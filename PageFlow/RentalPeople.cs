using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.VisualStyles;

namespace PageFlow
{
    internal class RentalPeople //I dont know why this is here, but im scared of deleting it 
    {
        private int id;
        private string name;
        private string lastname;
        private string gender;
        private int amountOfBooks;
        private int age;
        private int classId;

        public RentalPeople(int id, string name, string lastname, string gender, int age, int classId)
        {
            this.id = id;
            this.name = name;
            this.lastname = lastname;
            this.gender = gender;
            this.age = age;
            this.classId = classId;
            this.amountOfBooks = 0;
        }
    }
}
