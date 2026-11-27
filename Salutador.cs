using System;
using System.Collections.Generic;
using System.Text;

namespace PracticaGit_Celeste_Recalde
{
    internal class Salutador
    {
        public void Saluda(Persona p)
        {
            Console.WriteLine($"Hola, {p.Nom}!");
        }
    }
}

