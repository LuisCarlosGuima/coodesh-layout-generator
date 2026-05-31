using Domain.Entities;
using GeradorTxt.Service.Base;

namespace Service.Layout01
{
    public class GeradorLayout01 : GeradorArquivoBase
    {
        protected override bool UsaTipo03 => false;

        protected override string FormatarTipo02(ItemDocumento item)
            => $"02|{item.Descricao}|{ToMoney(item.Valor)}";
    }
}