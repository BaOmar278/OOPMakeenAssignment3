using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPMakeenPart2.Models.OnlineCourseSystem
{
    public class CoursCatalog
    {
        private List<Course> courses= new List<Course>();
        public void AddCourse(Course course)
        {
            courses.Add(course);
        }



        public Course this[Level level]
        {
            get
            {
                foreach (var course in courses)
                {
                    if (course.level == level)
                    {
                        return course;
                    }
                }
                return null;
            }




        }

       


    }
}
