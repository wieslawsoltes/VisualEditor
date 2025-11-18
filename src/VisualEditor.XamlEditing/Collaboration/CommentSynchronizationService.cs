using VisualEditor.Collaboration.Comments;

namespace VisualEditor.XamlEditing.Collaboration;

public sealed class CommentSynchronizationService
{
    private readonly CommentService _commentService;

    public CommentSynchronizationService(CommentService commentService)
    {
        _commentService = commentService;
    }

    public CommentThread CreateThread(string nodeId, string author, string text)
        => _commentService.CreateThread(nodeId, author, text);

    public void AddMessage(string threadId, string author, string text)
        => _commentService.AddMessage(threadId, author, text);

    public IReadOnlyCollection<CommentThread> Threads => _commentService.Threads;
}
