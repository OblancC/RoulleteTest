using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RouletteGame.Models;

namespace RouletteGame.Services
{
    public class RouletteService
    {
        private readonly Random _random = new Random();
        public Result Spin()
        {
            int number = _random.Next(0,37);

            return new Result {Numero = number};
        }

        public decimal Payout(Bet bet, Result result)
        {
            if(result.Numero == 0 && bet.type != BetType.numero) return 0;

            if (!int.TryParse(bet.valor, out int valorApostadoNumerico))
            {
                return 0; 
            }

            switch (bet.type)
            {
                case BetType.numero:
                    if(valorApostadoNumerico == result.Numero)
                    {
                        return bet.Amount * 36;
                    }
                    break;
                case BetType.Even:
                    if(result.Numero % 2 == 0)
                    {
                        return bet.Amount*2;
                    }
                    break;
                case BetType.Odd:
                    if(result.Numero % 2 != 0)
                    {
                        return bet.Amount*2;
                    }
                    break;
                case BetType.Column:
                    bool venceuDuzia = false;

                    if (valorApostadoNumerico == 1 && result.Numero >= 1 && result.Numero <= 12)
                        venceuDuzia = true;
                    else if (valorApostadoNumerico == 2 && result.Numero >= 13 && result.Numero <= 24)
                        venceuDuzia = true;
                    else if (valorApostadoNumerico == 3 && result.Numero >= 25 && result.Numero <= 36)
                        venceuDuzia = true;

                    if (venceuDuzia)
                    {
                        return bet.Amount * 3; 
                    }
                    break;
            }
        return 0;
        }
    }
}