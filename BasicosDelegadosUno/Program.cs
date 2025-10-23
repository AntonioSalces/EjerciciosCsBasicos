using System;

namespace Coding.Exercise
{
    public class Exercise
    {
        public delegate bool ValidarNumero(int x);
        //Crear método para la validación 'Mayor a Cero'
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
            //Crear instacia del delegado con el nombre validate

            //Se imprime en consola el resultado
            Console.WriteLine(validate(-2));
            Console.WriteLine(validate(2));
        }

    }
}
