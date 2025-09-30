using System;
using System.IO; //isso vai permitir trabalhar com arquivos
using System.Globalization; // isso vai deixar no formato correto

namespace SimuladorGravitacional
{




    public class TextFileStorage : GravDataStorage //essa classe está herdando a GravDataStorage (a nossa classe abstrata)
    {

        //aqui vai criar um arquivo de texto e salva a configuração inicial do universo
        public override void SaveInitialConfiguration(Universo u, int totalIterations, string filePath)
        {
            using (var sw = new StreamWriter(filePath))
            {
                sw.WriteLine($"{u.Corpos.Count};{totalIterations};{u.Dt.ToString(CultureInfo.InvariantCulture)}");
                foreach (var c in u.Corpos)
                {
                    sw.WriteLine($"{c.Nome};{c.Massa.ToString(CultureInfo.InvariantCulture)};{c.Raio.ToString(CultureInfo.InvariantCulture)};" +
                                 $"{c.Pos.X.ToString(CultureInfo.InvariantCulture)};{c.Pos.Y.ToString(CultureInfo.InvariantCulture)};" +
                                 $"{c.Vel.X.ToString(CultureInfo.InvariantCulture)};{c.Vel.Y.ToString(CultureInfo.InvariantCulture)}");
                }
            }
        }
        //para cada corpo no universo vai criar: nome;massa;raio;posX;posY;velX;velY






        //essa parte é meio complicada(esse trabalho todo é complicado), mas basicamente está criando um arquivo para cada iteração
        //aqui ele pega o caminho do arquivo, cria um novo nome para o arquivo com a iteração e salva o estado atual do universo
        public override void SaveIterationState(Universo u, int iteration, int totalIterations, string filePath)
        {
            var path = Path.GetDirectoryName(filePath) ?? ".";
            var baseName = Path.GetFileNameWithoutExtension(filePath);
            var ext = Path.GetExtension(filePath);
            var outFile = Path.Combine(path, $"{baseName}.iter{iteration}{ext}");

            using (var sw = new StreamWriter(outFile))
            {
                // escreve totalIterations no header
                sw.WriteLine($"{u.Corpos.Count};{totalIterations};{u.Dt.ToString(CultureInfo.InvariantCulture)}");
                foreach (var c in u.Corpos)
                {
                    sw.WriteLine($"{c.Nome};{c.Massa.ToString(CultureInfo.InvariantCulture)};{c.Raio.ToString(CultureInfo.InvariantCulture)};" +
                                 $"{c.Pos.X.ToString(CultureInfo.InvariantCulture)};{c.Pos.Y.ToString(CultureInfo.InvariantCulture)};" +
                                 $"{c.Vel.X.ToString(CultureInfo.InvariantCulture)};{c.Vel.Y.ToString(CultureInfo.InvariantCulture)}");
                }
            }
        }





        //esse metodo lê de volta o arquivo de texto e recria o universo
        public override Universo LoadConfiguration(string filePath, out int totalIterations, out double dt)
        {
            var lines = File.ReadAllLines(filePath);
            if (lines.Length == 0) throw new InvalidDataException("Arquivo vazio");


            //lê todas as linhas do arquivo, verifica se tá vazio e pega a primeira linha e separa por ;
            var header = lines[0].Split(';');
            if (header.Length < 3) throw new InvalidDataException("Header inválido. Esperado: <nCorpos>;<qtdIteracoes>;<dt>");

            if (!int.TryParse(header[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int n))
                throw new InvalidDataException("Número de corpos inválido no header.");

            if (!int.TryParse(header[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out totalIterations))
                throw new InvalidDataException("Quantidade de iterações inválida no header.");

            if (!double.TryParse(header[2], NumberStyles.Float, CultureInfo.InvariantCulture, out dt))
                throw new InvalidDataException("dt inválido no header.");

            var u = new Universo(dt); //criando um novo universo 
            for (int i = 1; i <= n && i < lines.Length; i++)
            {
                var parts = lines[i].Split(';');
                if (parts.Length < 7) continue;

                string nome = parts[0];
                if (!double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out double massa)) continue;
                if (!double.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out double raio)) continue;
                if (!double.TryParse(parts[3], NumberStyles.Float, CultureInfo.InvariantCulture, out double posX)) continue;
                if (!double.TryParse(parts[4], NumberStyles.Float, CultureInfo.InvariantCulture, out double posY)) continue;
                if (!double.TryParse(parts[5], NumberStyles.Float, CultureInfo.InvariantCulture, out double velX)) continue;
                if (!double.TryParse(parts[6], NumberStyles.Float, CultureInfo.InvariantCulture, out double velY)) continue;

                // reconstrói densidade a partir do raio
                double dens = massa / ((4.0 / 3.0) * Math.PI * Math.Pow(raio, 3)); //a densidade é recalculada a partir da massa e do raio
                var c = new Corpo(nome, massa, dens, posX, posY, velX, velY); //lÊ cada linha seguinte, converte os valores e cria um novo corpo
                u.AddCorpo(c);
            }
            return u;
        }
    }
}
