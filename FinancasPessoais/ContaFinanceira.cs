using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancasPessoais
{
    internal class ContaFinanceira
    {
        private decimal saldo;
        private decimal limiteDiario;
        private decimal saqueHoje;
        private DateTime dataUltimoSaque;

        public decimal Saldo
        {
            get => saldo;
            private set
            {
                if (value < 0)
                    throw new InvalidOperationException("O saldo não pode ser negativo.");
                saldo = value;
            }
        }

        public decimal LimiteDiario
        {
            get => limiteDiario;
            private set
            {
                if (value <= 0)
                    throw new ArgumentException("O limite diário deve ser positivo.");
                limiteDiario = value;
            }
        }

        public ContaFinanceira(decimal saldoInicial, decimal limiteDiario)
        {
            if (saldoInicial < 0)
                throw new ArgumentException("Saldo inicial não pode ser negativo.");
            if (limiteDiario <= 0)
                throw new ArgumentException("Limite diário deve ser positivo.");

            Saldo = saldoInicial;
            LimiteDiario = limiteDiario;
            saqueHoje = 0;
            dataUltimoSaque = DateTime.Today;
        }

        public ContaFinanceira(decimal limiteDiario) : this(0, limiteDiario) { }
        public ContaFinanceira() : this(100, 500) { }

        public void Depositar(decimal valor)
        {
            if (valor <= 0)
                throw new ArgumentException("Depósito deve ser positivo.");

            Saldo += valor;
        }

        public void Sacar(decimal valor)
        {
            if (valor <= 0)
                throw new ArgumentException("Saque deve ser positivo.");

            if (DateTime.Today > dataUltimoSaque)
            {
                saqueHoje = 0;
                dataUltimoSaque = DateTime.Today;
            }

            if (valor > LimiteDiario - saqueHoje)
                throw new InvalidOperationException("Limite diário de saques excedido.");

            if (valor > Saldo)
                throw new InvalidOperationException("Saldo insuficiente.");

            Saldo -= valor;
            saqueHoje += valor;
        }
    }
}