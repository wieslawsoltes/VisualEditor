using System;
using System.Collections.Generic;

namespace VisualEditor.Collaboration.Comments;

public sealed record CommentThread(string ThreadId, string TargetNodeId, IList<CommentMessage> Messages);

public sealed record CommentMessage(string MessageId, string Author, string Text, DateTimeOffset CreatedAt);
