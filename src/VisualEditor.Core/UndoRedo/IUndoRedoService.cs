namespace VisualEditor.Core.UndoRedo;

public interface IUndoRedoService
{
    bool CanUndo { get; }
    bool CanRedo { get; }

    void Execute(IUndoableCommand command);
    void Undo();
    void Redo();
}

public interface IUndoableCommand
{
    string Description { get; }
    void Execute();
    void Undo();
}
