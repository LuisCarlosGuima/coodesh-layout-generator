using GeradorTxt.Service.Interfaces;
using Service.Layout01;
using Service.Layout02;
using System;
namespace GeradorTxt.Service.Factory
{
    public static class GeradorFactory
    {
        public static IGeradorArquivo Criar(int versao)
        {
            if (versao == 1)
                return new GeradorLayout01();

            if (versao == 2)
                return new GeradorLayout02();

            throw new NotSupportedException("Versão de leiaute não suportada.");
        }
    }
}