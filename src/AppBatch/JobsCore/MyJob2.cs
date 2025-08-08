using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppQuartz.JobsCore
{
    public class MyJob2 : IJob
    {
        public Task Execute(IJobExecutionContext context)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[{DateTime.Now}] Ejecutando tarea batch {context.JobDetail.Key.Name}-{Thread.CurrentThread.ManagedThreadId}...");
            // Aquí va tu lógica de negocio
            return Task.CompletedTask;
        }
    }
}
