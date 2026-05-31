using Newtonsoft.Json;
using System.Collections.Generic;

namespace Domain.Entities
{

    public class Documento
    {
        [JsonProperty("modelo")]
        public string Modelo { get; set; }

        [JsonProperty("numero")]
        public string Numero { get; set; }

        [JsonProperty("valor")]
        public decimal Valor { get; set; }

        [JsonProperty("itens")]
        public List<ItemDocumento> Itens { get; set; } = new List<ItemDocumento>();
    }
}