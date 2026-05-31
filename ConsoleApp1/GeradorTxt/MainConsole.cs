using GeradorTxt.Application;
using System;
using System.IO;

namespace GeradorTxt
{
    public static class MainConsole
    {
        private static readonly AppConfig _config = new AppConfig();
        private static readonly ArquivoGeracaoService _service = new ArquivoGeracaoService(_config);

        public static void Run()
        {
            Directory.CreateDirectory(_config.OutputDir);

            while (true)
            {
                ExibirMenu();

                var opcao = Console.ReadLine();
                Console.WriteLine();
                Console.Clear();

                switch (opcao)
                {
                    case "1":
                        ConfigurarJson();
                        break;

                    case "2":
                        ConfigurarOutput();
                        break;

                    case "3":
                        GerarArquivo();
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Opção inválida.");
                        AguardaAcao();
                        break;
                }
            }
        }

        private static void ExibirMenu()
        {
            Console.WriteLine();
            Console.WriteLine("Menu");
            Console.WriteLine($"1. Configurar arquivo .json (base de dados) | Caminho atual: {_service.ObterJsonAtual()}");
            Console.WriteLine($"2. Configurar diretório de output | Caminho atual: {_service.ObterOutputAtual()}");
            Console.WriteLine("3. Gerar arquivo");
            Console.WriteLine("0. Sair");
            Console.Write("Opção: ");
        }

        private static void ConfigurarJson()
        {
            Console.Write("Informe o caminho do JSON (ENTER mantém): ");
            var caminho = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(caminho))
            {
                Console.WriteLine("Mantido: " + _service.ObterJsonAtual());
                AguardaAcao();
                return;
            }

            try
            {
                _service.ConfigurarJson(caminho);
                Console.WriteLine("OK! JSON configurado.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro: " + ex.Message);
            }

            AguardaAcao();
        }

        private static void ConfigurarOutput()
        {
            Console.Write("Informe o diretório de saída (ENTER mantém): ");
            var caminho = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(caminho))
            {
                Console.WriteLine("Mantido: " + _service.ObterOutputAtual());
                AguardaAcao();
                return;
            }

            try
            {
                _service.ConfigurarOutput(caminho);
                Console.WriteLine("OK! Diretório configurado.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro: " + ex.Message);
            }

            AguardaAcao();
        }
        private static void GerarArquivo()
        {
            try
            {
                Console.Write("Informe a versão do leiaute (1 ou 2): ");
                var versaoTexto = Console.ReadLine();

                if (!int.TryParse(versaoTexto, out var versaoLayout))
                {
                    Console.WriteLine("Versão inválida.");
                    AguardaAcao();
                    return;
                }

                var caminhoGerado = _service.GerarArquivo(versaoLayout);
                Console.WriteLine("Arquivo gerado em: " + caminhoGerado);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao gerar arquivo: " + ex.Message);
            }

            AguardaAcao();
        }

        private static void AguardaAcao()
        {
            Console.WriteLine("\nPressione uma tecla para continuar...");
            Console.ReadLine();
            Console.Clear();
        }
    }
}