using System.Collections.Concurrent;

namespace VisualEditor.Core.Messaging;

public sealed class EventBus : IEventBus
{
    private readonly ConcurrentDictionary<Type, List<Delegate>> _handlers = new();

    public IDisposable Subscribe<TEvent>(Action<TEvent> handler)
    {
        if (handler is null)
        {
            throw new ArgumentNullException(nameof(handler));
        }

        var list = _handlers.GetOrAdd(typeof(TEvent), _ => new List<Delegate>());
        lock (list)
        {
            list.Add(handler);
        }

        return new Subscription(() => Unsubscribe(handler));
    }

    public void Publish<TEvent>(TEvent @event)
    {
        if (_handlers.TryGetValue(typeof(TEvent), out var list))
        {
            Delegate[] snapshot;
            lock (list)
            {
                snapshot = list.ToArray();
            }

            foreach (var handler in snapshot)
            {
                handler.DynamicInvoke(@event);
            }
        }
    }

    private void Unsubscribe<TEvent>(Action<TEvent> handler)
    {
        if (_handlers.TryGetValue(typeof(TEvent), out var list))
        {
            lock (list)
            {
                list.Remove(handler);
            }
        }
    }

    private sealed class Subscription : IDisposable
    {
        private readonly Action _dispose;
        private bool _isDisposed;

        public Subscription(Action dispose)
        {
            _dispose = dispose;
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _dispose();
            _isDisposed = true;
        }
    }
}
