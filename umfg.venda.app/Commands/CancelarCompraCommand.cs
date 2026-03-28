using System.Windows;
using umfg.venda.app.Abstracts;
using umfg.venda.app.UserControls;
using umfg.venda.app.ViewModels;

namespace umfg.venda.app.Commands
{
    internal class CancelarCompraCommand : AbstractCommand
    {
        public override void Execute(object? parameter)
        {
            var vm = parameter as ReceberPedidoViewModel;

            if (vm != null)
            {
                MessageBox.Show("Cancelamento da compra concluído!", "Cancelamento", MessageBoxButton.OK, MessageBoxImage.Information);
                ucListarProdutos.Show(vm.MainWindow);
            }
        }
    }
}