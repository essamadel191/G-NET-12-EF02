using G_NET_12_EF02.Data;


Console.WriteLine("EventHub database is creating !....");
using var context = new EventHubDbContext();
context.Database.EnsureCreated();
Console.WriteLine("EventHub database is created");

