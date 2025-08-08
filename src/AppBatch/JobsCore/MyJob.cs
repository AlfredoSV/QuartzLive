using Infrastructure.Models;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppQuartz.JobsCore
{
    public class MyJob : IJob
    {
        private readonly IDbContextFactory<BatchContext> dbContextFactory;

        public MyJob(IDbContextFactory<BatchContext> dbContextFactory)
        {
            this.dbContextFactory = dbContextFactory;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[{DateTime.Now}] Ejecutando tarea batch {context.JobDetail.Key}-{Thread.CurrentThread.ManagedThreadId}...");
            // Aquí va tu lógica de negocio

            BatchContext contextF = dbContextFactory.CreateDbContext();
            contextF.LogEntries.Add(new LogEntry() { Message = "Message", TimeStamp = DateTime.Now });
            contextF.SaveChanges();

            var connection = new HubConnectionBuilder().WithUrl("https://localhost:7134/data")
            .Build();

            await connection.StartAsync();

            await connection.InvokeAsync("Notification");

            await connection.StopAsync();

            await Task.CompletedTask;
        }
    }
}
