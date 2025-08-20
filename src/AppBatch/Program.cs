using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Quartz;
using ConsoleAppQuartz.JobsCore;
using Infrastructure.Models;
using Microsoft.EntityFrameworkCore;
using System.Configuration;

namespace ConsoleAppQuartz
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var builder = Host.CreateApplicationBuilder(args);

            builder.Services.AddQuartz(q =>
            {
                q.UseDefaultThreadPool(thr =>
                {
                    thr.MaxConcurrency = 3;
                });

                // Usa nombre del job como identificador
                var jobKey = new JobKey("job");

                q.AddJob<MyJob>(opts => opts.WithIdentity(jobKey));

                // Programa el job para que corra cada 30 segundos
                q.AddTrigger(opts => opts
                    .ForJob(jobKey)
                    .WithIdentity("Job-trigger")
                    .WithCronSchedule(ConfigurationManager.AppSettings.Get("cronJob") ?? string.Empty)
                );

            });

            builder.Services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);
            builder.Services.AddDbContextFactory<BatchContext>(options =>
            {
                options.UseSqlServer(ConfigurationManager.ConnectionStrings["defaultConnection"].ConnectionString);
            });

            var app = builder.Build();
            app.Run();
        }
    }
}
