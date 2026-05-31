using Domain.Entities;
using Service.Layout01;
using Service.Layout02;

namespace GeradorTxt.Tests
{
    public class GeradorArquivoTests
    {
        [Test]
        public void DeveGerarLayout01ComLinhas09E99()
        {
            var empresas = CriarDadosLayout01();
            var arquivo = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".txt");

            try
            {
                var gerador = new GeradorLayout01();
                gerador.Gerar(empresas, arquivo);

                var linhas = File.ReadAllLines(arquivo);

                Assert.That(linhas.Any(x => x.StartsWith("00|")), Is.True);
                Assert.That(linhas.Any(x => x.StartsWith("01|")), Is.True);
                Assert.That(linhas.Any(x => x.StartsWith("02|")), Is.True);
                Assert.That(linhas.Any(x => x.StartsWith("09|00|")), Is.True);
                Assert.That(linhas.Any(x => x.StartsWith("09|01|")), Is.True);
                Assert.That(linhas.Any(x => x.StartsWith("09|02|")), Is.True);
                Assert.That(linhas.Any(x => x.StartsWith("09|03|0")), Is.True);
                Assert.That(linhas.Last().StartsWith("99|"), Is.True);
            }
            finally
            {
                if (File.Exists(arquivo))
                    File.Delete(arquivo);
            }
        }

        [Test]
        public void DeveGerarLayout02ComLinha03()
        {
            var empresas = CriarDadosLayout02();
            var arquivo = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".txt");

            try
            {
                var gerador = new GeradorLayout02();
                gerador.Gerar(empresas, arquivo);

                var linhas = File.ReadAllLines(arquivo);

                Assert.That(linhas.Any(x => x.StartsWith("02|1|")), Is.True);
                Assert.That(linhas.Any(x => x.StartsWith("03|1|")), Is.True);
                Assert.That(linhas.Any(x => x.StartsWith("09|03|")), Is.True);
                Assert.That(linhas.Last().StartsWith("99|"), Is.True);
            }
            finally
            {
                if (File.Exists(arquivo))
                    File.Delete(arquivo);
            }
        }

        [Test]
        public void DeveFalharQuandoSomaDosItensNaoBater()
        {
            var empresas = CriarDadosInvalidos();
            var arquivo = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".txt");

            try
            {
                var gerador = new GeradorLayout01();

                Assert.Throws<InvalidOperationException>(() => gerador.Gerar(empresas, arquivo));
            }
            finally
            {
                if (File.Exists(arquivo))
                    File.Delete(arquivo);
            }
        }

        private List<Empresa> CriarDadosLayout01()
        {
            return new List<Empresa>
            {
                new Empresa
                {
                    CNPJ = "00.000.000/0001-00",
                    Nome = "Empresa Teste LTDA",
                    Telefone = "(11) 99999-9999",
                    Documentos = new List<Documento>
                    {
                        new Documento
                        {
                            Modelo = "NF",
                            Numero = "1",
                            Valor = 30m,
                            Itens = new List<ItemDocumento>
                            {
                                new ItemDocumento { Descricao = "Item A", Valor = 10m },
                                new ItemDocumento { Descricao = "Item B", Valor = 20m }
                            }
                        }
                    }
                }
            };
        }

        private List<Empresa> CriarDadosLayout02()
        {
            return new List<Empresa>
            {
                new Empresa
                {
                    CNPJ = "00.000.000/0001-00",
                    Nome = "Empresa Teste LTDA",
                    Telefone = "(11) 99999-9999",
                    Documentos = new List<Documento>
                    {
                        new Documento
                        {
                            Modelo = "NF",
                            Numero = "1",
                            Valor = 30m,
                            Itens = new List<ItemDocumento>
                            {
                                new ItemDocumento
                                {
                                    Numero = 1,
                                    Descricao = "Item A",
                                    Valor = 10m,
                                    Categorias = new List<CategoriaItem>
                                    {
                                        new CategoriaItem { Numero = 1, Descricao = "Categoria 1" }
                                    }
                                },
                                new ItemDocumento
                                {
                                    Numero = 2,
                                    Descricao = "Item B",
                                    Valor = 20m,
                                    Categorias = new List<CategoriaItem>
                                    {
                                        new CategoriaItem { Numero = 1, Descricao = "Categoria 2" },
                                        new CategoriaItem { Numero = 2, Descricao = "Categoria 3" }
                                    }
                                }
                            }
                        }
                    }
                }
            };
        }

        private List<Empresa> CriarDadosInvalidos()
        {
            return new List<Empresa>
            {
                new Empresa
                {
                    CNPJ = "00.000.000/0001-00",
                    Nome = "Empresa Teste LTDA",
                    Telefone = "(11) 99999-9999",
                    Documentos = new List<Documento>
                    {
                        new Documento
                        {
                            Modelo = "NF",
                            Numero = "1",
                            Valor = 50m,
                            Itens = new List<ItemDocumento>
                            {
                                new ItemDocumento { Descricao = "Item A", Valor = 10m }
                            }
                        }
                    }
                }
            };
        }

        [Test]
        public void DeveGerarContagemCorretaDeLinhas()
        {
            var empresas = CriarDadosLayout01();
            var arquivo = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".txt");

            try
            {
                var gerador = new GeradorLayout01();
                gerador.Gerar(empresas, arquivo);

                var linhas = File.ReadAllLines(arquivo);

                var linha09_00 = linhas.First(x => x.StartsWith("09|00|"));
                var linha09_01 = linhas.First(x => x.StartsWith("09|01|"));
                var linha09_02 = linhas.First(x => x.StartsWith("09|02|"));

                Assert.That(linha09_00, Is.EqualTo("09|00|1"));
                Assert.That(linha09_01, Is.EqualTo("09|01|1"));
                Assert.That(linha09_02, Is.EqualTo("09|02|2"));
            }
            finally
            {
                if (File.Exists(arquivo))
                    File.Delete(arquivo);
            }
        }

        [Test]
        public void DeveGerarTotalDeLinhasCorreto()
        {
            var empresas = CriarDadosLayout01();
            var arquivo = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".txt");

            try
            {
                var gerador = new GeradorLayout01();
                gerador.Gerar(empresas, arquivo);

                var linhas = File.ReadAllLines(arquivo);

                var linha99 = linhas.Last();

                Assert.That(linha99, Is.EqualTo($"99|{linhas.Length}"));
            }
            finally
            {
                if (File.Exists(arquivo))
                    File.Delete(arquivo);
            }
        }

        [Test]
        public void DeveGerarLayout02SemCategorias()
        {
            var empresas = new List<Empresa>
            {
                new Empresa
                {
                    CNPJ = "00",
                    Nome = "Teste",
                    Telefone = "123",
                    Documentos = new List<Documento>
                    {
                        new Documento
                        {
                            Modelo = "NF",
                            Numero = "1",
                            Valor = 10,
                            Itens = new List<ItemDocumento>
                            {
                                new ItemDocumento
                                {
                                    Numero = 1,
                                    Descricao = "Item",
                                    Valor = 10,
                                    Categorias = new List<CategoriaItem>()
                                }
                            }
                        }
                    }
                }
            };

            var arquivo = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".txt");

            try
            {
                var gerador = new GeradorLayout02();
                gerador.Gerar(empresas, arquivo);

                var linhas = File.ReadAllLines(arquivo);

                Assert.That(linhas.Any(x => x.StartsWith("03|")), Is.False);
            }
            finally
            {
                if (File.Exists(arquivo))
                    File.Delete(arquivo);
            }
        }

        [Test]
        public void DeveFalharQuandoItemSemNumeroNoLayout02()
        {
            var empresas = new List<Empresa>
            {
                new Empresa
                {
                    CNPJ = "00",
                    Nome = "Teste",
                    Telefone = "123",
                    Documentos = new List<Documento>
                    {
                        new Documento
                        {
                            Modelo = "NF",
                            Numero = "1",
                            Valor = 10,
                            Itens = new List<ItemDocumento>
                            {
                                new ItemDocumento
                                {
                                    Numero = 0,
                                    Descricao = "Item",
                                    Valor = 10
                                }
                            }
                        }
                    }
                }
            };

            var arquivo = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".txt");

            try
            {
                var gerador = new GeradorLayout02();

                Assert.Throws<InvalidOperationException>(() => gerador.Gerar(empresas, arquivo));
            }
            finally
            {
                if (File.Exists(arquivo))
                    File.Delete(arquivo);
            }
        }
    }
}