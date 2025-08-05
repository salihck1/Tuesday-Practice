using System;

public delegate void MessageHandler(string message);

public class Messenger
{
    public event MessageHandler OnMessageSent;

    public void SendMessage(string msg)
    {
        Console.WriteLine($"[Messenger] Sending message: {msg}");

        if (OnMessageSent != null)
        {
            OnMessageSent(msg);
        }
    }
}

class Program
{
    public static void ShowMessage(string message)
    {
        Console.WriteLine($"[Subscriber] Received message: {message}");
    }

    static void Main(string[] args)
    {
        Messenger messenger = new Messenger();

        // Subscribe to the event
        messenger.OnMessageSent += ShowMessage;

        // Send a message
        messenger.SendMessage("Hello, World!");

        // Unsubscribe from the event
        messenger.OnMessageSent -= ShowMessage;

        // Send another message (no subscribers)
        messenger.SendMessage("This will not be received.");
    }
}