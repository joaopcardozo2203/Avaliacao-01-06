using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace avaliação_290526.Models
{
    public class Memoria : RotinaBase
    {
        private double usoRam = 0;

        public Memoria() : base("Monitor de Memória") { }

        public override void Executar()
        {
            ExibirCabecalho();
            Console.WriteLine($"Uso atual da RAM: {usoRam}%");
        }

        public override string ObterDescricao() => "Verifica consumo de memória.";
    }
}
