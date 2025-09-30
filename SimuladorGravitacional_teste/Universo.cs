using System;
using System.Collections.Generic; // usado pra lista

namespace SimuladorGravitacional
{
    public class Universo
    {
        //lista de corpos no universo
        public List<Corpo> Corpos { get; } = new List<Corpo>();
        
        public static readonly double G = 6.67430e-11; //a constante gravitacional
        public double Dt { get; set; } //o tempo da simulação 

        private static readonly Random rng = new Random(); //gerador de números aleatórios

        //construtor
        public Universo(double dt)
        {
            Dt = dt;
        }


        public void AddCorpo(Corpo c) => Corpos.Add(c); //adiciona um corpo à lista de corpos


        public void Step() //método q avança a simulação um passo no tempo
        {
            int n = Corpos.Count;
            Vector2D[] acc = new Vector2D[n];
            for (int i = 0; i < n; i++) acc[i] = new Vector2D(0, 0);

            for (int i = 0; i < n; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    var a = Corpos[i];
                    var b = Corpos[j];
                    var rvec = b.Pos - a.Pos;
                    double distSqr = rvec.LengthSquared();
                    double dist = Math.Sqrt(distSqr);
                    if (dist < 1e-12)
                    {
                        double ang = 2 * Math.PI * rng.NextDouble();
                        rvec = new Vector2D(Math.Cos(ang), Math.Sin(ang));
                        dist = 1e-6;
                        distSqr = dist * dist;
                    }

                    double forceMagnitude = G * a.Massa * b.Massa / distSqr;
                    var dir = rvec / dist;
                    var forceOnA = dir * forceMagnitude;

                    acc[i] = acc[i] + (forceOnA / a.Massa);
                    acc[j] = acc[j] - (forceOnA / b.Massa);
                }
            }

            for (int i = 0; i < n; i++)
            {
                Corpos[i].Vel = Corpos[i].Vel + acc[i] * Dt;
                Corpos[i].Pos = Corpos[i].Pos + Corpos[i].Vel * Dt;
            }

            ResolveCollisions();
        }


        private void ResolveCollisions() //aqui detecta e resolve colisões entre corpos
        {
            int n = Corpos.Count;
            for (int i = 0; i < n; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    var A = Corpos[i];
                    var B = Corpos[j];
                    var delta = A.Pos - B.Pos;
                    double dist = delta.Length();
                    double minDist = A.Raio + B.Raio;

                    if (dist < minDist && dist > 1e-12)
                    {
                        double overlap = (minDist - dist);
                        var normal = delta / dist;
                        double totalMass = A.Massa + B.Massa;
                        A.Pos = A.Pos + normal * (overlap * (B.Massa / totalMass));
                        B.Pos = B.Pos - normal * (overlap * (A.Massa / totalMass));

                        var relVel = A.Vel - B.Vel;
                        double velAlong = Vector2D.Dot(relVel, normal);
                        if (velAlong > 0) continue;

                        double e = 1.0;
                        double impulseScalar = -(1 + e) * velAlong / (1.0 / A.Massa + 1.0 / B.Massa);
                        var impulse = normal * impulseScalar;
                        A.Vel = A.Vel + impulse / A.Massa;
                        B.Vel = B.Vel - impulse / B.Massa;
                    }
                    else if (dist <= 1e-12)
                    {
                        double sep = (A.Raio + B.Raio + 1e-6) / 2.0;
                        double ang = 2 * Math.PI * rng.NextDouble();
                        var shift = new Vector2D(Math.Cos(ang), Math.Sin(ang)) * sep;
                        A.Pos = A.Pos + shift;
                        B.Pos = B.Pos - shift;
                    }
                }
            }
        }


        //método que cria um universo com corpos posicionados aleatoriamente
        //cada corpo recebe massa e densidade dentro de limites definidos
        public static Universo CreateRandom(int n, double width, double height, double dt,
                                           double massMin, double massMax, double rhoMin, double rhoMax, int maxAttemptsPerBody = 500)
        {
            var u = new Universo(dt);
            var r = new Random();
            for (int i = 0; i < n; i++)
            {
                bool placed = false;
                for (int attempt = 0; attempt < maxAttemptsPerBody && !placed; attempt++)
                {
                    double massa = massMin + (massMax - massMin) * r.NextDouble();
                    double dens = rhoMin + (rhoMax - rhoMin) * r.NextDouble();
                    double x = (r.NextDouble() - 0.5) * width;
                    double y = (r.NextDouble() - 0.5) * height;
                    var candidate = new Corpo($"C{i}", massa, dens, x, y, 0, 0);
                    double raio = candidate.Raio;
                    bool ok = true;
                    foreach (var exist in u.Corpos)
                    {
                        double minDist = raio + exist.Raio;
                        if ((exist.Pos - candidate.Pos).Length() < minDist) { ok = false; break; }
                    }
                    if (ok) { u.AddCorpo(candidate); placed = true; }
                }
                if (!placed)
                {
                    double massa = massMin + (massMax - massMin) * r.NextDouble();
                    double dens = rhoMin + (rhoMax - rhoMin) * r.NextDouble();
                    double x = (r.NextDouble() - 0.5) * width;
                    double y = (r.NextDouble() - 0.5) * height;
                    u.AddCorpo(new Corpo($"C{i}", massa, dens, x, y, 0, 0));
                }
            }
            return u; // retorna o universo pronto
        }

        public static Universo SistemaSolar( //constrói um universo parecido com o Sistema Solar
            int nPlanetas,
            double width,
            double height,
            double dt,
            double massSol = 1.989e30,   // massa do Sol em kg
            double massMin = 1e23,       // massa mínima de planeta
            double massMax = 1e26,       // massa máxima de planeta
            double rhoMin = 3000,        // densidade mínima
            double rhoMax = 6000         // densidade máxima
            )
            {
                var rnd = new Random();
                var u = new Universo(dt);

                var sol = new Corpo("Sol", massSol, 1400, 0, 0, 0, 0);
                u.AddCorpo(sol);

                for (int i = 0; i < nPlanetas; i++)
                {
                    // distância radial do planeta (entre 5e10 e width/2)
                    double r = 5e10 + rnd.NextDouble() * (width / 2 - 5e10);

                    // posição inicial (ao longo do eixo X, pode variar o ângulo)
                    double ang = rnd.NextDouble() * 2 * Math.PI;
                    double posX = r * Math.Cos(ang);
                    double posY = r * Math.Sin(ang);

                    // massa e densidade
                    double massa = massMin + rnd.NextDouble() * (massMax - massMin);
                    double dens = rhoMin + rnd.NextDouble() * (rhoMax - rhoMin);

                    // velocidade orbital aproximada
                    double v = Math.Sqrt(G * massSol / r);

                    // vetor de velocidade perpendicular ao raio (é da órbita)
                    double velX = -v * Math.Sin(ang);
                    double velY = v * Math.Cos(ang);

                    var planeta = new Corpo($"Planeta{i}", massa, dens, posX, posY, velX, velY);
                    u.AddCorpo(planeta);
                }

                return u;
            }

    }
}
