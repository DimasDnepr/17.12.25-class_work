using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _17._12._25_class_work
{
    internal class Student
    {
        public string Name { set; get; } 
        public string Group {  set; get; }
        private int[] grades = new int[5];

        public int this[int index]
        {
            get
            {
                if (index >= 0 && index < grades.Length)
                    return grades[index];
                else
                    throw new Exception("Incorrect index! " + index);
            }
            set
            {
                if (index >= 0 && index < grades.Length)
                    grades[index] = value;
                else
                    throw new Exception("Incorrect index! " + index);
            }
        }
    }
}
