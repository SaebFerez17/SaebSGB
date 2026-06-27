using SaebSMG.View;
using System.Configuration;
using System.Data;
using System.Windows;
using System.Windows.Input;

namespace SaebSMG
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected void ApplicationStart(object sender, StartupEventArgs e)
        {
            // Cerrar con Esc cualquier ventana flotante (diálogos modales), excepto las
            // ventanas principales. Se escucha KeyDown con burbujeo (no Preview) para que los
            // controles internos (ComboBox/DatePicker abiertos) puedan consumir Esc primero.
            EventManager.RegisterClassHandler(typeof(Window), Window.KeyDownEvent,
                new KeyEventHandler(OnWindowKeyDown));

            ShowLogin();
        }

        // Esc cierra el diálogo activo si ningún control interno consumió la tecla.
        private static void OnWindowKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Handled || e.Key != Key.Escape) return;
            if (sender is Window window && window is not MainView && window is not LoginView)
                window.Close();
        }

        /// <summary>
        /// Muestra la ventana de login y, tras autenticarse, abre MainView.
        /// Reutilizable para el inicio de la app y para "Cerrar sesión".
        /// </summary>
        internal void ShowLogin()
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