using EF_Migration.Data;
using Microsoft.EntityFrameworkCore;

namespace EF_Migration
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (var context = new AppDbContext())
            {
               
                foreach (var item in context.Sections.Include(x => x.Course)
                    .Include(x=>x.Instructor).Include(x=>x.Schedules))
                {
                    Console.WriteLine($"{item.Id} | {item.Course.CourseName} |" +
                        $" {item.SectionName} |" +
                        $" {item.Instructor?.FName} {item.Instructor?.LName} | " +
                        $"{item.Schedules.Select(x=>x.ToString())}");
                     
                }
            }
            Console.ReadKey();
        }
    }
}
