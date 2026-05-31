using Domain.Entities;
using System.Collections.Generic;

namespace GeradorTxt.Service.Interfaces
{
    public interface IGeradorArquivo
    {
        void Gerar(List<Empresa> empresas, string outputPath);
    }
}