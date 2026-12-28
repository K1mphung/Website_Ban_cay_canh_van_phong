using System.Windows;
namespace GreenOffice;
public partial class App : Application
{
 protected override void OnStartup(StartupEventArgs e)
 {
  base.OnStartup(e);
  ShutdownMode = ShutdownMode.OnExplicitShutdown;
  _ = Botanical.WarmupAsync();
  var login = new LoginWindow();
  if (login.ShowDialog() != true) { Shutdown(); return; }
  var main = new MainWindow();
  MainWindow = main;
  ShutdownMode = ShutdownMode.OnMainWindowClose;
  main.Show();
 }
}
