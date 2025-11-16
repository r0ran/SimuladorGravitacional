using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;
using System.Text;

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

        private string connectionString = "Host=ep-morning-truth-ah47ojni-pooler.c-3.us-east-1.aws.neon.tech;Database=neondb;Username=neondb_owner;Password=npg_Ya7NPMuvG3kn;SSL Mode=Require;";

        public Form1()
        {
            InitializeComponent();
            InicializarUniverso();
            TestarConexao();
            AtualizarStatus();
        }
        //teste_1
        private void InicializarUniverso()
        {
            universo = Universo.SistemaSolar(
                nPlanetas: 6,
                width: 1e12,
                height: 1e12,
                dt: 60 * 60 * 24
            );

            totalIter = 1000000;
            iterAtual = 0;
        }

        private void AtualizarStatus()
        {
            if (lblStatus.InvokeRequired)
            {
                lblStatus.Invoke(new Action(AtualizarStatus));
                return;
            }
            lblStatus.Text = $"Iteração: {iterAtual}/{totalIter} | Corpos: {universo.Corpos.Count}";
        }

        #region Salvamento em Arquivo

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
                    AtualizarStatus();
                    MessageBox.Show("Configuração carregada.");
                }
            }
        }

        #endregion

        #region Controles da Simulação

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
            AtualizarStatus();

            if (iterAtual >= totalIter) timerSimulacao.Stop();
        }

        #endregion

        #region Renderização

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

        #endregion

        #region Banco de Dados Neon

        private void TestarConexao()
        {
            try
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();
                    Console.WriteLine("✅ Conexão com Neon estabelecida!");

                    CriarTabelaSimulacoes(conn);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Erro na conexão: {ex.Message}", "Erro BD");
            }
        }

        private void CriarTabelaSimulacoes(NpgsqlConnection connection)
        {
            try
            {
                string createTableSql = @"
                    CREATE TABLE IF NOT EXISTS simulacoes (
                        id SERIAL PRIMARY KEY,
                        nome VARCHAR(200) NOT NULL,
                        data_criacao TIMESTAMP DEFAULT NOW(),
                        iteracoes INTEGER NOT NULL,
                        total_iteracoes INTEGER NOT NULL,
                        quantidade_corpos INTEGER NOT NULL,
                        dt DOUBLE PRECISION NOT NULL,
                        dados_corpos TEXT NOT NULL
                    )";

                using var cmd = new NpgsqlCommand(createTableSql, connection);
                cmd.ExecuteNonQuery();

                Console.WriteLine("✅ Tabela 'simulacoes' verificada!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Erro ao criar tabela: {ex.Message}", "Erro Tabela");
            }
        }

        private void BtnSalvarNoBanco_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();

                    string dadosCorpos = SerializarCorpos();

                    string insertSql = @"
                        INSERT INTO simulacoes 
                        (nome, iteracoes, total_iteracoes, quantidade_corpos, dt, dados_corpos) 
                        VALUES (@nome, @iteracoes, @total, @corpos, @dt, @dados)
                        RETURNING id";

                    using var cmd = new NpgsqlCommand(insertSql, conn);
                    cmd.Parameters.AddWithValue("@nome", $"Simulação_{DateTime.Now:yyyyMMdd_HHmmss}");
                    cmd.Parameters.AddWithValue("@iteracoes", iterAtual);
                    cmd.Parameters.AddWithValue("@total", totalIter);
                    cmd.Parameters.AddWithValue("@corpos", universo.Corpos.Count);
                    cmd.Parameters.AddWithValue("@dt", universo.Dt);
                    cmd.Parameters.AddWithValue("@dados", dadosCorpos);

                    var idSalvo = cmd.ExecuteScalar();

                    MessageBox.Show($"✅ Simulação salva no banco!\nID: {idSalvo}\nIteração: {iterAtual}\nCorpos: {universo.Corpos.Count}",
                                  "Salvar BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Erro ao salvar: {ex.Message}", "Erro BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCarregarDoBanco_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();

                    string listSql = "SELECT id, nome, data_criacao, iteracoes, quantidade_corpos FROM simulacoes ORDER BY data_criacao DESC LIMIT 10";
                    using var listCmd = new NpgsqlCommand(listSql, conn);
                    using var reader = listCmd.ExecuteReader();

                    var simulacoes = new System.Collections.Generic.List<string>();
                    var ids = new System.Collections.Generic.List<int>();

                    while (reader.Read())
                    {
                        int id = reader.GetInt32(0);
                        string nome = reader.GetString(1);
                        DateTime data = reader.GetDateTime(2);
                        int iter = reader.GetInt32(3);
                        int corpos = reader.GetInt32(4);

                        ids.Add(id);
                        simulacoes.Add($"ID {id}: {nome} | {data:dd/MM/yy HH:mm} | Iter: {iter} | Corpos: {corpos}");
                    }

                    reader.Close();

                    if (simulacoes.Count == 0)
                    {
                        MessageBox.Show("Nenhuma simulação encontrada no banco.", "Carregar BD");
                        return;
                    }

                    var form = new Form
                    {
                        Text = "Selecione uma Simulação",
                        Width = 600,
                        Height = 400,
                        StartPosition = FormStartPosition.CenterParent
                    };

                    var listBox = new ListBox
                    {
                        Dock = DockStyle.Fill,
                        DataSource = simulacoes
                    };

                    var btnCarregar = new Button
                    {
                        Text = "Carregar Selecionada",
                        Dock = DockStyle.Bottom,
                        Height = 40
                    };

                    btnCarregar.Click += (s, args) =>
                    {
                        if (listBox.SelectedIndex >= 0)
                        {
                            int selectedId = ids[listBox.SelectedIndex];
                            CarregarSimulacaoDoBanco(selectedId);
                            form.Close();
                        }
                    };

                    form.Controls.Add(listBox);
                    form.Controls.Add(btnCarregar);
                    form.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Erro: {ex.Message}", "Erro BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CarregarSimulacaoDoBanco(int id)
        {
            try
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();

                    string selectSql = "SELECT * FROM simulacoes WHERE id = @id";
                    using var cmd = new NpgsqlCommand(selectSql, conn);
                    cmd.Parameters.AddWithValue("@id", id);

                    using var reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        int iter = reader.GetInt32(3);
                        int total = reader.GetInt32(4);
                        double dt = reader.GetDouble(6);
                        string dadosCorpos = reader.GetString(7);

                        var novosCorpos = DeserializarCorpos(dadosCorpos);

                        lock (simLock)
                        {
                            universo = new Universo(dt);
                            universo.Corpos.Clear();
                            universo.Corpos.AddRange(novosCorpos);

                            iterAtual = iter;
                            totalIter = total;
                        }

                        panelSimulacao.Invalidate();
                        AtualizarStatus();

                        MessageBox.Show($"✅ Simulação carregada!\nIteração: {iter}\nCorpos: {novosCorpos.Count}",
                                      "Carregar BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Erro ao carregar: {ex.Message}", "Erro BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ✅ SERIALIZA USANDO CORPO (Nome, Massa, Densidade)
        private string SerializarCorpos()
        {
            var sb = new StringBuilder();
            foreach (var corpo in universo.Corpos)
            {
                // Formato: Nome;Massa;Densidade;PosX;PosY;VelX;VelY
                sb.AppendLine($"{corpo.Nome};{corpo.Massa};{corpo.Densidade};{corpo.Pos.X};{corpo.Pos.Y};{corpo.Vel.X};{corpo.Vel.Y}");
            }
            return sb.ToString();
        }


        // ============================================================================
        // FUNÇÃO COM COMPUTAÇÃO PARALELA - DESERIALIZAÇÃO DE CORPOS
        // ============================================================================
        // Esta função converte texto do banco de dados em objetos Corpo
        // Usa paralelização para processar múltiplas linhas simultaneamente
        // ============================================================================

        private System.Collections.Generic.List<Corpo> DeserializarCorpos(string dados)
        {
            // --------------------------------------------------------------------
            // PASSO 1: Separar o texto em linhas individuais
            // --------------------------------------------------------------------
            // Cada linha representa um corpo celeste no formato:
            // Nome;Massa;Densidade;PosX;PosY;VelX;VelY
            var linhas = dados.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            int quantidadeLinhas = linhas.Length;

            // --------------------------------------------------------------------
            // PASSO 2: Decidir se usa processamento SERIAL ou PARALELO
            // --------------------------------------------------------------------
            // LIMIAR: 100 corpos
            // Menos de 100 = Serial (criar threads tem custo maior que o ganho)
            // Mais de 100 = Paralelo (ganho compensa o custo de criar threads)
            const int LIMIAR_PARALELIZACAO = 100;

            if (quantidadeLinhas < LIMIAR_PARALELIZACAO)
            {
                // ================================================================
                // MODO SERIAL (Processamento Sequencial - Um por vez)
                // ================================================================
                // Usado para POUCOS corpos (< 100)
                // Motivo: Criar threads tem custo, não compensa para poucos dados

                var corposSerial = new System.Collections.Generic.List<Corpo>();

                // Processa cada linha uma por vez, em sequência
                foreach (var linha in linhas)
                {
                    var partes = linha.Split(';');

                    // Verifica se a linha tem todos os 7 campos necessários
                    if (partes.Length == 7)
                    {
                        // Extrai os dados de cada campo
                        string nome = partes[0];                    // Ex: "Sol", "Planeta0"
                        double massa = double.Parse(partes[1]);     // Ex: 1.989e30 kg
                        double densidade = double.Parse(partes[2]); // Ex: 1400 kg/m³
                        double posX = double.Parse(partes[3]);      // Ex: 0 metros
                        double posY = double.Parse(partes[4]);      // Ex: 0 metros
                        double velX = double.Parse(partes[5]);      // Ex: 0 m/s
                        double velY = double.Parse(partes[6]);      // Ex: 0 m/s

                        // Cria o corpo e adiciona na lista
                        corposSerial.Add(new Corpo(nome, massa, densidade, posX, posY, velX, velY));
                    }
                }

                return corposSerial;
            }
            else
            {
                // ================================================================
                // MODO PARALELO (Processamento Simultâneo - Vários ao mesmo tempo)
                // ================================================================
                // Usado para MUITOS corpos (>= 100)
                // Motivo: Divide o trabalho entre múltiplos núcleos da CPU

                // Cria um array com o tamanho exato (mais eficiente que List para paralelo)
                var corposParalelo = new Corpo[quantidadeLinhas];

                // ------------------------------------------------------------
                // PARALLEL.FOR - Coração da Paralelização
                // ------------------------------------------------------------
                // Em vez de processar linha 0, depois 1, depois 2...
                // Processa VÁRIAS LINHAS AO MESMO TEMPO em threads diferentes
                //
                // Exemplo com 4 núcleos de CPU e 400 linhas:
                // Thread 1 processa linhas: 0, 4, 8, 12, 16... (1 a cada 4)
                // Thread 2 processa linhas: 1, 5, 9, 13, 17... (1 a cada 4)
                // Thread 3 processa linhas: 2, 6, 10, 14, 18... (1 a cada 4)
                // Thread 4 processa linhas: 3, 7, 11, 15, 19... (1 a cada 4)
                //
                // Resultado: 4x mais rápido!
                // ------------------------------------------------------------
                Parallel.For(
                    0,                    // Índice inicial (primeira linha)
                    quantidadeLinhas,     // Índice final (última linha)
                    indice =>             // Para cada índice, executa esta função
                    {
                        // Cada thread pega UMA linha para processar
                        var linha = linhas[indice];

                        // Divide a linha nos 7 campos separados por ';'
                        var partes = linha.Split(';');

                        // Verifica se tem os 7 campos obrigatórios
                        if (partes.Length == 7)
                        {
                            // ------------------------------------------------
                            // EXTRAÇÃO DOS DADOS (mesmo processo do serial)
                            // ------------------------------------------------
                            string nome = partes[0];
                            double massa = double.Parse(partes[1]);
                            double densidade = double.Parse(partes[2]);
                            double posX = double.Parse(partes[3]);
                            double posY = double.Parse(partes[4]);
                            double velX = double.Parse(partes[5]);
                            double velY = double.Parse(partes[6]);

                            // ------------------------------------------------
                            // CRIAÇÃO DO OBJETO CORPO
                            // ------------------------------------------------
                            // Cada thread cria seu próprio corpo de forma independente
                            // Não há conflito porque cada thread escreve em uma posição
                            // diferente do array (índice único)
                            corposParalelo[indice] = new Corpo(
                                nome,
                                massa,
                                densidade,
                                posX,
                                posY,
                                velX,
                                velY
                            );
                        }
                        // Se a linha não tem 7 campos, deixa null naquela posição
                    }
                ); // Fim do Parallel.For - Aguarda TODAS as threads terminarem

                // ------------------------------------------------------------
                // PASSO 3: Filtrar e converter para List
                // ------------------------------------------------------------
                // Remove possíveis valores null (linhas inválidas)
                // Converte array para List (tipo esperado pelo retorno)
                var listaFinal = new System.Collections.Generic.List<Corpo>();

                foreach (var corpo in corposParalelo)
                {
                    // Só adiciona se não for null (linha válida)
                    if (corpo != null)
                    {
                        listaFinal.Add(corpo);
                    }
                }

                return listaFinal;
            }
        }
        #endregion
    }
}