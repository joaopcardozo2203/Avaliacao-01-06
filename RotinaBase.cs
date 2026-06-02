using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using avaliação_290526.SistemaRotina.Interfaces;

namespace avaliação_290526
{
  public abstract class RotinaBase : IRotina {
        public string Nome { get; set; }
        public DateTime DataCriacao { get; private set; }

        public RotinaBase(string nome) {
            Nome = nome;
            DataCriacao = DateTime.Now;
        }

        public virtual void ExibirCabecalho() {
            Console.WriteLine($"\n>>> {Nome.ToUpper()} (Iniciado em: {DataCriacao})");
        }

        public abstract void Executar();
        public abstract string ObterDescricao();
    }
}
