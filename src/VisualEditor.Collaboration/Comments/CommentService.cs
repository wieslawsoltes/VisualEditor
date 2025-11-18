using System;
using System.Collections.Generic;

namespace VisualEditor.Collaboration.Comments;

public sealed class CommentService
{
    private readonly Dictionary<string, CommentThread> _threads = new();

    public IReadOnlyCollection<CommentThread> Threads => _threads.Values;

    public CommentThread CreateThread(string targetNodeId, string author, string text)
    {
        var thread = new CommentThread(Guid.NewGuid().ToString(), targetNodeId, new List<CommentMessage>
        {
            new CommentMessage(Guid.NewGuid().ToString(), author, text, DateTimeOffset.UtcNow)
        });
        _threads[thread.ThreadId] = thread;
        return thread;
    }

    public void AddMessage(string threadId, string author, string text)
    {
        if (!_threads.TryGetValue(threadId, out var thread))
        {
            return;
        }

        thread.Messages.Add(new CommentMessage(Guid.NewGuid().ToString(), author, text, DateTimeOffset.UtcNow));
    }
}
