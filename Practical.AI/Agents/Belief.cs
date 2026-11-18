using System;
using System.Text;
using System.Collections.Generic;
using System.Text;

namespace Practical.AI.Agents
{
    public class Belief
    {
        public dynamic Predicate;
        public eTypesBelief Name { get; set; }

        // ------------------------------------------------

        public Belief(eTypesBelief name, dynamic predicate)
        {
            Name = name;
            Predicate = predicate;
        }

        // ------------------------------------------------

        public override string ToString()
        {
            var cr = Environment.NewLine;
<<<<<<< HEAD
            var retVal = new StringBuilder();
            var coord = Predicate as List<Tuple<int, int>>;
=======
            var result = new StringBuilder();
            var path = Predicate as List<Tuple<int, int>>;
>>>>>>> Interfaces

            foreach(var cell in path)
            {
<<<<<<< HEAD
                retVal.Append($"{Name} ({c.Item1},{c.Item2}){cr}");
            }
            
            return retVal.ToString();
=======
                result.Append($"{Name} ({cell.Item1},{cell.Item2}){cr}");
            }
            
            return result.ToString();
>>>>>>> Interfaces
        }
    }
}
