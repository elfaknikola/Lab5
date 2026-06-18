using System.Linq;
using Lab5Api.Data;
using Lab5Api.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;

namespace Lab5Api
{
    public class Startup
    {
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddDbContext<StudentDbContext>(options =>
                options.UseInMemoryDatabase("StudentDatabase"));

            services.AddControllers()
                .AddNewtonsoftJson(options =>
                    options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore);
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            SeedData(app);

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseRouting();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }

        private void SeedData(IApplicationBuilder app)
        {
            using (var scope = app.ApplicationServices.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<StudentDbContext>();

                if (context.Students.Any() || context.Exams.Any())
                {
                    return;
                }

                var math = new Exam { Name = "Matematika" };
                var programming = new Exam { Name = "Programiranje" };
                var databases = new Exam { Name = "Baze podataka" };

                context.Exams.AddRange(math, programming, databases);

                var marko = new Student
                {
                    StudentNumber = "2023001",
                    FirstName = "Marko",
                    LastName = "Markovic",
                    YearOfAdmission = 2023
                };

                var ana = new Student
                {
                    StudentNumber = "2023002",
                    FirstName = "Ana",
                    LastName = "Jovanovic",
                    YearOfAdmission = 2023
                };

                context.Students.AddRange(marko, ana);
                context.SaveChanges();

                context.PassedExams.AddRange(
                    new PassedExam
                    {
                        StudentId = marko.Id,
                        ExamId = math.Id,
                        Grade = 9
                    },
                    new PassedExam
                    {
                        StudentId = marko.Id,
                        ExamId = programming.Id,
                        Grade = 10
                    }
                );

                context.SaveChanges();
            }
        }
    }
}
