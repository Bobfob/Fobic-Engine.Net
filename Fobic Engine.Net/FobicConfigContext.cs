namespace Fobic_Engine.Net
{
    internal class FobicConfigContext
    {
        public static uint MaxFPS = 60;

        public static uint WinWidth = 1280;
        public static uint WinHeight = 720;
        public static double WinAspect = (double)WinWidth / WinHeight;

        public static double MouseSens = 0.003;

        public static double FOV = 90.0;
        public static double NearZ = 0.1;
        public static double FarZ = 1000;
    }
}
