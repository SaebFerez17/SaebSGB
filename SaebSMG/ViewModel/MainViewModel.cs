using SaebSMG.Model.Persona;
using SaebSMG.Repository.Person;
using SaebSMG.Tools;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace SaebSMG.ViewModel
{
    public class MainViewModel: ViewModelBase
    {
        //Fields
        private UserAccount _currentUserAccount;
        private IUserReposirty userRepository;

        //Properties
        public UserAccount CurrentUserAccount
        {
            get => _currentUserAccount;
            set
            {
                _currentUserAccount = value;
                OnPropertyChanged(nameof(CurrentUserAccount));
            }
        }

        public MainViewModel()
        {
            userRepository = new UserRepository();
            CurrentUserAccount = new UserAccount();
            // Solo carga datos reales si NO es tiempo de diseño
            if (!System.ComponentModel.DesignerProperties.GetIsInDesignMode(new System.Windows.DependencyObject()))
            {
                LoadCurrentUserData();
            }
            else
            {
                CurrentUserAccount = new UserAccount
                {
                    Username = "",
                    DisplayName = "Sesion no iniciada",
                    Role = "",
                    ProfilePicture = null
                };
            }
        }

        private void LoadCurrentUserData()
        {
            Result result = userRepository.GetByUsername(
                Thread.CurrentPrincipal.Identity.Name, out User user);

            if (result.Success && user != null)
            {

                CurrentUserAccount.Username = user.Username;
                CurrentUserAccount.DisplayName = user.FullName;
                CurrentUserAccount.Role = user.Role;
                CurrentUserAccount.ProfilePicture = null;
            }
            else
            {
                MessageBox.Show(result.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                Application.Current.Shutdown();
            }
        }
    }
}
