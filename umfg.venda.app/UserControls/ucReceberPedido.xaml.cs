using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives; 
using umfg.venda.app.Interfaces;
using umfg.venda.app.Models;
using umfg.venda.app.ViewModels;

namespace umfg.venda.app.UserControls
{
    public partial class ucReceberPedido : UserControl
    {
        // O ponto de interrogação avisa o C# que esta variável começa nula e está tudo bem.
        private DatePicker? _datePickerAberto;

        // Seu construtor original
        private ucReceberPedido(IObserver observer, PedidoModel pedido)
        {
            InitializeComponent();
            DataContext = new ReceberPedidoViewModel(this, observer, pedido);
        }

        // SEU MÉTODO EXIBIR QUE HAVIA SUMIDO:
        // Ajustado para não dar o erro de "possivelmente nulo"
        internal static void Exibir(IObserver observer, PedidoModel pedido)
        {
            var view = new ucReceberPedido(observer, pedido);
            if (view.DataContext is ReceberPedidoViewModel viewModel)
            {
                viewModel.Notify();
            }
        }

        // =======================================================
        // LÓGICA DO CALENDÁRIO (MÊS/ANO)
        // =======================================================
        private void DatePicker_CalendarOpened(object sender, RoutedEventArgs e)
        {
            _datePickerAberto = sender as DatePicker;
            
            if (_datePickerAberto == null) return;

            var popup = _datePickerAberto.Template.FindName("PART_Popup", _datePickerAberto) as Popup;

            if (popup != null && popup.Child is Calendar calendar)
            {
                calendar.DisplayMode = CalendarMode.Year;
                calendar.DisplayModeChanged -= Calendar_DisplayModeChanged;
                calendar.DisplayModeChanged += Calendar_DisplayModeChanged;
            }
        }

        private void Calendar_DisplayModeChanged(object? sender, CalendarModeChangedEventArgs e)
        {
            var calendar = sender as Calendar;
            
            if (calendar == null) return;

            if (calendar.DisplayMode == CalendarMode.Month)
            {
                calendar.SelectedDate = calendar.DisplayDate;

                if (_datePickerAberto != null)
                {
                    _datePickerAberto.IsDropDownOpen = false; 
                }
            }
        }

        private void TextBox_SomenteNumeros_PreviewTextInput(object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            System.Text.RegularExpressions.Regex regex = new System.Text.RegularExpressions.Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }
    }
}