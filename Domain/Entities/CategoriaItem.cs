using Newtonsoft.Json;

namespace Domain.Entities
{

    public class CategoriaItem
    {
        [JsonProperty("numeroCategoria")]
        public int Numero { get; set; }

        [JsonProperty("descricaoCategoria")]
        public string Descricao { get; set; }
    }
}