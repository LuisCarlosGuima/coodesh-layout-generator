using System;
using System.IO;

namespace GeradorTxt.Application
{
    public class AppConfig
    {
        public string JsonPath { get; private set; }
        public string OutputDir { get; private set; }

        public AppConfig()
        {
            JsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data", "base-dados.json");
            OutputDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "out");
        }

        public void SetJsonPath(string caminho)
            => JsonPath = caminho;

        public void SetOutputDir(string caminho)
            => OutputDir = caminho;
    }
}