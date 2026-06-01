using System.Diagnostics;
using Lab2MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab2MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            ViewData["FullName"] = "Brice Djomo";
            ViewData["StudentNumber"] = "041107307";
            ViewData["Email"] = "djom0002@algonquinlive.com";

            ViewData["AboutMe"] = "My name is Brice Djomo. I am a Computer Engineering Technology student interested in software development, web applications, and learning how real applications are built and deployed. As a hobby I love watching football (soccer).";

            ViewData["CourseExpectations"] = "From this course, I expect to learn how to build professional .NET applications, use C# properly, understand MVC, work with web projects, and deploy applications to the cloud.";

            ViewData["Questions"] = new List<(string Question, string Answer)>
    {
        ("1. Is C# a strongly or loosely typed language? Why?",
        "C# is strongly typed because every variable has a specific type, and the compiler checks that types are used correctly."),

        ("2. Is C# declarative or imperative? Why?",
        "C# is mostly imperative because we usually write step-by-step instructions telling the program what to do."),

        ("3. Explain anonymous types in C#, why we use them, and give an example.",
        "Anonymous types let us create objects without defining a class. They are useful for temporary data, especially with LINQ. Example: var student = new { Name = \"Brice\", Grade = 90 };"),

        ("4. What is the difference between a Value Type and a Reference type?",
        "A value type stores the actual value directly. A reference type stores a reference to an object in memory."),

        ("5. What is a ‘Property’ in C# as it relates to classes and objects?",
        "A property is a class member that lets us get or set data safely, usually using get and set."),

        ("6. Describe the MVC design pattern. Explain its components.",
        "MVC stands for Model, View, and Controller. The Model stores data and logic, the View displays the page, and the Controller handles requests and sends data to the View."),

        ("7. Describe the purpose of the Program.cs class in this project.",
        "Program.cs starts the application, configures services, sets up routing, and runs the web app."),

        ("8. MVC Core applications can ‘host’ themselves: true or false.",
        "True. ASP.NET Core applications can host themselves using Kestrel."),

        ("9. Explain what happens in memory when we make a value type nullable.",
        "When a value type is nullable, it can store its normal value plus an extra state showing whether it has a value or is null."),

        ("10. Explain implicit types and why we use them and give an example.",
        "Implicit typing uses var, where C# figures out the type automatically. Example: var name = \"Brice\";"),

        ("11. Explain Git flow and why we use it.",
        "Git flow is a way of organizing work using branches. It helps developers work safely on features without breaking the main code."),

        ("12. Explain dependency injection and why we use it?",
        "Dependency injection provides objects a class needs instead of creating them inside the class. It makes code easier to test, reuse, and maintain.")
    };

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
