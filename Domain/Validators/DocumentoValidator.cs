using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GeradorTxt
{
    public static class DocumentoValidator
    {
        public static void ValidarSomaItens(List<Empresa> empresas)
        {
            if (empresas is null) 
                throw new ArgumentNullException(nameof(empresas));

            foreach (var empresa in empresas)
            {
                if (empresa?.Documentos is null)
                    continue;

                foreach (var documento in empresa.Documentos)
                {
                    var somaItens = documento.Itens?.Sum(x => x.Valor) ?? 0m;

                    if (Math.Round(somaItens, 2) != Math.Round(documento.Valor, 2))
                        throw new InvalidOperationException($"Documento {documento.Numero} da empresa {empresa.CNPJ} inválido. Soma dos itens ({somaItens:0.00}) diferente do valor do documento ({documento.Valor:0.00}).");
                }
            }
        }

        public static void ValidarEstruturaLayout2(List<Empresa> empresas)
        {
            if (empresas == null || empresas.Count == 0)
                throw new InvalidOperationException("Nenhuma empresa informada.");

            foreach (var empresa in empresas)
            {
                if (empresa is null || empresa.Documentos is null)
                    continue;

                foreach (var documento in empresa.Documentos)
                {
                    if (documento.Itens is null)
                        throw new InvalidOperationException($"O documento {documento.Numero} não possui itens suficientes para gerar o leiaute 02.");

                    foreach (var item in documento.Itens)
                    {
                        if (item.Numero <= 0)
                            throw new InvalidOperationException($"O documento {documento.Numero} possui item sem número válido. O leiaute 02 exige numeroItem.");

                        if (item.Categorias is null)
                            throw new InvalidOperationException($@"O item {item.Numero} do documento {documento.Numero} não possui categorias. O leiaute 02 exige categorias.");

                        foreach (var categoria in item.Categorias)
                            if (categoria.Numero <= 0 || string.IsNullOrWhiteSpace(categoria.Descricao))
                                throw new InvalidOperationException($"Categoria inválida no item {item.Numero} do documento {documento.Numero}.");
                    }
                }
            }
        }
    }
}