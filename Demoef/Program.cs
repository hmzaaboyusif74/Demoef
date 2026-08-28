using Demoef.Models;
using Microsoft.EntityFrameworkCore;

namespace Demoef
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var option = new DbContextOptionsBuilder<TEST11Context>()
              .UseSqlServer(@"Server=.\HMZA74;Database=TEST.1.1;Trusted_Connection=True;TrustServerCertificate=True;")
              .Options;

            TEST11Context context = new TEST11Context(option);

            foreach(var item in context.Courses)
            {
                Console.WriteLine(item.CrsName);
            }

            var idata = context.Departments.Where(x=>x.DeptId>25).ToList();
            foreach(var item in idata)
                Console.WriteLine(item.DeptId);
        }
    }
}
