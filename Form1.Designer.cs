namespace CalculadoraEquacao
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            lblTitulo = new Label();
            lblA = new Label();
            txtA = new TextBox();
            lblB = new Label();
            lblC = new Label();
            txtB = new TextBox();
            txtC = new TextBox();
            btnCalcular = new Button();
            lblResultado = new Label();
            lblDelta = new Label();
            btnLimparTela = new Button();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = SystemColors.GrayText;
            lblTitulo.Font = new Font("Arial Black", 14F, FontStyle.Bold);
            lblTitulo.ForeColor = SystemColors.ActiveCaptionText;
            lblTitulo.Location = new Point(70, 32);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(439, 33);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Calculadora Equação de 2° Grau";
            // 
            // lblA
            // 
            lblA.AutoSize = true;
            lblA.Font = new Font("Arial", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblA.ForeColor = SystemColors.ActiveCaptionText;
            lblA.Location = new Point(24, 112);
            lblA.Name = "lblA";
            lblA.Size = new Size(94, 19);
            lblA.TabIndex = 1;
            lblA.Text = "Valor de A:";
            // 
            // txtA
            // 
            txtA.BackColor = SystemColors.ButtonFace;
            txtA.Location = new Point(147, 104);
            txtA.Name = "txtA";
            txtA.Size = new Size(394, 27);
            txtA.TabIndex = 2;
            // 
            // lblB
            // 
            lblB.AutoSize = true;
            lblB.Font = new Font("Arial", 10.2F, FontStyle.Bold);
            lblB.ForeColor = SystemColors.ActiveCaptionText;
            lblB.Location = new Point(22, 161);
            lblB.Name = "lblB";
            lblB.Size = new Size(96, 19);
            lblB.TabIndex = 3;
            lblB.Text = "Valor de B:";
            // 
            // lblC
            // 
            lblC.AutoSize = true;
            lblC.Font = new Font("Arial", 10.2F, FontStyle.Bold);
            lblC.ForeColor = SystemColors.ActiveCaptionText;
            lblC.Location = new Point(22, 207);
            lblC.Name = "lblC";
            lblC.Size = new Size(96, 19);
            lblC.TabIndex = 4;
            lblC.Text = "Valor de C:";
            // 
            // txtB
            // 
            txtB.BackColor = SystemColors.ButtonFace;
            txtB.Location = new Point(147, 157);
            txtB.Name = "txtB";
            txtB.Size = new Size(394, 27);
            txtB.TabIndex = 5;
            // 
            // txtC
            // 
            txtC.BackColor = SystemColors.ButtonFace;
            txtC.Location = new Point(147, 207);
            txtC.Name = "txtC";
            txtC.Size = new Size(394, 27);
            txtC.TabIndex = 6;
            // 
            // btnCalcular
            // 
            btnCalcular.BackColor = Color.Orange;
            btnCalcular.Font = new Font("Arial Black", 9F, FontStyle.Bold);
            btnCalcular.ForeColor = Color.Black;
            btnCalcular.Location = new Point(12, 275);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(260, 82);
            btnCalcular.TabIndex = 7;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = false;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.BackColor = SystemColors.GrayText;
            lblResultado.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResultado.ForeColor = SystemColors.ButtonHighlight;
            lblResultado.Location = new Point(22, 419);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(0, 24);
            lblResultado.TabIndex = 8;
            // 
            // lblDelta
            // 
            lblDelta.AutoSize = true;
            lblDelta.BackColor = SystemColors.GrayText;
            lblDelta.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDelta.ForeColor = SystemColors.ButtonHighlight;
            lblDelta.Location = new Point(312, 419);
            lblDelta.Name = "lblDelta";
            lblDelta.Size = new Size(0, 24);
            lblDelta.TabIndex = 9;
            // 
            // btnLimparTela
            // 
            btnLimparTela.BackColor = Color.FromArgb(192, 255, 255);
            btnLimparTela.Font = new Font("Arial Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimparTela.ForeColor = Color.Black;
            btnLimparTela.Location = new Point(278, 275);
            btnLimparTela.Name = "btnLimparTela";
            btnLimparTela.Size = new Size(275, 82);
            btnLimparTela.TabIndex = 10;
            btnLimparTela.Text = "Limpar Tela";
            btnLimparTela.UseVisualStyleBackColor = false;
            btnLimparTela.Click += btnLimparTela_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GrayText;
            ClientSize = new Size(565, 538);
            Controls.Add(btnLimparTela);
            Controls.Add(lblDelta);
            Controls.Add(lblResultado);
            Controls.Add(btnCalcular);
            Controls.Add(txtC);
            Controls.Add(txtB);
            Controls.Add(lblC);
            Controls.Add(lblB);
            Controls.Add(txtA);
            Controls.Add(lblA);
            Controls.Add(lblTitulo);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Calculadora Equação de 2° Grau";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblA;
        private TextBox txtA;
        private Label lblB;
        private Label lblC;
        private TextBox txtB;
        private TextBox txtC;
        private Button btnCalcular;
        private Label lblResultado;
        private Label lblDelta;
        private Button btnLimparTela;
    }
}
