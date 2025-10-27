using OOPMakeenPart2.Models.LibrarySystem;
using OOPMakeenPart2.Models.OnlineCourseSystem;
using OOPMakeenPart2.Models.SmartHome;
using OOPMakeenPart2.Models.TaskTrackerApplication;
using OOPMakeenPart2.Models.TicketSystem;
using Task = OOPMakeenPart2.Models.TaskTrackerApplication.Task;

namespace OOPMakeenPart2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //TicketSystem ticketSystem = new TicketSystem();
            // ticketSystem.AddTicket(new Ticket("Concert A", "A1", TicketType.VIP));
            // ticketSystem.AddTicket(new Ticket("Concert A", "A2", TicketType.Regular));
            // ticketSystem.AddTicket(new Ticket("Concert B", "B1", TicketType.Backstage));
            // ticketSystem.AddTicket(new Ticket("Concert B", "B2", TicketType.VIP));
            // Ticket ticket = ticketSystem["A1"];
            // if (ticket != null)
            // {
            //     Console.WriteLine("Retrieved Ticket: " + ticket);
            // }
            // else
            // {
            //     Console.WriteLine("Ticket not found.");
            // }
            // ticketSystem.CountTicketsByType();


            //CoursCatalog courseCatalog = new CoursCatalog();
            //courseCatalog.AddCourse(new LiveSession("C# Basics","A", Level.Beginner,DateTime.Now));
            //courseCatalog.AddCourse(new LiveSession("C# Intermediate","B", Level.Intermediate,DateTime.Now.AddDays(1)));


            //Course course = courseCatalog[Level.Intermediate];
            //if (course != null)
            //{
            //    Console.WriteLine("Retrieved Course: " + course);
            //}
            //else
            //{
            //    Console.WriteLine("Course not found.");




            //}


            //Library library = new Library();
            //  library.AddBook(new Book("1984", "George Orwell", Status.Available));
            //  library.AddBook(new Book("To Kill a Mockingbird", "Harper Lee", Status.CheckedOut));
            //  library.AddBook(new Book("The Great Gatsby", "F. Scott Fitzgerald", Status.Reserved));
            //  library.AddBook(new  Book("OOP Concepts", "Sara White", Status.Available));
            //  library.AddBook(new Book("Database Systems", "James Green", Status.CheckedOut));

            //  Console.WriteLine("Accessing book by title:");
            //  var book = library["To Kill a Mockingbird"];
            //  Console.WriteLine(book != null ? book.ToString() : "Book not found");


            //  library.ChangeStatus("OOP Concepts", Status.Reserved);

            //  library.ShowBooksByStatus(Status.Available);
            //  library.ShowBooksByStatus(Status.CheckedOut);
            //  library.ShowBooksByStatus(Status.Reserved);




            TaskList myTasks = new TaskList();

        
            myTasks.AddTask(new Task("Study C#", "Complete the C# course", TaskPriority.High));
            myTasks.AddTask(new Task("Buy groceries", "Milk, eggs, bread", TaskPriority.Medium));
            myTasks.AddTask(new Task("Workout", "Go for a 30-min run", TaskPriority.Low));
            myTasks.AddTask(new Task("Finish project", "Submit by next week", TaskPriority.High));
            myTasks.AddTask(new Task("Call mom", "Check on her", TaskPriority.Medium));

         
            myTasks.ShowAll();

     
            Console.WriteLine("High Priority Tasks:");
            foreach (var task in myTasks[TaskPriority.High])
            {
                Console.WriteLine(task);
            }

           
            myTasks.MarkComplete("Study C#");

            myTasks.ShowAll();
        



        }
    }
}