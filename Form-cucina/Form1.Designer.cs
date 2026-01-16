namespace Form_cucina
{
    partial class Form1
    {
        /// <summary>
        /// Variabile di progettazione necessaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Pulire le risorse in uso.
        /// </summary>
        /// <param name="disposing">ha valore true se le risorse gestite devono essere eliminate, false in caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Codice generato da Progettazione Windows Form

        /// <summary>
        /// Metodo necessario per il supporto della finestra di progettazione. Non modificare
        /// il contenuto del metodo con l'editor di codice.
        /// </summary>
        private void InitializeComponent()
        {
            this.prg_tempo = new System.Windows.Forms.ProgressBar();
            this.lbl_time = new System.Windows.Forms.Label();
            this.lst_guard = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.btn_ordina = new System.Windows.Forms.Button();
            this.btn_avvia = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // prg_tempo
            // 
            this.prg_tempo.Location = new System.Drawing.Point(137, 342);
            this.prg_tempo.Name = "prg_tempo";
            this.prg_tempo.Size = new System.Drawing.Size(152, 23);
            this.prg_tempo.TabIndex = 5;
            // 
            // lbl_time
            // 
            this.lbl_time.AutoSize = true;
            this.lbl_time.Location = new System.Drawing.Point(134, 301);
            this.lbl_time.Name = "lbl_time";
            this.lbl_time.Size = new System.Drawing.Size(52, 16);
            this.lbl_time.TabIndex = 6;
            this.lbl_time.Text = "TIMER:";
            // 
            // lst_guard
            // 
            this.lst_guard.FormattingEnabled = true;
            this.lst_guard.ItemHeight = 16;
            this.lst_guard.Location = new System.Drawing.Point(341, 202);
            this.lst_guard.Name = "lst_guard";
            this.lst_guard.Size = new System.Drawing.Size(399, 180);
            this.lst_guard.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(134, 61);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(115, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "INSERISCI NOME";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(400, 61);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(231, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "INSERISCI TEMPO PREPARAZIONE";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(137, 118);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(152, 22);
            this.textBox1.TabIndex = 2;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(403, 118);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(146, 22);
            this.textBox2.TabIndex = 3;
            // 
            // btn_ordina
            // 
            this.btn_ordina.Location = new System.Drawing.Point(621, 95);
            this.btn_ordina.Name = "btn_ordina";
            this.btn_ordina.Size = new System.Drawing.Size(95, 45);
            this.btn_ordina.TabIndex = 4;
            this.btn_ordina.Text = "ORDINA";
            this.btn_ordina.UseVisualStyleBackColor = true;
            this.btn_ordina.Click += new System.EventHandler(this.btn_ordina_Click);
            // 
            // btn_avvia
            // 
            this.btn_avvia.Location = new System.Drawing.Point(621, 151);
            this.btn_avvia.Name = "btn_avvia";
            this.btn_avvia.Size = new System.Drawing.Size(95, 45);
            this.btn_avvia.TabIndex = 8;
            this.btn_avvia.Text = "AVVIA";
            this.btn_avvia.UseVisualStyleBackColor = true;
            this.btn_avvia.Click += new System.EventHandler(this.btn_avvia_Click_1);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btn_avvia);
            this.Controls.Add(this.lst_guard);
            this.Controls.Add(this.lbl_time);
            this.Controls.Add(this.prg_tempo);
            this.Controls.Add(this.btn_ordina);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ProgressBar prg_tempo;
        private System.Windows.Forms.Label lbl_time;
        private System.Windows.Forms.ListBox lst_guard;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Button btn_ordina;
        private System.Windows.Forms.Button btn_avvia;
    }
}

