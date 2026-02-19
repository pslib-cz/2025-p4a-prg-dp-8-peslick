using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HerniMise.Subsystems
{
    public class MiseFacade
    {
        private readonly MapLoader _mapa = new();
        private readonly CharacterSystem _postavy = new();
        private readonly AudioEngine _audio = new();

        public void SpustitMisi(string nazevMapy)
        {
            Console.WriteLine($"--- PŘÍPRAVA MISE: {nazevMapy} ---");

            _mapa.LoadTheWorld(nazevMapy + ".dat");

            bool postavyNacteny = _postavy.InitNPCs(20);

            if (postavyNacteny)
            {
                _audio.PlaySfx("Intro_Theme", 0.8f);
                Console.WriteLine("--- MISE ÚSPĚŠNĚ SPUŠTĚNA ---\n");
            }
        }
    }
}