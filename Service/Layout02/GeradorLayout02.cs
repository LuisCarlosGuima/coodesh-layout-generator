using Domain.Entities;
using GeradorTxt;
using GeradorTxt.Service.Base;
using System.Collections.Generic;

namespace Service.Layout02
{
    public class GeradorLayout02 : GeradorArquivoBase
    {
        protected override bool UsaTipo03 => true;

        protected override string FormatarTipo02(ItemDocumento item)
            => $"02|{item.Numero}|{item.Descricao}|{ToMoney(item.Valor)}";
      

        protected override string FormatarTipo03(CategoriaItem categoria)
            => $"03|{categoria.Numero}|{categoria.Descricao}";

        protected override void ValidarAntesDeGerar(List<Empresa> empresas)
        {
            base.ValidarAntesDeGerar(empresas);
            DocumentoValidator.ValidarEstruturaLayout2(empresas);
        }
    }
}