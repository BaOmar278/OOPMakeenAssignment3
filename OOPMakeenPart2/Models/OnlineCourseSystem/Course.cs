using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPMakeenPart2.Models.OnlineCourseSystem
{
    public abstract class Course
    {
        public string name { get; set; }
        public string Instructor { get; set; }
        public Level level { get; set; }

        public Course(string name, string instructor, Level level)
        {
            this.name = name;
            Instructor = instructor;
            this.level = level;
        }

        override public string ToString()
        {
            return $"Course Name: {name}, Instructor: {Instructor}, Level: {level}";
        }
    }
}
