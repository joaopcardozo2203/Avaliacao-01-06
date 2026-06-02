using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace avaliação_290526.Models
{
    public class Organizador : RotinaBase
    {
        public Organizador() : base("Organizador de Arquivos") { }

        public override void Executar() {
            ExibirCabecalho();
            Console.WriteLine("[INFO] Organizando Imagens, Vídeos e Documentos...");
            Console.WriteLine("[OK] Tudo em seu devido lugar.");
        }

        public override string ObterDescricao() => "Separa arquivos por extensão.";
    }
}