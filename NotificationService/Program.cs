using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;


bool isService = !(Environment.UserInteractive || args.Contains("--console"));

HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

if (isService)
{
    // Service mode  
    builder.Services.AddWindowsService(options =>
    {
        options.ServiceName = "NotificationService";
    });
}
else
{
    Console.WriteLine("Running in Console Mode...");
}

// Register Firebase App as singleton
builder.Services.AddSingleton(_ =>
{
    return FirebaseApp.Create(new AppOptions()
    {
        Credential = GoogleCredential.FromFile("key.json")
    });
});

// Register your background worker
builder.Services.AddHostedService<NotificationWorker>();

IHost host = builder.Build();
host.Run();
