namespace SimuladorGravitacional
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelSimulacao;
        private System.Windows.Forms.Button btnIniciar;
        private System.Windows.Forms.Button btnParar;
        private System.Windows.Forms.Button btnSaveInit;
        private System.Windows.Forms.Button btnSaveIter;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Timer timerSimulacao;

        /// <summary>
        /// Limpeza de recursos.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Designer

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelSimulacao = new System.Windows.Forms.Panel();
            this.btnIniciar = new System.Windows.Forms.Button();
            this.btnParar = new System.Windows.Forms.Button();
            this.btnSaveInit = new System.Windows.Forms.Button();
            this.btnSaveIter = new System.Windows.Forms.Button();
            this.btnLoad = new System.Windows.Forms.Button();
            this.timerSimulacao = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // panelSimulacao
            // 
            this.panelSimulacao.BackColor = System.Drawing.Color.Black;
            this.panelSimulacao.Location = new System.Drawing.Point(12, 50);
            this.panelSimulacao.Name = "panelSimulacao";
            this.panelSimulacao.Size = new System.Drawing.Size(760, 400);
            this.panelSimulacao.TabIndex = 0;
            this.panelSimulacao.Paint += new System.Windows.Forms.PaintEventHandler(this.panelSimulacao_Paint);
            // 
            // btnIniciar
            // 
            this.btnIniciar.Location = new System.Drawing.Point(12, 460);
            this.btnIniciar.Name = "btnIniciar";
            this.btnIniciar.Size = new System.Drawing.Size(75, 23);
            this.btnIniciar.TabIndex = 1;
            this.btnIniciar.Text = "Iniciar";
            this.btnIniciar.UseVisualStyleBackColor = true;
            this.btnIniciar.Click += new System.EventHandler(this.btnIniciar_Click);
            // 
            // btnParar
            // 
            this.btnParar.Location = new System.Drawing.Point(93, 460);
            this.btnParar.Name = "btnParar";
            this.btnParar.Size = new System.Drawing.Size(75, 23);
            this.btnParar.TabIndex = 2;
            this.btnParar.Text = "Parar";
            this.btnParar.UseVisualStyleBackColor = true;
            this.btnParar.Click += new System.EventHandler(this.btnParar_Click);
            // 
            // btnSaveInit
            // 
            this.btnSaveInit.Location = new System.Drawing.Point(200, 12);
            this.btnSaveInit.Name = "btnSaveInit";
            this.btnSaveInit.Size = new System.Drawing.Size(100, 23);
            this.btnSaveInit.TabIndex = 3;
            this.btnSaveInit.Text = "Salvar Inicial";
            this.btnSaveInit.UseVisualStyleBackColor = true;
            this.btnSaveInit.Click += new System.EventHandler(this.BtnSaveInit_Click);
            // 
            // btnSaveIter
            // 
            this.btnSaveIter.Location = new System.Drawing.Point(310, 12);
            this.btnSaveIter.Name = "btnSaveIter";
            this.btnSaveIter.Size = new System.Drawing.Size(110, 23);
            this.btnSaveIter.TabIndex = 4;
            this.btnSaveIter.Text = "Salvar Iteração";
            this.btnSaveIter.UseVisualStyleBackColor = true;
            this.btnSaveIter.Click += new System.EventHandler(this.BtnSaveIter_Click);
            // 
            // btnLoad
            // 
            this.btnLoad.Location = new System.Drawing.Point(430, 12);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(80, 23);
            this.btnLoad.TabIndex = 5;
            this.btnLoad.Text = "Carregar";
            this.btnLoad.UseVisualStyleBackColor = true;
            this.btnLoad.Click += new System.EventHandler(this.BtnLoad_Click);
            // 
            // timerSimulacao
            // 
            this.timerSimulacao.Interval = 50; // 20 ticks/s
            this.timerSimulacao.Tick += new System.EventHandler(this.timerSimulacao_Tick);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(784, 501);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.btnSaveIter);
            this.Controls.Add(this.btnSaveInit);
            this.Controls.Add(this.btnParar);
            this.Controls.Add(this.btnIniciar);
            this.Controls.Add(this.panelSimulacao);
            this.Name = "Form1";
            this.Text = "Simulador Gravitacional";
            this.ResumeLayout(false);
        }

        #endregion
    }
}
