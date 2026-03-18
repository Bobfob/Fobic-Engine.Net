using static Fobic_Engine.Net.FobicConfigContext;

namespace Fobic_Engine.Net;

internal class Program
{
    static void Main()
    {
        FobicEngine engine = new(WinWidth, WinHeight, "Hello, SFML");
        engine.Run();
    }
}
