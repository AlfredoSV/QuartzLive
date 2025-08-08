using Infrastructure.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace MonitorMvc.Hubs
{
    public class DataHub : Hub
    {
        private readonly IDbContextFactory<BatchContext> dbContextFactory;

        public DataHub(IDbContextFactory<BatchContext> dbContextFactory)
        {
            this.dbContextFactory = dbContextFactory;
        }

        public async Task Notification()
        {
            LogEntry data = new LogEntry();

            using (var context = dbContextFactory.CreateDbContext())
            {
                data = context.LogEntries.OrderByDescending(dta => dta.TimeStamp).ToList()[0];
            }
            
            await Clients.All.SendAsync("Notification", data);
        }
    }
}
