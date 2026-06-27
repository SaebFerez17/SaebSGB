using SaebSMG.ViewModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace SaebSMG.View.Dialogs
{
    public class AddFreighterDialog : AddPersonDialog
    {
        public AddFreighterDialog(AddFreighterViewModel viewModel) : base(viewModel)
        {
            Height = 480;

            var fieldPanel = new StackPanel { Margin = new Thickness(0, 0, 0, 12) };

            var labelRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 4) };
            labelRow.Children.Add(new TextBlock
            {
                Text = "Fecha de ingreso",
                FontSize = 11,
                Foreground = System.Windows.Media.Brushes.LightGray,
                FontFamily = (System.Windows.Media.FontFamily)FindResource("Montserrat")
            });
            labelRow.Children.Add(new TextBlock
            {
                Text = " *",
                FontSize = 11,
                Foreground = System.Windows.Media.Brushes.OrangeRed
            });

            var datePicker = new DatePicker();
            datePicker.SetBinding(DatePicker.SelectedDateProperty, new Binding("EntryDate")
            {
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
            });
            datePicker.Foreground = System.Windows.Media.Brushes.White;

            fieldPanel.Children.Add(labelRow);
            fieldPanel.Children.Add(datePicker);

            var wrapper = new Grid();
            wrapper.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            wrapper.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            fieldPanel.SetValue(Grid.ColumnProperty, 0);
            wrapper.Children.Add(fieldPanel);

            var extraFields = (ContentPresenter)FindName("ExtraFields");
            extraFields.Content = wrapper;
        }
    }
}
