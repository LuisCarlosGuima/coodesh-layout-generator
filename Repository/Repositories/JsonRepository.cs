using Domain.Entities;
using Domain.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;

namespace GeradorTxt
{
    public class JsonRepository : IJsonRepository
    {
        public List<Empresa> CarregarEmpresas(string jsonPath)
        {
            if (string.IsNullOrWhiteSpace(jsonPath))
                throw new ArgumentException("Caminho do JSON não informado.");

            if (!File.Exists(jsonPath))
                throw new FileNotFoundException("Arquivo JSON não encontrado.", jsonPath);

            try
            {
                var json = File.ReadAllText(jsonPath);
                var empresas = JsonConvert.DeserializeObject<List<Empresa>>(json);

                return empresas is null ? throw new Exception("O JSON não contém dados de empresas válidos.") : empresas;
            }
            catch (Exception ex)
            {
                throw new Exception("Falha ao desserializar JSON. Garanta que o arquivo está no formato esperado. Detalhes: " + ex.Message, ex);
            }
        }
    }
}
