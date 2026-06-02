using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace avaliação_290526
{
 namespace SistemaRotina.Interfaces {
    public interface IRotina {
        void Executar();
        string ObterDescricao();
    }
}
}