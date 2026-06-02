using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace avaliação_290526.Models
{
    public class Limpeza : RotinaBase 
    {
        private int arquivos = 150; 

        public Limpeza() : base("Limpeza de Disco") { }

        public override void Executar() {
            ExibirCabecalho();
            Console.WriteLine($"[OK] {arquivos} arquivos temporários apagados.");
        }

        public override string ObterDescricao() => "Limpa o cache do sistema.";
    }
}
