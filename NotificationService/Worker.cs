using FirebaseAdmin;
using FirebaseAdmin.Messaging;

public class NotificationWorker : BackgroundService
{
    private readonly FirebaseApp _firebase;

    public NotificationWorker(FirebaseApp firebase)
    {
        _firebase = firebase;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            // Call your notification method here
            await SendNotificationAsync(
                deviceId: "dqqvAsLHR56IC6vgC-ilIE:APA91bEnl7ZqX0BSjg4hvu2Rq5eXKS_xLYekudV1uDYrivBrrrY49JjZRjYw3QRRKykkH3wPDToA6Hu0u60YhzhsQSPiumAkxTCWzRB6V7F-b7HpOQEDj80",
                message1: "Hello from Windows Service!",
                subject: "FCM Test",
                identifier: 1
            );

            // Wait for 1 minute before sending the next notification
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }

    private async Task SendNotificationAsync(string deviceId, string message1, string subject, int identifier)
    {
        var message = new Message
        {
            Token = deviceId,
            Notification = new Notification
            {
                Title = subject,
                Body = message1
            },
            Data = new Dictionary<string, string>
            {
                { "identifier", identifier.ToString() }
            }
        };

        var response = await FirebaseMessaging.DefaultInstance.SendAsync(message);

        Console.WriteLine($"Notification sent. Message ID: {response}");
    }
}
