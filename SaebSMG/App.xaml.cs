using SaebSMG.View;
using System.Configuration;
using System.Data;
using System.Windows;

namespace SaebSMG
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected void ApplicationStart(object sender, StartupEventArgs e)
        {
            LoginView loginView = new LoginView();
            loginView.Show();
            loginView.IsVisibleChanged += (s, ev) =>
            {
                if (loginView.IsVisible == false && loginView.IsLoaded)
                {
                    if (Thread.CurrentPrincipal != null &&
                        Thread.CurrentPrincipal.Identity.IsAuthenticated)
                    {
                        MainView mainView = new MainView();
                        mainView.Show();
                    }

                    loginView.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        loginView.Close();
                    }));
                }
            };
        }
    }
}