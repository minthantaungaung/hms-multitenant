var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.Bim_Synapta_Ehr_Api>("bim-synapta-ehr-api");

builder.Build().Run();
