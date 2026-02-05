using System;

namespace POOUnidad1
{
    class Estudiante
    {
        private string nombre;
        private int matricula;

        public Estudiante(string nombre, int matricula)
        {
            this.nombre = nombre;
            this.matricula = matricula;
        }

        public void MostrarInformacion()
        {
            Console.WriteLine("Nombre: " + nombre);
            Console.WriteLine("Matrícula: " + matricula);
        }
    }
}
