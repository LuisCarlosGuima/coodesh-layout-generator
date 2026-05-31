using Newtonsoft.Json;
using System.Collections.Generic;

namespace Domain.Entities
{

    public class ItemDocumento
    {
        [JsonProperty("numeroItem")]
        public int Numero { get; set; }

        [JsonProperty("descricao")]
        public string Descricao { get; set; }

        [JsonProperty("valor")]
        public decimal Valor { get; set; }

        [JsonProperty("categorias")]
        public List<CategoriaItem> Categorias { get; set; } = new List<CategoriaItem>();
    }
}