using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HerniMise.Subsystems
{
    public class CharacterSystem
    {
        public bool InitNPCs(int count)
        {
            Console.WriteLine($"[Postavy] Inicializuji {count} NPC postav.");
            return true;
        }
    }
}
