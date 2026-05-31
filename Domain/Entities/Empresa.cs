using Newtonsoft.Json;
using System.Collections.Generic;

namespace Domain.Entities
{

    public class Empresa
    {
        [JsonProperty("cnpj")]
        public string CNPJ { get; set; }

        [JsonProperty("nome")]
        public string Nome { get; set; }

        [JsonProperty("telefone")]
        public string Telefone { get; set; }

        [JsonProperty("documentos")]
        public List<Documento> Documentos { get; set; } = new List<Documento>();
    }
}