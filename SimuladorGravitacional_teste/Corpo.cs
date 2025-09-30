using System;

namespace SimuladorGravitacional
{
    public class Corpo
    {
        public string Nome { get; set; }
        public double Massa { get; set; } // kg

        private double densidade; // kg/m^3
        public double Densidade
        {
            get => densidade;
            set
            {
                double min = 1.0;
                double max = 1e12;
                if (double.IsNaN(value) || value <= 0) throw new ArgumentException("Densidade deve ser > 0");
                densidade = Math.Max(min, Math.Min(max, value));
            }
        }

        public Vector2D Pos { get; set; } // metros (X,Y)
        public Vector2D Vel { get; set; } // m/s (X,Y)

        // Raio calculado a partir de massa e densidade assumindo esfera 
        public double Raio => ComputeRadiusFromMassDensity(Massa, Densidade);

        public Corpo(string nome, double massa, double densidade, double posX, double posY, double velX = 0, double velY = 0)
        {
            Nome = nome;
            Massa = massa;
            Densidade = densidade;
            Pos = new Vector2D(posX, posY);
            Vel = new Vector2D(velX, velY);
        }

        public static double ComputeRadiusFromMassDensity(double massa, double densidade)
        {
            if (densidade <= 0) throw new ArgumentException("Densidade > 0 necessária");
            double volume = massa / densidade;
            double r = Math.Pow((3.0 * volume) / (4.0 * Math.PI), 1.0 / 3.0);
            return r;
        }
    }
}
