using System.Windows.Input;
using Microsoft.Maui;

namespace BluOsNadRemote.App.Controls;

public interface IContentButton : IButton, IContentView
{
    new IView? Content { get; }
    ICommand? Command { get; }
    object? CommandParameter { get; }
    bool IsPressed { get; }
    bool IsCommandEnabled { get; }
    bool IsEffectivelyEnabled { get; }
    void SetPressed(bool pressed);
    void Activate();
}