namespace pry_Godoy_CalcularBoleto
{
    partial class CalcularBoleto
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
            btnCalcular = new Button();
            lblDistancia = new Label();
            txtDistancia = new TextBox();
            lblDias = new Label();
            nudDias = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)nudDias).BeginInit();
            SuspendLayout();
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(161, 173);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(75, 23);
            btnCalcular.TabIndex = 0;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // lblDistancia
            // 
            lblDistancia.AutoSize = true;
            lblDistancia.Location = new Point(40, 57);
            lblDistancia.Name = "lblDistancia";
            lblDistancia.Size = new Size(83, 15);
            lblDistancia.TabIndex = 1;
            lblDistancia.Text = "Distancia (km)";
            // 
            // txtDistancia
            // 
            txtDistancia.Location = new Point(161, 54);
            txtDistancia.Name = "txtDistancia";
            txtDistancia.Size = new Size(100, 23);
            txtDistancia.TabIndex = 2;
            // 
            // lblDias
            // 
            lblDias.AutoSize = true;
            lblDias.Location = new Point(40, 111);
            lblDias.Name = "lblDias";
            lblDias.Size = new Size(91, 15);
            lblDias.TabIndex = 3;
            lblDias.Text = "Dias de estancia";
            // 
            // nudDias
            // 
            nudDias.Location = new Point(161, 109);
            nudDias.Name = "nudDias";
            nudDias.Size = new Size(100, 23);
            nudDias.TabIndex = 4;
            // 
            // CalcularBoleto
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(362, 240);
            Controls.Add(nudDias);
            Controls.Add(lblDias);
            Controls.Add(txtDistancia);
            Controls.Add(lblDistancia);
            Controls.Add(btnCalcular);
            Name = "CalcularBoleto";
            Text = "Calcular Boleto";
            Load += this.CalcularBoleto_Load;
            ((System.ComponentModel.ISupportInitialize)nudDias).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCalcular;
        private Label lblDistancia;
        private TextBox txtDistancia;
        private Label lblDias;
        private NumericUpDown nudDias;
    }
}
