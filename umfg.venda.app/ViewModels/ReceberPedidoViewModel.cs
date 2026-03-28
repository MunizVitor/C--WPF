using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using umfg.venda.app.Abstracts;
using umfg.venda.app.Commands;
using umfg.venda.app.Interfaces;
using umfg.venda.app.Models;

namespace umfg.venda.app.ViewModels
{
    internal sealed class ReceberPedidoViewModel : AbstractViewModel
    {
        private PedidoModel _pedido = new();
        private long _numeroCartao = 0;
        private long _cvv = 0;
        private DateTime _dataValidade = DateTime.Now;
        private string _nomeCartao = string.Empty;

        public long NumeroCartao 
        {
            get => _numeroCartao;
            set => SetField(ref _numeroCartao, value);
        }

        public long CVV
        {
            get => _cvv;
            set => SetField(ref _cvv, value);
        }

        public DateTime DataValidade
        {
            get => _dataValidade;
            set => SetField(ref _dataValidade, value);
        }

        public string NomeCartao
        {
            get => _nomeCartao;
            set => SetField(ref _nomeCartao, value);
        }

        public PedidoModel Pedido
        {
            get => _pedido;
            set => SetField(ref _pedido, value);
        }

        public PagamentoCommand Pagamento { get; private set; } = new();

        public bool VerificarDataValidade()
        {
            // Coloque a impressão aqui dentro!
            Console.WriteLine($"{nameof(DataValidade)}: {DataValidade}");

            if (DataValidade == DateTime.MinValue)
            {
                MessageBox.Show("Por favor, informe a data de validade do cartão.", "Atenção", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            DateTime inicioMesAtual = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

            if (DataValidade < inicioMesAtual)
            {
                MessageBox.Show("O cartão de crédito informado está vencido!", "Operação Negada", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            return true;
        }
        public bool VerificarNome()
        {
            if (string.IsNullOrWhiteSpace(NomeCartao))
            {
                MessageBox.Show("O nome do cartão é obrigatório! Verifique.", "Atenção", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            return true;
        }

        public bool VerificarCartao()
        {
            string strNumero = NumeroCartao.ToString();
            if (strNumero.Length < 13 || strNumero.Length > 19 || NumeroCartao == 0)
            {
                MessageBox.Show("O número do cartão deve ter entre 13 e 16 dígitos!", "Atenção", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            int soma = 0;
            bool alternar = false;
            for (int i = strNumero.Length - 1; i >= 0; i--)
            {
                int digito = int.Parse(strNumero[i].ToString());
                if (alternar)
                {
                    digito *= 2;
                    if (digito > 9) digito -= 9;
                }
                soma += digito;
                alternar = !alternar;
            }
            if (soma % 10 != 0)
            {
                MessageBox.Show("O número do cartão de crédito é inválido matematicamente!", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            return true;
        }

        public bool VerificarCVV()
        {
            string strCvv = CVV.ToString();

            // Verifica se tem exatamente 3 dígitos e se não é zero
            if (strCvv.Length != 3 || CVV <= 0)
            {
                MessageBox.Show("O código CVV deve ter exatamente 3 dígitos e ser válido!", "Atenção", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            return true;
        }

        public CancelarCompraCommand Cancelar { get; private set; } = new();

        public ReceberPedidoViewModel(UserControl userControl, IObserver observer, PedidoModel pedido) 
            : base("Receber Pedido")
        {
            UserControl = userControl ?? throw new ArgumentNullException(nameof(userControl));
            MainWindow = observer ?? throw new ArgumentNullException(nameof(observer));
            Pedido = pedido ?? throw new ArgumentNullException(nameof(pedido));

            Add(observer);
        }
    }
}
