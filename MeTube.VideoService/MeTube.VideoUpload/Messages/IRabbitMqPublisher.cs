public interface IRabbitMqPublisher
{
    Task PublishVideoDeletion(string videoPath, string imagePath);
}