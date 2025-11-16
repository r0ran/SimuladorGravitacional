using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SimuladorGravitacional
{
    public partial class Form1 : Form
    {
        private Universo universo;
        private double escala = 1e-9;
        private int totalIter = 0;
        private int iterAtual = 0;

        private readonly object simLock = new object();
        private GravDataStorage storage = new TextFileStorage();
        private string lastSavePath = null;
        private bool autoSaveIterations = false;
        private int saveFrequency = 100;

        public Form1()
        {
            InitializeComponent();
            InicializarUniverso();
        }
        //teste_1
        private void InicializarUniverso()
        {
            universo = Universo.SistemaSolar(
            nPlanetas: 6,
            width: 1e12,
            height: 1e12,
            dt: 60 * 60 * 24

            /* universo = Universo.CreateRandom(
            n: 10,
            width: 1e11,
            height: 1e11,
            dt: 60 * 60 * 24,
            massMin: 1e22,
            massMax: 1e25,
            rhoMin: 1000,
            rhoMax: 8000 */
        );

            totalIter = 1000000;
            iterAtual = 0;
        }

        private void BtnSaveInit_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog { Filter = "Texto (*.txt)|*.txt", FileName = "universe.txt" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    lock (simLock)
                    {
                        storage.SaveInitialConfiguration(universo, totalIter, sfd.FileName);
                    }
                    lastSavePath = sfd.FileName;
                    MessageBox.Show("Configuração inicial salva.");
                }
            }
        }

        private void BtnSaveIter_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(lastSavePath))
            {
                using (var sfd = new SaveFileDialog { Filter = "Texto (*.txt)|*.txt", FileName = "universe.txt" })
                {
                    if (sfd.ShowDialog() != DialogResult.OK) return;
                    lastSavePath = sfd.FileName;
                }
            }

            lock (simLock)
            {
                storage.SaveIterationState(universo, iterAtual, totalIter, lastSavePath);
            }
            MessageBox.Show($"Estado da iteração {iterAtual} salvo.");
        }

        private void BtnLoad_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog { Filter = "Texto (*.txt)|*.txt" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    var u = storage.LoadConfiguration(ofd.FileName, out int total, out double dt);
                    lock (simLock)
                    {
                        universo = u;
                        totalIter = total;
                        iterAtual = 0;
                        universo.Dt = dt;
                    }
                    lastSavePath = ofd.FileName;
                    panelSimulacao.Invalidate();
                    MessageBox.Show("Configuração carregada.");
                }
            }
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            timerSimulacao.Start();
        }

        private void btnParar_Click(object sender, EventArgs e)
        {
            timerSimulacao.Stop();
        }

        private async void timerSimulacao_Tick(object sender, EventArgs e)
        {
            await Task.Run(() =>
            {
                lock (simLock)
                {
                    if (iterAtual < totalIter)
                    {
                        universo.Step();
                        iterAtual++;

                        if (autoSaveIterations && !string.IsNullOrEmpty(lastSavePath) &&
                            iterAtual % saveFrequency == 0)
                        {
                            storage.SaveIterationState(universo, iterAtual, totalIter, lastSavePath);
                        }
                    }
                }
            });

            panelSimulacao.Invalidate();

            if (iterAtual >= totalIter) timerSimulacao.Stop();
        }

        private void panelSimulacao_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Color.Black);

            int cx = panelSimulacao.Width / 2;
            int cy = panelSimulacao.Height / 2;

            lock (simLock)
            {
                foreach (var corpo in universo.Corpos)
                {
                    int x = cx + (int)(corpo.Pos.X * escala);
                    int y = cy - (int)(corpo.Pos.Y * escala);
                    int raioTela = (int)Math.Max(2, corpo.Raio * escala * 10);

                    g.FillEllipse(Brushes.White, x - raioTela, y - raioTela, raioTela * 2, raioTela * 2);
                }
            }
        }
    }
}
