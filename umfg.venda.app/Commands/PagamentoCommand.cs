using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using umfg.venda.app.Abstracts;
using umfg.venda.app.UserControls;
using umfg.venda.app.ViewModels;

namespace umfg.venda.app.Commands
{
    internal class PagamentoCommand : AbstractCommand
    {

        public override bool CanExecute(object? parameter)
        {
            var rc = parameter as ReceberPedidoViewModel;

            if (rc != null && rc.Pedido != null && rc.Pedido.Total > 0)
            {
                return true;
            }

            return false;
        }

        public override void Execute(object? parameter)
        {
            if (parameter is ReceberPedidoViewModel rc)
            {
                if (!rc.VerificarNome()) return;
                if (!rc.VerificarDataValidade()) return;
                if (!rc.VerificarCartao())  return;
                if (!rc.VerificarCVV()) return;

                MessageBox.Show("Pagamento concluído!");
                ucListarProdutos.Show(rc.MainWindow);
            }
        }
    }
}
