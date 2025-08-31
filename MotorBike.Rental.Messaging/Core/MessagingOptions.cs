namespace MotorBike.Rental.Messaging.Core;

public class MessagingOptions
{
    public required string HostName { get; set; }
    public required string UserName { get; set; }
    public required string Password { get; set; }
    public required string Exchange { get; set; }
}