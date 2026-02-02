using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using LR4_AvaloniaProject.ViewModels;
using LR4_AvaloniaProject.Views;

namespace LR4_AvaloniaProject;

public partial class App : Application
{
  public override void Initialize() => AvaloniaXamlLoader.Load(this);

  public override void OnFrameworkInitializationCompleted()
  {
    if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
    {
      desktop.MainWindow = new MainWindow
      {
        DataContext = new MainViewModel()
      };
    }
    base.OnFrameworkInitializationCompleted();
  }
}