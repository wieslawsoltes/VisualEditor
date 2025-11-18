namespace VisualEditor.Core.Messaging;

public interface IEventBus
{
    IDisposable Subscribe<TEvent>(Action<TEvent> handler);

    void Publish<TEvent>(TEvent @event);
}
