using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RouletteGame.Models;

namespace RouletteGame.Services
{
    public class Roleta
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

            switch (bet.type)
            {
                case BetType.numero:
                    if(int.Parse(bet.valor) == result.Numero)
                    {
                        return bet.Amount * 36;
                    }
                    break;
                case BetType.Even:
                    if(result.Numero % 2 == 0 && result.Numero != 0)
                    {
                        return bet.Amount*2;
                    }
                    break;
                case BetType.Odd:
                    if(result.Numero % 3 == 0 && result.Numero != 0)
                    {
                        return bet.Amount*2;
                    }
                    break;
                case BetType.Column:
                    if(result.Numero >=1 && result.Numero <= 12)
                    {
                        return bet.Amount*3;
                    }if(result.Numero >=13 && result.Numero <= 24){
                        return bet.Amount*3;
                    }if(result.Numero >=25 && result.Numero <= 36)
                    {
                        return bet.Amount*3;
                    }
                    break;
            }
        return result.Numero;
        }
    }
}