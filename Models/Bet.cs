using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RouletteGame.Models
{
    public enum BetType {numero, Even, Odd, Column}

    public class Bet
    {
        public string valor {get; set;}
        public BetType type {get; set;}

        public decimal Amount {get; set;}
    }

    public class Result
    {
        public int Numero {get;set;}
    }
}