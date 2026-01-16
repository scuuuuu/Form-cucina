using System.Threading;

namespace Form_cucina
{
    public static class Cucina
    {        
        public static SemaphoreSlim PianoCottura = new SemaphoreSlim(1, 1);
        public static int OrdineAccesso = 0;
    }
}
