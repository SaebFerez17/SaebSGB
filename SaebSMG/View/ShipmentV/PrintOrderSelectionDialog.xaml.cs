using SaebSMG.ViewModel.Shipment;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace SaebSMG.View.Shipment
{
    /// <summary>
    /// Selector para imprimir la orden de entrega cuando un envío tiene varias facturas.
    /// El usuario elige imprimir todas o solo una factura.
    /// </summary>
    public partial class PrintOrderSelectionDialog : Window
    {
        public IList<ShipmentBillGroup> Groups { get; }

        /// <summary>Factura elegida (null si se eligió imprimir todas).</summary>
        public ShipmentBillGroup? SelectedGroup { get; private set; }

        /// <summary>True si el usuario eligió imprimir todas las facturas.</summary>
        public bool PrintAll { get; private set; }

        public PrintOrderSelectionDialog(IList<ShipmentBillGroup> groups)
        {
            InitializeComponent();
            Groups = groups;
            DataContext = this;
        }

        private void Factura_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button b && b.DataContext is ShipmentBillGroup group)
            {
                SelectedGroup = group;
                PrintAll = false;
                DialogResult = true;
            }
        }

        private void Todas_Click(object sender, RoutedEventArgs e)
        {
            PrintAll = true;
            DialogResult = true;
        }

        private void Cancelar_Click(object sender, RoutedEventArgs e) => DialogResult = false;
    }
}
