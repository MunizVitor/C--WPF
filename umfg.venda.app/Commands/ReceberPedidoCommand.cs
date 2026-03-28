using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Serialization;
using umfg.venda.app.Abstracts;
using umfg.venda.app.UserControls;
using umfg.venda.app.ViewModels;

namespace umfg.venda.app.Commands
{
    internal sealed class ReceberPedidoCommand : AbstractCommand
    {
        public override bool CanExecute(object? parameter)
        {
            var vm = parameter as ListarProdutosViewModel;

            if (vm != null && vm.Pedido != null && vm.Pedido.Total > 0)
            {
                return true;
            }

            return false;
        }

        public override void Execute(object? parameter)
        {
            var vm = parameter as ListarProdutosViewModel;
            //para o usuário final em teoria não importa esse teste
            //mas é fundamental para garantir a qualidade de código a longo prazo
            if (vm is null)
            {
                MessageBox.Show("Parâmetro obrigatório não informado! Verifique.");
                return;
            }

            ucReceberPedido.Exibir(vm.MainWindow, vm.Pedido);
        }
    }
}
