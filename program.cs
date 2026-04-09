]/* * APLICAÇÃO DAS HEURÍSTICAS DE NIELSEN (Lista I - IHCux):
 * * 1. Visibilidade do Status do Sistema (Heurística #1): 
 * Implementada através de cabeçalhos informativos em cada etapa do console, 
 * utilizando o padrão "[Passo X de 3]" para indicar o progresso atual do usuário.
 * * 2. Controle e Liberdade do Usuário (Heurística #3): 
 * Aplicada permitindo que o usuário digite "voltar" para retornar à etapa anterior 
 * ou "cancelar" para encerrar o processo a qualquer momento, evitando a sensação 
 * de estar "preso" no fluxo[cite: 30, 39].
 * * 3. Ajuda aos usuários a reconhecerem, diagnosticarem e recuperarem-se de erros (Heurística #9): 
 * Implementada com mensagens de erro específicas que explicam o problema (ex: código inválido) 
 * e sugerem a solução correta (ex: "Nossos códigos vão de 1 a 10"), em vez de apenas 
 * fechar o programa.
 */
    using System;

namespace IhcuxLista01
{
    class Program
    {
        static void Main(string[] args)
        {
            int etapa = 1;
            int codigoProduto = 0;
            int quantidade = 0;
            bool pedidoFinalizado = false;

            Console.WriteLine("=== SISTEMA DA CANTINA - UNIVERSIDADE UNA ===");
            Console.WriteLine("Dicas: Digite 'voltar' para a etapa anterior ou 'cancelar' para sair.\n");

            while (!pedidoFinalizado)
            {
                switch (etapa)
                {
                    case 1: // Heurística #1: [Passo 1 de 3]
                        Console.WriteLine("--------------------------------------------------");
                        Console.WriteLine("[Passo 1 de 3] Seleção de Item");
                        Console.Write("Digite o código do produto (1 a 10): ");
                        string input1 = Console.ReadLine()?.ToLower();

                        if (input1 == "cancelar") return;

                        if (int.TryParse(input1, out codigoProduto))
                        {
                            if (codigoProduto >= 1 && codigoProduto <= 10)
                            {
                                etapa = 2; // Avança
                            }
                            else
                            {
                                // Heurística #9: Erro específico e construtivo
                                Console.WriteLine($"\nERRO: Código {codigoProduto} não encontrado. Nossos códigos vão de 1 a 10. Tente novamente.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("\nERRO: Por favor, digite um número válido ou os comandos permitidos.");
                        }
                        break;

                    case 2: // Heurística #1: [Passo 2 de 3]
                        Console.WriteLine("--------------------------------------------------");
                        Console.WriteLine("[Passo 2 de 3] Quantidade");
                        Console.Write("Digite a quantidade desejada (ou 'voltar'): ");
                        string input2 = Console.ReadLine()?.ToLower();

                        if (input2 == "cancelar") return;
                        // Heurística #3: Controle e Liberdade
                        if (input2 == "voltar")
                        {
                            etapa = 1;
                            break;
                        }

                        if (int.TryParse(input2, out quantidade) && quantidade > 0)
                        {
                            etapa = 3;
                        }
                        else
                        {
                            Console.WriteLine("\nERRO: Quantidade inválida. Digite um número maior que zero.");
                        }
                        break;

                    case 3: // Heurística #1: [Passo 3 de 3]
                        Console.WriteLine("--------------------------------------------------");
                        Console.WriteLine("[Passo 3 de 3] Confirmação");
                        Console.WriteLine($"Resumo: Produto {codigoProduto} | Quantidade: {quantidade}");
                        Console.Write("Confirmar pedido? (sim/voltar/cancelar): ");
                        string confirma = Console.ReadLine()?.ToLower();

                        if (confirma == "sim")
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("\nPedido realizado com sucesso! Bom apetite.");
                            Console.ResetColor();
                            pedidoFinalizado = true;
                        }
                        else if (confirma == "voltar") // Heurística #3
                        {
                            etapa = 2;
                        }
                        else if (confirma == "cancelar")
                        {
                            Console.WriteLine("\nPedido cancelado.");
                            return;
                        }
                        break;
                }
            }
        }
    }
}
