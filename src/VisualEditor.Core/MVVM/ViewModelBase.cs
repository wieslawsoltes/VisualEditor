using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace VisualEditor.Core.MVVM;

/// <summary>
/// Base class for MVVM view models with property change notification and disposal semantics.
/// </summary>
public abstract class ViewModelBase : INotifyPropertyChanged, IDisposable
{
    private bool _isDisposed;

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        if (_isDisposed)
        {
            return;
        }

        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected void ThrowIfDisposed()
    {
        if (_isDisposed)
        {
            throw new ObjectDisposedException(GetType().FullName);
        }
    }

    public void Dispose()
    {
        if (_isDisposed)
        {
            return;
        }

        Dispose(true);
        GC.SuppressFinalize(this);
        _isDisposed = true;
    }

    protected virtual void Dispose(bool disposing)
    {
    }
}
