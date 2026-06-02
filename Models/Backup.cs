using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace avaliação_290526.Models
{
    public class Backup : RotinaBase
    {
        public Backup() : base("Backup Automático") { }

        public override void Executar() {
            ExibirCabecalho();
            Console.WriteLine("[PROCESSANDO] Copiando arquivos para pasta de destino...");
            Console.WriteLine("[SUCESSO] Backup finalizado.");
        }

        public override string ObterDescricao() => "Copia arquivos de segurança.";
    }
}