namespace PracticaGit_Celeste_Recalde
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Persona persona = new Persona("Viviana");
            Salutador salutador = new Salutador();

            salutador.Saluda(persona);
        }
    }
}
