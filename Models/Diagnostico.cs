using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace avaliação_290526.Models
{
    public class Diagnostico : RotinaBase
    {
        public Diagnostico() : base("Diagnóstico do Sistema") { }

        public override void Executar() {
            ExibirCabecalho();
            Console.WriteLine($"Máquina: {Environment.MachineName}");
            Console.WriteLine($"Sistema: {Environment.OSVersion}");
        }

        public override string ObterDescricao() => "Mostra informações do computador.";
    }
}