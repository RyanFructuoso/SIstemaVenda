using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SistemaVenda.Controller;
using SistemaVenda.model;
using SistemaVenda.View;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Diagnostics;
using System.Numerics;
using System.Text;

namespace SistemaVenda.controle
{
    internal class Relatorio
    {
        //private FuncionarioControle controller;
        public void salvarPdf(Document documento)
        {
            //var dialogo = new SaveFileDialog 
            //{
            //    Title = "Salvar Documento",
            //    FileName = "Nota.pdf",
            //    Filter = "(PDF)|*.pdf"
            //};
            //if (dialogo.ShowDialog() == DialogResult.OK)
            //{

            //}

            string pasta = Path.GetTempPath();

            string nomeArquivo = $"doc_{Guid.NewGuid()}.pdf";

            string caminho = Path.Combine(pasta, nomeArquivo);

            documento.GeneratePdf(caminho);

            // Abre o documento
            Process.Start( new ProcessStartInfo
            {
                FileName = caminho,
                    UseShellExecute = true
            });
        }

        public Document gerarNota(List<Item> itens)
        {
            //controller = new FuncionarioControle();
            //Funcionario? funcionario = controller.usuarioAutenticado();
            //string nome = (funcionario != null) ? funcionario.nome : "";

            DateTime data = DateTime.Now;

            var documento = Document.Create(conteudo => { // criando o documentos

                conteudo.Page(pagina => {
                    pagina.Size(PageSizes.A6);
                    pagina.PageColor(QuestPDF.Infrastructure.Color.FromHex("f7f7c7"));
                    pagina.Margin(1, QuestPDF.Infrastructure.Unit.Centimetre);
                    pagina.DefaultTextStyle(font => font.FontSize(10));

                // Repete em toda página
                pagina.Header().Column(coluna => {
                    coluna.Item().AlignCenter().Text("Silksong Supermercados").Bold();
                    coluna.Item().AlignCenter().Text("CNPJ 94.892.371/0615-82").FontSize(4);
                    coluna.Item().PaddingBottom(10).AlignCenter().Text("O abismo - 0000 - Sorocaba/SP").FontSize(5);
                    coluna.Item().AlignCenter().Text("Cupom de Venda").FontSize(18);
                    coluna.Item().LineHorizontal(2);
                    coluna.Item().LineHorizontal(0.5f);
                });

                // Conteudo principal
                pagina.Content().Column(coluna =>
                {
                    // Cabeçario dos itens
                    coluna.Item().Row(linha =>
                    {
                        linha.RelativeItem().Text("Item").FontSize(8);
                        linha.RelativeItem(3).Text("Descrição").FontSize(8);
                        linha.RelativeItem().Text("QTD").FontSize(8);
                        linha.RelativeItem().Text("Preço").FontSize(8);
                        linha.RelativeItem().Text("Total").FontSize(8).AlignRight();
                    });
                    coluna.Item().LineHorizontal(0.5f);

                    // Os itens descritos
                    for (int i = 0; i < itens.Count; i++)
                    {
                        Item item = itens[i];

                        coluna.Item().Row(linha =>
                        {
                            linha.ConstantItem(20).Text($"{i + 1}").FontSize(8);
                            linha.RelativeItem(3).Text(item.nomeProduto).FontSize(8);
                            linha.ConstantItem(20).Text(item.quantidade).FontSize(8);
                            linha.RelativeItem().Text($"{item.precoReal:C2}").FontSize(8);
                            linha.RelativeItem().AlignRight().Text($"{item.subTotal:C2}").FontSize(8);
                        });
                    }
                    coluna.Item().LineHorizontal(0.5f);

                    coluna.Item().Row(linha =>
                    {
                        decimal total = itens.Sum(item => item.subTotal);
                        linha.RelativeItem().Text("Total").FontSize(8);
                        linha.RelativeItem().AlignRight().Text($"{total:C2}").FontSize(8);
                    });
                });


                // Repete em toda página
                pagina.Footer().Column(coluna => {
                    coluna.Item().LineHorizontal(0.5f);
                    coluna.Item().Text($"Funcionário:");
                    coluna.Item().Text($"Data: {data:dd/MM/yyyy HH:mm:ss} ");
                    coluna.Item().Text("Volte sempre!!!");

                    coluna.Item().Text("Todos os produtos são de procedência duvidosa").FontSize(1);

                });

            }); 
        });
            documento.GeneratePdf("C:\\Users\\ryan.cfsilva\\Downloads\\Nota.pdf");

            return documento;
        }

        private void resumo(IContainer conteudo, List<Venda> listaDeVendas)
        {
            int quantidadeDeVendas = listaDeVendas.Count();
            Venda? maiorVenda = listaDeVendas.OrderByDescending(venda => venda.total).FirstOrDefault();
            Venda? menorVenda = listaDeVendas.OrderBy(venda => venda.total).FirstOrDefault();

            conteudo.Column(coluna =>
            {
                coluna.Item()
                .Background(Colors.BlueGrey.Darken1)
                .Border(0.5f, Colors.BlueGrey.Darken2)
                .Padding(8)
                .DefaultTextStyle(estilo => estilo.FontColor(Colors.White))
                .Text("RESUMO GERAL");

                coluna.Item().Row(linha =>
                {
                    linha.RelativeItem().Text($"Maior venda: {maiorVenda.total:C2}");
                    linha.RelativeItem().Text($"Menor venda: {menorVenda.total:C2}");
                    linha.RelativeItem().Text($"Total de vendas: {quantidadeDeVendas}");
                });
            });
        }

        private void rankFuncionario(IContainer conteudo, List<Venda> listaDeVendas)
        {
            var funcionarios = listaDeVendas.GroupBy(venda => new
            {
                venda.cod_funcionario,
                venda.nomeFuncionario
            }).Select(grupo => new
            {
                cod_funcionario = grupo.Key.cod_funcionario,
                nome = grupo.Key.nomeFuncionario,
                quantidadeVendas = grupo.Count(),
                total = grupo.Sum(venda => venda.total)
            }).OrderByDescending(funcionario => funcionario.total).ToList();

            conteudo.Column(coluna =>
            {
                coluna.Item()
                .Background(Colors.BlueGrey.Darken1)
                .Border(0.5f, Colors.BlueGrey.Darken2)
                .Padding(8)
                .DefaultTextStyle(estilo => estilo.FontColor(Colors.White))
                .Text("RANKING DOS FUNCIONÁRIOS");

                coluna.Spacing(10);

                coluna.Item().Table(tabela =>
                {
                    tabela.ColumnsDefinition(coluna =>
                    {
                        coluna.ConstantColumn(30);
                        coluna.ConstantColumn(40);
                        coluna.RelativeColumn(2);
                        coluna.ConstantColumn(40);
                        coluna.RelativeColumn();
                    });
                    tabela.Header(cabecalho =>
                    {
                        cabecalho.Cell().Background(Colors.Grey.Lighten1).BorderBottom(0.5f).Text("#");
                        cabecalho.Cell().Background(Colors.Grey.Lighten1).BorderBottom(0.5f).Text("cod");
                        cabecalho.Cell().Background(Colors.Grey.Lighten1).BorderBottom(0.5f).Text("nome");
                        cabecalho.Cell().Background(Colors.Grey.Lighten1).BorderBottom(0.5f).Text("QTD");
                        cabecalho.Cell().Background(Colors.Grey.Lighten1).BorderBottom(0.5f).Text("Total").AlignRight();
                    });
                    int posicao = 1;
                    foreach (var funcionario in funcionarios)
                    {
                        tabela.Cell().Text($"{posicao}");
                        tabela.Cell().Text($"{funcionario.cod_funcionario}");
                        tabela.Cell().Text($"{funcionario.nome}");
                        tabela.Cell().Text($"{funcionario.quantidadeVendas}");
                        tabela.Cell().Text($"{funcionario.total:C2}").AlignRight();
                        posicao++;
                    }
                });
            });
        }

        private void rankProdutos(IContainer conteudo, List<Venda> listaDeVendas)
        {
            var produtos = listaDeVendas.SelectMany(venda =>
                venda.itens.Select(item => new
                {
                    venda = venda,
                    item = item
                })
            ).GroupBy(registro => new
            {
                registro.item.cod_produto,
                registro.item.nomeProduto,
                registro.item.marcaProduto
            }).Select(grupo => new
            {
                codigo = grupo.Key.cod_produto,
                nome = grupo.Key.nomeProduto,
                marca = grupo.Key.marcaProduto,
                quantidade = grupo.Sum(i => i.item.quantidade),
                quantidadeVendas = grupo.Select(v => v.venda.cod_venda).Distinct().Count(),
                total = grupo.Sum(v => v.item.subTotal)
            }).OrderByDescending(produto => produto.total).ToList();



            conteudo.Column(coluna => {
                coluna.Item()
                .PaddingTop(15)
                .Background(Colors.BlueGrey.Darken1)
                .Border(0.5f, Colors.BlueGrey.Darken2)
                .Padding(8)
                .DefaultTextStyle(e => e.FontColor(Colors.White))
                .Text("RANKING DOS PRODUTOS");

                coluna.Spacing(10);

                coluna.Item().Table(tabela => {
                    tabela.ColumnsDefinition(coluna =>
                    {
                        coluna.ConstantColumn(30);
                        coluna.ConstantColumn(40);
                        coluna.RelativeColumn(2);
                        coluna.RelativeColumn(2);
                        coluna.ConstantColumn(40);
                        coluna.ConstantColumn(40);
                        coluna.RelativeColumn();
                    });
                    tabela.Header(cabecalho =>
                    {
                        cabecalho.Cell().Background(Colors.Grey.Lighten1).BorderBottom(0.5f).Text("#");
                        cabecalho.Cell().Background(Colors.Grey.Lighten1).BorderBottom(0.5f).Text("Cod");
                        cabecalho.Cell().Background(Colors.Grey.Lighten1).BorderBottom(0.5f).Text("Nome");
                        cabecalho.Cell().Background(Colors.Grey.Lighten1).BorderBottom(0.5f).Text("Marca");
                        cabecalho.Cell().Background(Colors.Grey.Lighten1).BorderBottom(0.5f).Text("QTD");
                        cabecalho.Cell().Background(Colors.Grey.Lighten1).BorderBottom(0.5f).Text("Vendas");
                        cabecalho.Cell().Background(Colors.Grey.Lighten1).BorderBottom(0.5f).Text("Total").AlignRight();
                    });
                    int pos = 1;
                    foreach (var produto in produtos)
                    {
                        tabela.Cell().Text($"{pos}º");
                        tabela.Cell().Text($"{produto.codigo}");
                        tabela.Cell().Text($"{produto.nome}");
                        tabela.Cell().Text($"{produto.marca}");
                        tabela.Cell().Text($"{produto.quantidade}");
                        tabela.Cell().Text($"{produto.quantidadeVendas}");
                        tabela.Cell().Text($"{produto.total:C2}").AlignRight();
                        pos++;
                    }
                });


            });
        }



        private void demonstrativo(IContainer conteudo, List<Venda> listaDeVendas)
        {
            decimal totalVendido = listaDeVendas.Sum(venda => venda.total);
            decimal taxa = 0.04m;
            decimal imposto = (totalVendido * taxa);

            // CMV
            decimal custoMercadoriaVendida = 0.24m;
            decimal custoMercadoria = custoMercadoriaVendida * totalVendido - totalVendido;

            conteudo.Column(coluna =>
            {
                coluna.Item()
                .PaddingTop(15)
                .Background(Colors.BlueGrey.Darken1)
                .Border(0.5f, Colors.BlueGrey.Darken2)
                .Padding(8)
                .DefaultTextStyle(estilo => estilo.FontColor(Colors.White))
                .Text("DEMONSTRATIVO DE VENDAS (DRE)");

                coluna.Item().Row(linha =>
                {
                    linha.RelativeItem().Text($"Faturamento").FontSize(16);
                    linha.RelativeItem().Text($"{totalVendido:C2}").AlignRight().FontSize(16);
                });
                coluna.Item().Row(linha => {
                    linha.RelativeItem().Text($"Imposto {taxa * 100}%").FontSize(16);
                    linha.RelativeItem().Text($"{imposto:C2}").AlignRight().FontSize(16);
                });
                coluna.Item().Row(linha => {
                    linha.RelativeItem().Text($"Receita Liquida").FontSize(16).Bold();
                    linha.RelativeItem().Text($"{totalVendido - imposto:C2}").AlignRight().FontSize(16).Bold();
                });
                coluna.Item().Row(linha => {
                    linha.RelativeItem().Text($"Custo de Mercadoria Vendida").FontSize(16);
                    linha.RelativeItem().Text($"{custoMercadoria:C2}").AlignRight().FontSize(16);
                });
                coluna.Item().Row(linha => {
                    linha.RelativeItem().Text($"Lucro Bruto").FontSize(16).Bold();
                    linha.RelativeItem().Text($"{(totalVendido - imposto) + custoMercadoria:C2}").AlignRight().FontSize(16).Bold();
                });
            });
        }


        public Document gerarRelatorioMensal(List<Venda> listaDeVendas)
        {
            DateTime data = DateTime.Now;
            int quantidadeDeVendas = listaDeVendas.Count();
            DateTime dataInicial = listaDeVendas.Min(venda => venda.data);
            DateTime dataFinal = listaDeVendas.Max(venda => venda.data);

            var documento = Document.Create(conteudo =>
            {
                conteudo.Page(pagina =>
                {
                    pagina.Size(PageSizes.A4);
                    pagina.Margin(10);
                    pagina.DefaultTextStyle(estilo => estilo.FontSize(12));

                    // Cabeçalho
                    pagina.Header().Column(coluna =>
                    {
                        coluna.Item().Text("Relatório Mensal").AlignCenter().FontSize(18);
                        coluna.Item().Text("Silksong Store");
                        coluna.Item().Text($"Periodo: {dataInicial:dd/MM/yyyy} a {dataFinal:dd/MM/yyyy}");
                        coluna.Item().LineHorizontal(1f);
                    });

                    

                    pagina.Content().Column(coluna =>
                    {
                        if (quantidadeDeVendas < 1)
                        {
                            coluna.Item().Text("Não ha registro de vendas!!!");
                            return;
                        }
                        // Resumo
                        coluna.Item().Element(conteudo => resumo(conteudo, listaDeVendas));

                        // Ranking funcionários
                        coluna.Item().Element(conteudo => rankFuncionario(conteudo, listaDeVendas));

                        // Ranking Produtos
                        coluna.Item().Element(conteudo => rankProdutos(conteudo, listaDeVendas));

                        // Demonstrativo
                        coluna.Item().Element(conteudo => demonstrativo(conteudo, listaDeVendas));
                    });

                    // Rodapé
                    pagina.Footer().Column(coluna =>
                    {
                        coluna.Item().LineHorizontal(1f);
                        coluna.Item().Row(linha =>
                        {
                            linha.RelativeItem().Text($"Gerado em: {data:dd:MM:yyyy HH:mm:ss}");
                            linha.RelativeItem().AlignRight().Text(texto =>
                            {
                                texto.Span("Pagina ");
                                texto.CurrentPageNumber();
                                texto.Span(" de ");
                                texto.TotalPages();
                            });
                        });
                    });

                });
            });
            return documento;
        }

    }
}
