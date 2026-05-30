var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithDataVolume();

var outboxDb = postgres.AddDatabase("outboxdb");

builder.AddProject<Projects.OutboxPattern_Api>("api")
    .WithReference(outboxDb)
    .WaitFor(outboxDb);

builder.AddProject<Projects.OutboxPattern_Worker>("worker")
    .WithReference(outboxDb)
    .WaitFor(outboxDb);

builder.Build().Run();
