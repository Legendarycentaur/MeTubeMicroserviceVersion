using System;
using System.Net;
using RabbitMQ.Stream.Client;
using RabbitMQ.Stream.Client.Reliable;

namespace AzureService.Messages;

public class RabbitReciever
{
    StreamSystemConfig _factory;
    public RabbitReciever()
    {
        _factory = new StreamSystemConfig
        {
            UserName = "guest",
            Password = "guest",
            Endpoints = { new IPEndPoint(IPAddress.Loopback, 4999) }
        };


    }
    async void Test()
    {
        var streamSystem = await StreamSystem.Create(_factory);
        int MessageCount = 1;
        string streamName = "video-stream";
        string path = "Videos/";
        var consumer = Consumer.Create(
            new ConsumerConfig(streamSystem, streamName)
            {
                OffsetSpec = new OffsetTypeFirst(),
                MessageHandler = async (sourceStream, consumer, messageContext, message) =>
                {
                    System.Console.WriteLine("Message Recieved");
                    await Task.CompletedTask.ConfigureAwait(false);
                }
            }
        );
     
    }
}
