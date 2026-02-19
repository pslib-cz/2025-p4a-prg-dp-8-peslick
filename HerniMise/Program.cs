using HerniMise;
using HerniMise.Subsystems;

MiseFacade hra = new MiseFacade();
hra.SpustitMisi("Pevnost_Smrti");

Console.WriteLine("Expert mód: Pouštím jen zvukový efekt...");
AudioEngine samostatneAudio = new AudioEngine();
samostatneAudio.PlaySfx("Exploze", 1.0f);

Console.ReadLine();