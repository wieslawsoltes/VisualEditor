namespace VisualEditor.Core.UndoRedo;

public sealed class UndoRedoService : IUndoRedoService
{
    private readonly Stack<IUndoableCommand> _undoStack = new();
    private readonly Stack<IUndoableCommand> _redoStack = new();
    private readonly int _capacity;

    public UndoRedoService(int capacity = 100)
    {
        _capacity = Math.Max(1, capacity);
    }

    public bool CanUndo => _undoStack.Count > 0;
    public bool CanRedo => _redoStack.Count > 0;

    public void Execute(IUndoableCommand command)
    {
        if (command is null)
        {
            throw new ArgumentNullException(nameof(command));
        }

        command.Execute();
        _undoStack.Push(command);
        _redoStack.Clear();
        Trim();
    }

    public void Undo()
    {
        if (!CanUndo)
        {
            return;
        }

        var command = _undoStack.Pop();
        command.Undo();
        _redoStack.Push(command);
    }

    public void Redo()
    {
        if (!CanRedo)
        {
            return;
        }

        var command = _redoStack.Pop();
        command.Execute();
        _undoStack.Push(command);
    }

    private void Trim()
    {
        if (_undoStack.Count <= _capacity)
        {
            return;
        }

        var buffer = new Stack<IUndoableCommand>(_capacity);
        while (_undoStack.Count > 0 && buffer.Count < _capacity)
        {
            buffer.Push(_undoStack.Pop());
        }

        _undoStack.Clear();
        while (buffer.Count > 0)
        {
            _undoStack.Push(buffer.Pop());
        }
    }
}
