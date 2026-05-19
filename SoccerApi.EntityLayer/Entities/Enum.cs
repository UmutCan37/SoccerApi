using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoccerApi.EntityLayer.Entities
{
    public class Enum
    {
        public enum MatchStatus
        {
            NotStarted = 0,
            InProgress = 1,
            Completed = 2
        }

        public enum EventType
        {
            Goal = 0,
            YellowCard = 1,
            RedCard = 2,
            Substitution = 3
        }
    }
}
