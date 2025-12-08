// ========================================
// 🎯 TESTE TÉCNICO - INSTRUÇÕES
// ========================================
//
// Você precisa implementar um sistema de jogo de roleta.
//
// PASSOS:
// 1. Criar pastas Models e Services
// 2. Criar as classes necessárias
// 3. Implementar a lógica do jogo
// 4. Substituir este código pelo código do jogo
//
// DICA: Leia o arquivo teste-backend-csharp.md para ver
// todos os detalhes do desafio!
//
// ========================================

// See https://aka.ms/new-console-template for more information

using RouletteGame.Models;
using RouletteGame.Services;

Console.WriteLine("=== JOGO DE ROLETA - APOSTAS MÚLTIPLAS ===\n");

var services = new RouletteService();
var bets =new List<Bet>
{
    new Bet { type = BetType.Even, Amount = 50 },
    new Bet { type = BetType.Column,valor="1-12" , Amount = 30 },
    new Bet { type = BetType.numero, valor = "17", Amount = 20 }
};

var aposta = new Bet { type = BetType.numero, valor = "17", Amount = 20 };

var result = services.Spin();
Console.WriteLine($"{result}");

var teste = services.Payout(aposta, result);


Console.WriteLine(teste);
