using Domain.Interfaces;
using GeradorTxt.Service.Factory;
using System;
using System.IO;

namespace GeradorTxt.Application
{
    public class ArquivoGeracaoService
    {
        private readonly AppConfig _config;
        private readonly IJsonRepository _repository;

        public ArquivoGeracaoService(AppConfig config)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            _repository = new JsonRepository();
        }

        public void ConfigurarJson(string caminho)
        {
            if (string.IsNullOrWhiteSpace(caminho))
                throw new ArgumentException("Caminho do JSON não pode ser vazio.");

            if (!File.Exists(caminho))
                throw new FileNotFoundException("Arquivo JSON não encontrado.");

            _config.SetJsonPath(caminho);
        }

        public void ConfigurarOutput(string caminho)
        {
            if (string.IsNullOrWhiteSpace(caminho))
                throw new ArgumentException("Diretório inválido.");

            if (!Directory.Exists(caminho))
                Directory.CreateDirectory(caminho);

            _config.SetOutputDir(caminho);
        }

        public string GerarArquivo(int versaoLayout)
        {
            ValidarConfiguracoes();

            var empresas = _repository.CarregarEmpresas(_config.JsonPath);
            var gerador = GeradorFactory.Criar(versaoLayout);

            var nomeArquivo = $"saida_leiaute_v0{versaoLayout}_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
            var fullPath = Path.Combine(_config.OutputDir, nomeArquivo);

            gerador.Gerar(empresas, fullPath);

            return fullPath;
        }

        private void ValidarConfiguracoes()
        {
            if (string.IsNullOrWhiteSpace(_config.JsonPath))
                throw new InvalidOperationException("Arquivo JSON não configurado.");

            if (!File.Exists(_config.JsonPath))
                throw new FileNotFoundException("Arquivo JSON não encontrado.");

            if (string.IsNullOrWhiteSpace(_config.OutputDir))
                throw new InvalidOperationException("Diretório de saída não configurado.");

            if (!Directory.Exists(_config.OutputDir))
                Directory.CreateDirectory(_config.OutputDir);
        }

        public string ObterJsonAtual()
            => _config.JsonPath;

        public string ObterOutputAtual()
            => _config.OutputDir;
    }
}