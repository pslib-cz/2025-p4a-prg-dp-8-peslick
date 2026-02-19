using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HerniMise.Subsystems
{
    public class AudioEngine
    {
        public void PlaySfx(string effect, float vol) => Console.WriteLine($"[Audio] Hraji: {effect} (Hlasitost: {vol})");
    }
}
