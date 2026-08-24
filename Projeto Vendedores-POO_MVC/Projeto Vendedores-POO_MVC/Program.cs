using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_Vendedores_POO_MVC
{
    public class Venda
    {
        private int qtde;
        private double valor;

        public int Qtde
        {
            get { return qtde; }
            set { qtde = value; }
        }

        public double Valor
        {
            get { return valor; }
            set { valor = value; }
        }

        public Venda(int qtde, double valor)
        {
            this.qtde = qtde;
            this.valor = valor;
        }

        public double ValorMedio()
        {
            if (qtde == 0)
            {
                return 0;
            }
            return valor / qtde;
        }
    }

    // --- CLASSE VENDEDOR ---
    public class Vendedor
    {
        private int id;
        private string nome;
        private double percComissao;
        private Venda[] asVendas;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public string Nome
        {
            get { return nome; }
            set { nome = value; }
        }

        public double PercComissao
        {
            get { return percComissao; }
            set { percComissao = value; }
        }

        public Venda[] AsVendas
        {
            get { return asVendas; }
        }

        public Vendedor(int id, string nome, double percComissao)
        {
            this.id = id;
            this.nome = nome;
            this.percComissao = percComissao;
            this.asVendas = new Venda[31]; // Um para cada dia do mês (0 a 30)
        }

        public void RegistrarVenda(int dia, Venda venda)
        {
            // Verifica se o dia é válido (1 a 31)
            if (dia >= 1 && dia <= 31)
            {
                // Array começa em 0, então dia 1 é índice 0
                asVendas[dia - 1] = venda;
            }
            else
            {
                Console.WriteLine("Dia inválido!");
            }
        }

        public double ValorVendas()
        {
            double total = 0;
            for (int i = 0; i < 31; i++)
            {
                if (asVendas[i] != null)
                {
                    total += asVendas[i].Valor;
                }
            }
            return total;
        }

        public double ValorComissao()
        {
            // Calcula a comissão sobre o total de vendas
            return ValorVendas() * (percComissao / 100);
        }
    }

    // --- CLASSE VENDEDORES ---
    public class Vendedores
    {
        private Vendedor[] osVendedores;
        private int max;
        private int qtde;

        public int Max
        {
            get { return max; }
        }

        public int Qtde
        {
            get { return qtde; }
        }

        public Vendedor[] OsVendedores
        {
            get { return osVendedores; }
        }

        public Vendedores(int max)
        {
            this.max = max;
            this.osVendedores = new Vendedor[max];
            this.qtde = 0;
        }

        public bool AddVendedor(Vendedor v)
        {
            if (qtde < max)
            {
                osVendedores[qtde] = v;
                qtde++;
                return true;
            }
            return false;
        }

        public bool DelVendedor(Vendedor v)
        {
            int posicao = -1;

            // Busca o vendedor no array
            for (int i = 0; i < qtde; i++)
            {
                if (osVendedores[i].Id == v.Id)
                {
                    posicao = i;
                    break;
                }
            }

            // Se encontrou o vendedor, faz a validação para exclusão
            if (posicao != -1)
            {
                Vendedor encontrado = osVendedores[posicao];

                // (***) O vendedor só poderá ser excluído se não houver vendas
                bool temVendas = false;
                for (int i = 0; i < 31; i++)
                {
                    if (encontrado.AsVendas[i] != null)
                    {
                        temVendas = true;
                        break;
                    }
                }

                if (temVendas)
                {
                    Console.WriteLine("O vendedor não pode ser excluído, pois possui vendas registradas.");
                    return false;
                }

                // Desloca os elementos para preencher o buraco no array
                for (int i = posicao; i < qtde - 1; i++)
                {
                    osVendedores[i] = osVendedores[i + 1];
                }

                osVendedores[qtde - 1] = null;
                qtde--;
                return true;
            }
            return false;
        }

        public Vendedor SearchVendedor(Vendedor v)
        {
            for (int i = 0; i < qtde; i++)
            {
                if (osVendedores[i].Id == v.Id)
                {
                    return osVendedores[i];
                }
            }
            return null; // Retorna nulo se não encontrar
        }

        public double ValorVendas()
        {
            double totalGeral = 0;
            for (int i = 0; i < qtde; i++)
            {
                totalGeral += osVendedores[i].ValorVendas();
            }
            return totalGeral;
        }

        public double ValorComissao()
        {
            double totalComissao = 0;
            for (int i = 0; i < qtde; i++)
            {
                totalComissao += osVendedores[i].ValorComissao();
            }
            return totalComissao;
        }
    }

    // --- PROGRAMA PRINCIPAL ---
    class Program
    {
        static void Main(string[] args)
        {
            // (*) Limita o quantitativo de vendedores cadastrados ao máximo de 10
            Vendedores gerenciador = new Vendedores(10);
            int opcao = -1;

            while (opcao != 0)
            {
                Console.WriteLine("\n--- SISTEMA DE VENDAS ---");
                Console.WriteLine("0. Sair");
                Console.WriteLine("1. Cadastrar vendedor");
                Console.WriteLine("2. Consultar vendedor");
                Console.WriteLine("3. Excluir vendedor");
                Console.WriteLine("4. Registrar venda");
                Console.WriteLine("5. Listar vendedores");
                Console.Write("Escolha uma opção: ");

                if (!int.TryParse(Console.ReadLine(), out opcao))
                {
                    Console.WriteLine("Opção inválida!");
                    continue;
                }

                switch (opcao)
                {
                    case 0:
                        Console.WriteLine("Saindo do sistema...");
                        break;

                    case 1:
                        if (gerenciador.Qtde >= gerenciador.Max)
                        {
                            Console.WriteLine("Limite máximo de vendedores alcançado!");
                            break;
                        }

                        Console.Write("Digite o ID: ");
                        int idCad = int.Parse(Console.ReadLine());
                        Console.Write("Digite o Nome: ");
                        string nome = Console.ReadLine();
                        Console.Write("Digite o percentual de comissão (%): ");
                        double comissao = double.Parse(Console.ReadLine());

                        Vendedor novoVendedor = new Vendedor(idCad, nome, comissao);
                        if (gerenciador.AddVendedor(novoVendedor))
                        {
                            Console.WriteLine("Vendedor cadastrado com sucesso!");
                        }
                        break;

                    case 2:
                        Console.Write("Digite o ID do vendedor a ser consultado: ");
                        int idCons = int.Parse(Console.ReadLine());

                        Vendedor vendCons = gerenciador.SearchVendedor(new Vendedor(idCons, "", 0));

                        if (vendCons != null)
                        {
                            // (**) Mostra dados, total de vendas, comissão devida e valor médio diário
                            Console.WriteLine($"\nID: {vendCons.Id} | Nome: {vendCons.Nome}");
                            Console.WriteLine($"Total de Vendas: R$ {vendCons.ValorVendas():F2}");
                            Console.WriteLine($"Comissão Devida: R$ {vendCons.ValorComissao():F2}");

                            Console.WriteLine("\nMédias diárias:");
                            bool teveVenda = false;
                            for (int i = 0; i < 31; i++)
                            {
                                if (vendCons.AsVendas[i] != null)
                                {
                                    Console.WriteLine($"Dia {i + 1}: Média de R$ {vendCons.AsVendas[i].ValorMedio():F2} por venda");
                                    teveVenda = true;
                                }
                            }
                            if (!teveVenda)
                            {
                                Console.WriteLine("Nenhuma venda registrada para este vendedor.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Vendedor não encontrado.");
                        }
                        break;

                    case 3:
                        Console.Write("Digite o ID do vendedor a ser excluído: ");
                        int idExc = int.Parse(Console.ReadLine());

                        Vendedor vendExc = new Vendedor(idExc, "", 0);
                        if (gerenciador.DelVendedor(vendExc))
                        {
                            Console.WriteLine("Vendedor excluído com sucesso.");
                        }
                        break;

                    case 4:
                        Console.Write("Digite o ID do vendedor: ");
                        int idVenda = int.Parse(Console.ReadLine());

                        Vendedor vendedorDaVenda = gerenciador.SearchVendedor(new Vendedor(idVenda, "", 0));

                        if (vendedorDaVenda != null)
                        {
                            Console.Write("Digite o dia da venda (1 a 31): ");
                            int dia = int.Parse(Console.ReadLine());

                            Console.Write("Digite a quantidade de itens vendidos: ");
                            int qtdeVenda = int.Parse(Console.ReadLine());

                            Console.Write("Digite o valor total da venda: R$ ");
                            double valorVenda = double.Parse(Console.ReadLine());

                            Venda novaVenda = new Venda(qtdeVenda, valorVenda);
                            vendedorDaVenda.RegistrarVenda(dia, novaVenda);
                            Console.WriteLine("Venda registrada com sucesso!");
                        }
                        else
                        {
                            Console.WriteLine("Vendedor não encontrado.");
                        }
                        break;

                    case 5:
                        Console.WriteLine("\n--- LISTAGEM DE VENDEDORES ---");
                        // (****) Informa id, nome, total de vendas e comissão devida para cada vendedor
                        for (int i = 0; i < gerenciador.Qtde; i++)
                        {
                            Vendedor v = gerenciador.OsVendedores[i];
                            Console.WriteLine($"ID: {v.Id} | Nome: {v.Nome} | Total Vendas: R$ {v.ValorVendas():F2} | Comissão: R$ {v.ValorComissao():F2}");
                        }

                        // Ao final da listagem, totaliza os valores
                        Console.WriteLine("------------------------------");
                        Console.WriteLine($"VALOR TOTAL VENDAS GERAL: R$ {gerenciador.ValorVendas():F2}");
                        Console.WriteLine($"VALOR TOTAL COMISSÕES: R$ {gerenciador.ValorComissao():F2}");
                        break;

                    default:
                        Console.WriteLine("Opção inválida, tente novamente.");
                        break;
                }
            }
        }
    }
}
