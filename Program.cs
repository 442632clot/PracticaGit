namespace PracticaGit_Celeste_Recalde
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Persona persona = new Persona("Celeste", 30);
            Salutador salutador = new Salutador();

            salutador.Saluda(persona);
        }
    }
}
