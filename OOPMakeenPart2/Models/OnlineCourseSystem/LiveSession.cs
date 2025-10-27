using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPMakeenPart2.Models.OnlineCourseSystem
{
    public class LiveSession: Course
    {
        public DateTime Schedule { get; set; }

        public LiveSession(string name, string instructor, Level level, DateTime schedule)
            : base(name, instructor, level)
        {
            Schedule = schedule;
        }

    }
}
