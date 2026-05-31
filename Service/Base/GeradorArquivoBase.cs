using Domain.Entities;
using GeradorTxt.Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace GeradorTxt.Service.Base
{
    public abstract class GeradorArquivoBase : IGeradorArquivo
    {
        public void Gerar(List<Empresa> empresas, string outputPath)
        {
            if (empresas == null || empresas.Count == 0)
                throw new InvalidOperationException("Nenhuma empresa encontrada para geração.");

            if (string.IsNullOrWhiteSpace(outputPath))
                throw new ArgumentException("Caminho de saída inválido.");

            ValidarAntesDeGerar(empresas);

            var linhas = new List<string>();
            var contagem = new Dictionary<string, int> { { "00", 0 }, { "01", 0 }, { "02", 0 }, { "03", 0 } };

            foreach (var empresa in empresas)
            {
                linhas.Add(FormatarTipo00(empresa));
                contagem["00"]++;

                if (empresa.Documentos == null)
                    continue;

                foreach (var documento in empresa.Documentos)
                {
                    linhas.Add(FormatarTipo01(documento));
                    contagem["01"]++;

                    if (documento.Itens == null)
                        continue;

                    foreach (var item in documento.Itens)
                    {
                        linhas.Add(FormatarTipo02(item));
                        contagem["02"]++;

                        if (UsaTipo03 && item.Categorias != null)
                        {
                            foreach (var categoria in item.Categorias)
                            {
                                linhas.Add(FormatarTipo03(categoria));
                                contagem["03"]++;
                            }
                        }
                    }
                }
            }

            linhas.Add($"09|00|{contagem["00"]}");
            linhas.Add($"09|01|{contagem["01"]}");
            linhas.Add($"09|02|{contagem["02"]}");
            linhas.Add($"09|03|{contagem["03"]}");

            linhas.Add($"99|{linhas.Count + 1}");

            var pasta = Path.GetDirectoryName(outputPath);

            if (!string.IsNullOrWhiteSpace(pasta))
                Directory.CreateDirectory(pasta);

            File.WriteAllText(outputPath, string.Join(Environment.NewLine, linhas));
        }

        protected abstract bool UsaTipo03 { get; }

        protected abstract string FormatarTipo02(ItemDocumento item);

        protected virtual string FormatarTipo03(CategoriaItem categoria)
            => throw new NotSupportedException("Linha 03 não suportada neste leiaute.");

        protected virtual void ValidarAntesDeGerar(List<Empresa> empresas)
            => DocumentoValidator.ValidarSomaItens(empresas);

        protected string FormatarTipo00(Empresa empresa)
            => $"00|{empresa.CNPJ}|{empresa.Nome}|{empresa.Telefone}";

        protected string FormatarTipo01(Documento documento)
            => $"01|{documento.Modelo}|{documento.Numero}|{ToMoney(documento.Valor)}";

        protected string ToMoney(decimal valor)
            => valor.ToString("0.00", CultureInfo.InvariantCulture);
    }
}