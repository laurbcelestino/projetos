using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace projetos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcao = 0;
            while (opcao != 8)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine(@"
░██████╗██╗░██████╗████████╗███████╗███╗░░░███╗░█████╗░  ██████╗░███████╗
██╔════╝██║██╔════╝╚══██╔══╝██╔════╝████╗░████║██╔══██╗  ██╔══██╗██╔════╝
╚█████╗░██║╚█████╗░░░░██║░░░█████╗░░██╔████╔██║███████║  ██║░░██║█████╗░░
░╚═══██╗██║░╚═══██╗░░░██║░░░██╔══╝░░██║╚██╔╝██║██╔══██║  ██║░░██║██╔══╝░░
██████╔╝██║██████╔╝░░░██║░░░███████╗██║░╚═╝░██║██║░░██║  ██████╔╝███████╗
╚═════╝░╚═╝╚═════╝░░░░╚═╝░░░╚══════╝╚═╝░░░░░╚═╝╚═╝░░╚═╝  ╚═════╝░╚══════╝

░█████╗░░█████╗░██████╗░░█████╗░░██████╗████████╗██████╗░░█████╗░░██████╗
██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔════╝╚══██╔══╝██╔══██╗██╔══██╗██╔════╝
██║░░╚═╝███████║██║░░██║███████║╚█████╗░░░░██║░░░██████╔╝██║░░██║╚█████╗░
██║░░██╗██╔══██║██║░░██║██╔══██║░╚═══██╗░░░██║░░░██╔══██╗██║░░██║░╚═══██╗
╚█████╔╝██║░░██║██████╔╝██║░░██║██████╔╝░░░██║░░░██║░░██║╚█████╔╝██████╔╝
░╚════╝░╚═╝░░╚═╝╚═════╝░╚═╝░░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝░╚════╝░╚═════╝░");
                Console.ResetColor();
                Console.WriteLine("\n 1 - Cadastro De Animes");
                Console.WriteLine("\n 2 - Cadastro De Supers");
                Console.WriteLine("\n 3 - Cadastro De Séries");
                Console.WriteLine("\n 4 - Cadastro De Locadora VHS");
                Console.WriteLine("\n 5 - Cadastro De Oficina Mecânica");
                Console.WriteLine("\n 6 - Cadastro De Livros");
                Console.WriteLine("\n 7 - Cadastro De Restaurante/Cardápio");
                Console.WriteLine("\n 8 - Cadastro De Jogos");
                Console.WriteLine("\n 9 - Cadastro De Músicas");
                Console.WriteLine("\n 10 - Sair"); ;
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Digite a opção escolhida: ");
                Console.ResetColor();
                opcao = int.Parse(Console.ReadLine());
                switch (opcao)
                {
                    case 1:
                        cadastroanime();
                        break;
                    case 2:
                        cadastrosupers();
                        break;
                    case 3:
                        cadastroseries();
                        break;
                    case 4:
                        cadastrolocadoravhs();
                        break;
                    case 5:
                        cadastromecanica();
                        break;
                    case 6:
                        cadastrolivros();
                        break;
                    case 7:
                        cadastrorestaurante();
                        break;
                    case 8:
                        cadastrojogos();
                        break;
                    case 9:
                        cadastromusica();
                        break;
                    case 10:
                        encerramento();
                        break;
                    default:
                        break;
                        Console.ForegroundColor = ConsoleColor.DarkBlue;
                        Console.WriteLine("Opção Invalida!!");
                        Console.ResetColor();
                        Thread.Sleep(2000); // pausa na programação por 2s  
                }

            }


        }

        static void cadastroanime()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(@"
░█████╗░░█████╗░██████╗░░█████╗░░██████╗████████╗██████╗░░█████╗░  ░█████╗░███╗░░██╗██╗███╗░░░███╗███████╗
██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔════╝╚══██╔══╝██╔══██╗██╔══██╗  ██╔══██╗████╗░██║██║████╗░████║██╔════╝
██║░░╚═╝███████║██║░░██║███████║╚█████╗░░░░██║░░░██████╔╝██║░░██║  ███████║██╔██╗██║██║██╔████╔██║█████╗░░
██║░░██╗██╔══██║██║░░██║██╔══██║░╚═══██╗░░░██║░░░██╔══██╗██║░░██║  ██╔══██║██║╚████║██║██║╚██╔╝██║██╔══╝░░
╚█████╔╝██║░░██║██████╔╝██║░░██║██████╔╝░░░██║░░░██║░░██║╚█████╔╝  ██║░░██║██║░╚███║██║██║░╚═╝░██║███████╗
░╚════╝░╚═╝░░╚═╝╚═════╝░╚═╝░░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝░╚════╝░  ╚═╝░░╚═╝╚═╝░░╚══╝╚═╝╚═╝░░░░░╚═╝╚══════╝");
            Console.WriteLine("Qual o nome do Anime??");
            string nomeanime = Console.ReadLine();
            Console.WriteLine("QTD de Episódios");
            int qtdEpisodios = int.Parse(Console.ReadLine());
            for (int i = 1; i <= qtdEpisodios; i++) 
            {
                Console.WriteLine("\n QTD de Episodios: ");
                int QTDEpisodios = int.Parse(Console.ReadLine());
            }
            Console.WriteLine("Ano de Lançamento:");
            string anolancamento = Console.ReadLine();
            Console.WriteLine("Quem é o Personagem Principal?");
            string personagemprincipal = Console.ReadLine();
            Console.WriteLine("Quais Categorias?");
            string categorias = Console.ReadLine();
            Console.WriteLine("Categoria");
            string categoria = Console.ReadLine();
            Console.WriteLine("Avaliação");
            string avaliacao = Console.ReadLine();
            Console.WriteLine("O Seu Cadastro Foi Encerrado!!");
            string cadastroencerrado = Console.ReadLine();
            Thread.Sleep(2000); // pausa na programção por 2s
        }


        static void cadastrosupers()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(@"
░█████╗░░█████╗░██████╗░░█████╗░░██████╗████████╗██████╗░░█████╗░  ░██████╗██╗░░░██╗██████╗░███████╗██████╗░░██████╗
██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔════╝╚══██╔══╝██╔══██╗██╔══██╗  ██╔════╝██║░░░██║██╔══██╗██╔════╝██╔══██╗██╔════╝
██║░░╚═╝███████║██║░░██║███████║╚█████╗░░░░██║░░░██████╔╝██║░░██║  ╚█████╗░██║░░░██║██████╔╝█████╗░░██████╔╝╚█████╗░
██║░░██╗██╔══██║██║░░██║██╔══██║░╚═══██╗░░░██║░░░██╔══██╗██║░░██║  ░╚═══██╗██║░░░██║██╔═══╝░██╔══╝░░██╔══██╗░╚═══██╗
╚█████╔╝██║░░██║██████╔╝██║░░██║██████╔╝░░░██║░░░██║░░██║╚█████╔╝  ██████╔╝╚██████╔╝██║░░░░░███████╗██║░░██║██████╔╝
░╚════╝░╚═╝░░╚═╝╚═════╝░╚═╝░░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝░╚════╝░  ╚═════╝░░╚═════╝░╚═╝░░░░░╚══════╝╚═╝░░╚═╝╚═════╝░");
            Console.WriteLine("Ele é um Herói OU Vilão?");
            string heirovilao = Console.ReadLine();
            Console.WriteLine("Qual a Identidade Verdadeira do Herói/Vilão?");
            string identidadeheroi = Console.ReadLine();
            Console.WriteLine("Qual é o Nome de Herói/Vilão dele?");
            string nomeheroi = Console.ReadLine();
            Console.WriteLine("Data De Nascimento");
            string datanascimento = Console.ReadLine();
            Console.WriteLine("Altura de Ambos Herói/Vilão");
            string alturavilaoheroi = Console.ReadLine();
            Console.WriteLine("Qual o Peso?");
            string peso = Console.ReadLine();
            Console.WriteLine("Gênero");
            string genero = Console.ReadLine();
            Console.WriteLine("Descrção De Traje");
            string descricaotraje = Console.ReadLine();
            Console.WriteLine("Habilidades do Herói/Vilão");
            string habilidadesheroivilao = Console.ReadLine();
            Console.WriteLine("Quais poderes do seu Herói/Vilão?");
            string poderheroivilao = Console.ReadLine();
            Console.WriteLine("Pontos Fortes");
            string pontosfracos = Console.ReadLine();
            Console.WriteLine("Fraquezas"); 
            string fraquezas = Console.ReadLine();
            Console.WriteLine("Qual o nêmesis do seu Héroi/Vilão?");
            string nemesisvilaoheroi = Console.ReadLine();
            Console.WriteLine ("QTD de aliados");
            int qtdaliados = int.Parse(Console.ReadLine());
            for (int i = 1; i <= qtdaliados; i++) 
            {
                Console.WriteLine("\n QTD de aliados: ");
                int QTDaliados = int.Parse(Console.ReadLine());
            }
            Console.WriteLine("O Seu Cadastro Foi Encerrado!!");
            string cadastroencerrado = Console.ReadLine();
            Thread.Sleep(2000); // pausa na programção por 2s


        }


        static void cadastroseries()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(@"
░█████╗░░█████╗░██████╗░░█████╗░░██████╗████████╗██████╗░░█████╗░  ░██████╗███████╗██████╗░██╗███████╗░██████╗
██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔════╝╚══██╔══╝██╔══██╗██╔══██╗  ██╔════╝██╔════╝██╔══██╗██║██╔════╝██╔════╝
██║░░╚═╝███████║██║░░██║███████║╚█████╗░░░░██║░░░██████╔╝██║░░██║  ╚█████╗░█████╗░░██████╔╝██║█████╗░░╚█████╗░
██║░░██╗██╔══██║██║░░██║██╔══██║░╚═══██╗░░░██║░░░██╔══██╗██║░░██║  ░╚═══██╗██╔══╝░░██╔══██╗██║██╔══╝░░░╚═══██╗
╚█████╔╝██║░░██║██████╔╝██║░░██║██████╔╝░░░██║░░░██║░░██║╚█████╔╝  ██████╔╝███████╗██║░░██║██║███████╗██████╔╝
░╚════╝░╚═╝░░╚═╝╚═════╝░╚═╝░░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝░╚════╝░  ╚═════╝░╚══════╝╚═╝░░╚═╝╚═╝╚══════╝╚═════╝░");
            Console.WriteLine(" Qual o Nome Da Série?");
            string nomeserie = Console.ReadLine();
            Console.WriteLine("QTD Episódios");
            int qtdepisodios = int.Parse(Console.ReadLine());
            for (int i = 1; i <= qtdepisodios; i++) 
            {
                Console.WriteLine("\n QTD de episodios: ");
                int QTDepisodios = int.Parse(Console.ReadLine());
            }
            Console.WriteLine("QTD de Temporadas");
            int qtdtemporadas = int.Parse(Console.ReadLine());
            for (int i = 1; i <= qtdtemporadas; i++) 
            {
                Console.WriteLine("\n QTD de temporadas: ");
                int QTDtemporadas = int.Parse(Console.ReadLine());
            }
            Console.WriteLine("Qual O Ano De Lançamento?");
            string anolancamento = Console.ReadLine();
            Console.WriteLine("Personagem Principal");
            string personagemprincipal = Console.ReadLine();
            Console.WriteLine("Qual o Vilão?");
            string qualvilao = Console.ReadLine();
            Console.WriteLine("Categoria");
            string caegoriaserie = Console.ReadLine();
            Console.WriteLine("Classificação");
            string classificacaoserie = Console.ReadLine();
            Console.WriteLine("O Seu Cadastro Foi Encerrado!!");
            string cadastroencerrado = Console.ReadLine();
            Thread.Sleep(2000); // pausa na programção por 2s
        }


        static void cadastrolocadoravhs()
        {

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(@"
░█████╗░░█████╗░██████╗░░█████╗░░██████╗████████╗██████╗░░█████╗░
██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔════╝╚══██╔══╝██╔══██╗██╔══██╗
██║░░╚═╝███████║██║░░██║███████║╚█████╗░░░░██║░░░██████╔╝██║░░██║
██║░░██╗██╔══██║██║░░██║██╔══██║░╚═══██╗░░░██║░░░██╔══██╗██║░░██║
╚█████╔╝██║░░██║██████╔╝██║░░██║██████╔╝░░░██║░░░██║░░██║╚█████╔╝
░╚════╝░╚═╝░░╚═╝╚═════╝░╚═╝░░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝░╚════╝░

██╗░░░░░░█████╗░░█████╗░░█████╗░██████╗░░█████╗░██████╗░░█████╗░
██║░░░░░██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔══██╗
██║░░░░░██║░░██║██║░░╚═╝███████║██║░░██║██║░░██║██████╔╝███████║
██║░░░░░██║░░██║██║░░██╗██╔══██║██║░░██║██║░░██║██╔══██╗██╔══██║
███████╗╚█████╔╝╚█████╔╝██║░░██║██████╔╝╚█████╔╝██║░░██║██║░░██║
╚══════╝░╚════╝░░╚════╝░╚═╝░░╚═╝╚═════╝░░╚════╝░╚═╝░░╚═╝╚═╝░░╚═╝");
            Console.WriteLine("Nome Da Locadora");
            string nomelocadora = Console.ReadLine();
            Console.WriteLine("Ano Em Que Foi Fundada");
            string anofundacao = Console.ReadLine();
            Console.WriteLine("Categoria do Lugar");
            string categorialugar = Console.ReadLine();
            Console.WriteLine("CD Livre ou Emprestado?");
            string cdlivreemprestado = Console.ReadLine();
            Console.WriteLine("O Seu Cadastro Foi Encerrado!!");
            string cadastroencerrado = Console.ReadLine();
            Thread.Sleep(2000); // pausa na programção por 2s
        }


        static void cadastromecanica()
        {

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(@"
░█████╗░░█████╗░██████╗░░█████╗░░██████╗████████╗██████╗░░█████╗░  ██████╗░███████╗
██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔════╝╚══██╔══╝██╔══██╗██╔══██╗  ██╔══██╗██╔════╝
██║░░╚═╝███████║██║░░██║███████║╚█████╗░░░░██║░░░██████╔╝██║░░██║  ██║░░██║█████╗░░
██║░░██╗██╔══██║██║░░██║██╔══██║░╚═══██╗░░░██║░░░██╔══██╗██║░░██║  ██║░░██║██╔══╝░░
╚█████╔╝██║░░██║██████╔╝██║░░██║██████╔╝░░░██║░░░██║░░██║╚█████╔╝  ██████╔╝███████╗
░╚════╝░╚═╝░░╚═╝╚═════╝░╚═╝░░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝░╚════╝░  ╚═════╝░╚══════╝

███╗░░░███╗███████╗░█████╗░░█████╗░███╗░░██╗██╗░█████╗░░█████╗░
████╗░████║██╔════╝██╔══██╗██╔══██╗████╗░██║██║██╔══██╗██╔══██╗
██╔████╔██║█████╗░░██║░░╚═╝███████║██╔██╗██║██║██║░░╚═╝███████║
██║╚██╔╝██║██╔══╝░░██║░░██╗██╔══██║██║╚████║██║██║░░██╗██╔══██║
██║░╚═╝░██║███████╗╚█████╔╝██║░░██║██║░╚███║██║╚█████╔╝██║░░██║
╚═╝░░░░░╚═╝╚══════╝░╚════╝░╚═╝░░╚═╝╚═╝░░╚══╝╚═╝░╚════╝░╚═╝░░╚═╝");
            Console.WriteLine("Qual a Ordem De Serviço?");
            string ordemservico = Console.ReadLine();
            Console.WriteLine("Peças Ultilizadas");
            string pecasultilizadas = Console.ReadLine();
            Console.WriteLine("Nome Dos Funcionários");
            string nomefuncionario = Console.ReadLine();
            Console.WriteLine("Histórico de Manutenção");
            string historicomanutencao = Console.ReadLine();
            Console.WriteLine("Valor do Serviço Prestado");
            string valorprestado = Console.ReadLine();
            Console.WriteLine("Data de Agendamento");
            string dataagendamento = Console.ReadLine();
            Console.WriteLine("Nome do Cliente");
            Console.WriteLine("O Seu Cadastro Foi Encerrado!!");
            string cadastroencerrado = Console.ReadLine();
            Thread.Sleep(2000); // pausa na programção por 2s 
        }


        static void cadastrolivros()
        {

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine(@"
░█████╗░░█████╗░██████╗░░█████╗░░██████╗████████╗██████╗░░█████╗░  ██████╗░███████╗
██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔════╝╚══██╔══╝██╔══██╗██╔══██╗  ██╔══██╗██╔════╝
██║░░╚═╝███████║██║░░██║███████║╚█████╗░░░░██║░░░██████╔╝██║░░██║  ██║░░██║█████╗░░
██║░░██╗██╔══██║██║░░██║██╔══██║░╚═══██╗░░░██║░░░██╔══██╗██║░░██║  ██║░░██║██╔══╝░░
╚█████╔╝██║░░██║██████╔╝██║░░██║██████╔╝░░░██║░░░██║░░██║╚█████╔╝  ██████╔╝███████╗
░╚════╝░╚═╝░░╚═╝╚═════╝░╚═╝░░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝░╚════╝░  ╚═════╝░╚══════╝

██╗░░░░░██╗██╗░░░██╗██████╗░░█████╗░░██████╗
██║░░░░░██║██║░░░██║██╔══██╗██╔══██╗██╔════╝
██║░░░░░██║╚██╗░██╔╝██████╔╝██║░░██║╚█████╗░
██║░░░░░██║░╚████╔╝░██╔══██╗██║░░██║░╚═══██╗
███████╗██║░░╚██╔╝░░██║░░██║╚█████╔╝██████╔╝
╚══════╝╚═╝░░░╚═╝░░░╚═╝░░╚═╝░╚════╝░╚═════╝░");
            Console.WriteLine("Qual o Titulo do seu livro?");
            string titulolivro = Console.ReadLine();
            Console.WriteLine("Ano De Lançamento");
            string anolancamento = Console.ReadLine();
            Console.WriteLine("Classificação Do Livro");
            string classificacaolivro = Console.ReadLine();
            Console.WriteLine("QTD de Páginas");
            int qtdpaginas = int.Parse(Console.ReadLine());
            for (int i = 1; i <= qtdpaginas; i++) 
            {
                Console.WriteLine("\n QTD de paginas:");
                int QTDtemporadas = int.Parse(Console.ReadLine());
            }
            Console.WriteLine("Gênero Do Livro");
            string generolivro = Console.ReadLine();
            Console.WriteLine("Nome do Autor Da Obra:");
            string autorobra = Console.ReadLine();
            Console.WriteLine("Editora Da Obra");
            string editoraobra = Console.ReadLine();
            Console.WriteLine("O Seu Cadastro Foi Encerrado!!");
            string cadastroencerrado = Console.ReadLine();
            Thread.Sleep(2000); // pausa na programção por 2s


        }


        static void cadastrorestaurante()
        {


            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine(@"
██████╗░███████╗░██████╗████████╗░█████╗░██╗░░░██╗██████╗░░█████╗░███╗░░██╗████████╗███████╗
██╔══██╗██╔════╝██╔════╝╚══██╔══╝██╔══██╗██║░░░██║██╔══██╗██╔══██╗████╗░██║╚══██╔══╝██╔════╝
██████╔╝█████╗░░╚█████╗░░░░██║░░░███████║██║░░░██║██████╔╝███████║██╔██╗██║░░░██║░░░█████╗░░
██╔══██╗██╔══╝░░░╚═══██╗░░░██║░░░██╔══██║██║░░░██║██╔══██╗██╔══██║██║╚████║░░░██║░░░██╔══╝░░
██║░░██║███████╗██████╔╝░░░██║░░░██║░░██║╚██████╔╝██║░░██║██║░░██║██║░╚███║░░░██║░░░███████╗
╚═╝░░╚═╝╚══════╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝░╚═════╝░╚═╝░░╚═╝╚═╝░░╚═╝╚═╝░░╚══╝░░░╚═╝░░░╚══════╝");
            Console.WriteLine("Nome Do Restaurante:");
            string nomerestaurante = Console.ReadLine();
            Console.WriteLine("Preço Do Peso Do Seu Prato");
            string precoprato = Console.ReadLine();
            Console.WriteLine("Ingredientes Do Prato:");
            string ingredienteprato = Console.ReadLine();
            Console.WriteLine("Descrição Sobre o Restaurante:");
            string descricaorestaurante = Console.ReadLine();
            Console.WriteLine("O Seu Cadastro Foi Encerrado!!");
            string cadastroencerrado = Console.ReadLine();
            Thread.Sleep(2000); // pausa na programção por 2s
        }

        static void cadastrojogos()
        {

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(@"
░█████╗░░█████╗░██████╗░░█████╗░░██████╗████████╗██████╗░░█████╗░  ░░░░░██╗░█████╗░░██████╗░░█████╗░░██████╗
██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔════╝╚══██╔══╝██╔══██╗██╔══██╗  ░░░░░██║██╔══██╗██╔════╝░██╔══██╗██╔════╝
██║░░╚═╝███████║██║░░██║███████║╚█████╗░░░░██║░░░██████╔╝██║░░██║  ░░░░░██║██║░░██║██║░░██╗░██║░░██║╚█████╗░
██║░░██╗██╔══██║██║░░██║██╔══██║░╚═══██╗░░░██║░░░██╔══██╗██║░░██║  ██╗░░██║██║░░██║██║░░╚██╗██║░░██║░╚═══██╗
╚█████╔╝██║░░██║██████╔╝██║░░██║██████╔╝░░░██║░░░██║░░██║╚█████╔╝  ╚█████╔╝╚█████╔╝╚██████╔╝╚█████╔╝██████╔╝
░╚════╝░╚═╝░░╚═╝╚═════╝░╚═╝░░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝░╚════╝░  ░╚════╝░░╚════╝░░╚═════╝░░╚════╝░╚═════╝░");
            Console.WriteLine("Nome Do Seu Jogo");
            string nomejogo = Console.ReadLine();
            Console.WriteLine("Ano do Seu Lançamento");
            string anolancamento = Console.ReadLine();
            Console.WriteLine("Preço da Venda Do Seu Jogo");
            string precojogo = Console.ReadLine();
            Console.WriteLine(" Quem é a Desenvolvedora Do Jogo?:");
            string desenvolvedorajogo = Console.ReadLine();
            Console.WriteLine("Avaliação dos Criticos");
            string avaliacaocritico = Console.ReadLine();
            Console.WriteLine("Classificação:");
            string classificacaojogo = Console.ReadLine();
            Console.WriteLine("Plataforma para uso do jogo:");
            string plataformajogo = Console.ReadLine();
            Console.WriteLine("O Seu Cadastro Foi Encerrado!!");
            string cadastroencerrado = Console.ReadLine();
            Thread.Sleep(2000); // pausa na programção por 2s
        }


        static void cadastromusica()
        {

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine(@"
░█████╗░░█████╗░██████╗░░█████╗░░██████╗████████╗██████╗░░█████╗░
██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔════╝╚══██╔══╝██╔══██╗██╔══██╗
██║░░╚═╝███████║██║░░██║███████║╚█████╗░░░░██║░░░██████╔╝██║░░██║
██║░░██╗██╔══██║██║░░██║██╔══██║░╚═══██╗░░░██║░░░██╔══██╗██║░░██║
╚█████╔╝██║░░██║██████╔╝██║░░██║██████╔╝░░░██║░░░██║░░██║╚█████╔╝
░╚════╝░╚═╝░░╚═╝╚═════╝░╚═╝░░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝░╚════╝░

███╗░░░███╗██╗░░░██╗░██████╗██╗░█████╗░░█████╗░░██████╗
████╗░████║██║░░░██║██╔════╝██║██╔══██╗██╔══██╗██╔════╝
██╔████╔██║██║░░░██║╚█████╗░██║██║░░╚═╝███████║╚█████╗░
██║╚██╔╝██║██║░░░██║░╚═══██╗██║██║░░██╗██╔══██║░╚═══██╗
██║░╚═╝░██║╚██████╔╝██████╔╝██║╚█████╔╝██║░░██║██████╔╝
╚═╝░░░░░╚═╝░╚═════╝░╚═════╝░╚═╝░╚════╝░╚═╝░░╚═╝╚═════╝░");
            Console.WriteLine("Data De Criação Da Música:");
            string datacriacao = Console.ReadLine();
            Console.WriteLine("Nome da Sua Playlist:");
            string nomeplaylist = Console.ReadLine();
            Console.WriteLine("QTD de Músicas");
            int qtdmusicas  = int.Parse(Console.ReadLine());
            for (int i = 1; i <= qtdmusicas; i++) 
            {
                Console.WriteLine("\n QTD de músicas:");
                int QTDtemporadas = int.Parse(Console.ReadLine());
            }
            Console.WriteLine("Artista mais Ouvida:");
            string artistaouvida = Console.ReadLine();
            Console.WriteLine("QTD de Músicas Desse Artista");
            int qtdmusicasdaartista = int.Parse(Console.ReadLine());
            for (int i = 1; i <= qtdmusicas; i++)
            {
                Console.WriteLine("\n QTD de músicas:");
                int QTDtemporadas = int.Parse(Console.ReadLine());
            }
            Console.WriteLine("Sua Playlist Publica ou Privada?");
            string playlistpublicaprivada = Console.ReadLine();
            Console.WriteLine("Duração Total Da Sua Playlist:");
            string duracaoplaylist = Console.ReadLine();
            Console.WriteLine("O Seu Cadastro Foi Encerrado!!");
            string cadastroencerrado = Console.ReadLine();
            Thread.Sleep(2000); // pausa na programção por 2s
        }
         
        static void encerramento()
        {

            Console.WriteLine("O SEU PROGRAMA FOI FINALIZADO!!");
            string progrmafinalizado = Console.ReadLine();
            Thread.Sleep(2000); // pausa na programção por 2s
        }


    }
    
}
