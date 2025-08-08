using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Quartz;
using ConsoleAppQuartz.JobsCore;
using Infrastructure.Models;

namespace ConsoleAppQuartz
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var builder = Host.CreateApplicationBuilder(args);

            Console.WriteLine("Corriendo:" + string.Join(",", args));


            builder.Services.AddQuartz(q =>
            {
                q.UseDefaultThreadPool(thr =>
                {
                    thr.MaxConcurrency = 1;
                });
                // Usa nombre del job como identificador
                var jobKey = new JobKey("MiJob");

                q.AddJob<MyJob>(opts => opts.WithIdentity(jobKey));

                // Programa el job para que corra cada minuto
                q.AddTrigger(opts => opts
                    .ForJob(jobKey)
                    .WithIdentity("MiJob-trigger")
                    .WithCronSchedule("0,30 * * ? * * *") // cada 30 segundos
                );

                //var jobKey2 = new JobKey("MiJob2");
                //q.AddJob<MyJob2>(opts => opts.WithIdentity(jobKey2));

                //// Programa el job para que corra cada minuto
                //q.AddTrigger(opts => opts
                //    .ForJob(jobKey2)
                //    .WithIdentity("MiJob-trigger2")
                //    .WithCronSchedule("* * * ? * * *") // cada segundo
                //);

            });

            builder.Services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);
            builder.Services.AddDbContextFactory<BatchContext>();

            var app = builder.Build();

            AppDomain.CurrentDomain.ProcessExit += (s,e) =>{
                //File.WriteAllText("C:\\log.txt", "Exit:" + DateTime.Now.ToString());
            } ;

            app.Run();
        }
    }
}
