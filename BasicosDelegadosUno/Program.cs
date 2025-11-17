using System;

namespace Coding.Exercise
{
    public class Exercise
    {
        public delegate bool ValidarNumero(int x);
        static bool MayorACero(int x)
        {
            if (x > 0)
            {
                return true;
            } else
            {
                return false;
            }
        }

        public static void Main()
        {
            ValidarNumero validate = MayorACero;

            Console.WriteLine(validate(-2));
            Console.WriteLine(validate(2));
        }

    }
}
