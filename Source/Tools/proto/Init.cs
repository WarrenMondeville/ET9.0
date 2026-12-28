using System;

namespace Lemon
{
    internal static class Init
    {
        private static int Main(string[] args)
        {
            try
            {
                Proto2CS.Export();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }
            Console.WriteLine("proto2cs ok!");
            return 1;
        }
    }
}