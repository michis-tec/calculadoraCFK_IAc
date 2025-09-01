namespace calculadoraCFK_IAc
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.bnCalcular = new System.Windows.Forms.Button();
            this.bnLimpiar = new System.Windows.Forms.Button();
            this.tbCelsius = new System.Windows.Forms.TextBox();
            this.tbFahrenheit = new System.Windows.Forms.TextBox();
            this.tbKelvin = new System.Windows.Forms.TextBox();
            this.lbCelsius = new System.Windows.Forms.Label();
            this.lbFahrenheit = new System.Windows.Forms.Label();
            this.lbKelvin = new System.Windows.Forms.Label();
            this.lbtitulo = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // bnCalcular
            // 
            this.bnCalcular.Location = new System.Drawing.Point(272, 320);
            this.bnCalcular.Name = "bnCalcular";
            this.bnCalcular.Size = new System.Drawing.Size(75, 23);
            this.bnCalcular.TabIndex = 0;
            this.bnCalcular.Text = "Calcular";
            this.bnCalcular.UseVisualStyleBackColor = true;
            this.bnCalcular.Click += new System.EventHandler(this.bnCalcular_Click);
            // 
            // bnLimpiar
            // 
            this.bnLimpiar.Location = new System.Drawing.Point(370, 320);
            this.bnLimpiar.Name = "bnLimpiar";
            this.bnLimpiar.Size = new System.Drawing.Size(75, 23);
            this.bnLimpiar.TabIndex = 1;
            this.bnLimpiar.Text = "Limpiar";
            this.bnLimpiar.UseVisualStyleBackColor = true;
            this.bnLimpiar.Click += new System.EventHandler(this.bnLimpiar_Click);
            // 
            // tbCelsius
            // 
            this.tbCelsius.Location = new System.Drawing.Point(273, 126);
            this.tbCelsius.Name = "tbCelsius";
            this.tbCelsius.Size = new System.Drawing.Size(172, 22);
            this.tbCelsius.TabIndex = 2;
            this.tbCelsius.TextChanged += new System.EventHandler(this.tbCelsius_TextChanged);
            // 
            // tbFahrenheit
            // 
            this.tbFahrenheit.Location = new System.Drawing.Point(273, 179);
            this.tbFahrenheit.Name = "tbFahrenheit";
            this.tbFahrenheit.Size = new System.Drawing.Size(172, 22);
            this.tbFahrenheit.TabIndex = 3;
            this.tbFahrenheit.TextChanged += new System.EventHandler(this.tbFahrenheit_TextChanged);
            // 
            // tbKelvin
            // 
            this.tbKelvin.Location = new System.Drawing.Point(273, 241);
            this.tbKelvin.Name = "tbKelvin";
            this.tbKelvin.Size = new System.Drawing.Size(172, 22);
            this.tbKelvin.TabIndex = 4;
            this.tbKelvin.TextChanged += new System.EventHandler(this.tbKelvin_TextChanged);
            // 
            // lbCelsius
            // 
            this.lbCelsius.AutoSize = true;
            this.lbCelsius.Location = new System.Drawing.Point(168, 129);
            this.lbCelsius.Name = "lbCelsius";
            this.lbCelsius.Size = new System.Drawing.Size(51, 16);
            this.lbCelsius.TabIndex = 5;
            this.lbCelsius.Text = "Celsius";
            this.lbCelsius.Click += new System.EventHandler(this.lbCelsius_Click);
            // 
            // lbFahrenheit
            // 
            this.lbFahrenheit.AutoSize = true;
            this.lbFahrenheit.Location = new System.Drawing.Point(160, 179);
            this.lbFahrenheit.Name = "lbFahrenheit";
            this.lbFahrenheit.Size = new System.Drawing.Size(70, 16);
            this.lbFahrenheit.TabIndex = 6;
            this.lbFahrenheit.Text = "Fahrenheit";
            this.lbFahrenheit.Click += new System.EventHandler(this.lbFahrenheit_Click);
            // 
            // lbKelvin
            // 
            this.lbKelvin.AutoSize = true;
            this.lbKelvin.Location = new System.Drawing.Point(168, 247);
            this.lbKelvin.Name = "lbKelvin";
            this.lbKelvin.Size = new System.Drawing.Size(43, 16);
            this.lbKelvin.TabIndex = 7;
            this.lbKelvin.Text = "Kelvin";
            this.lbKelvin.Click += new System.EventHandler(this.lbKelvin_Click);
            // 
            // lbtitulo
            // 
            this.lbtitulo.AutoSize = true;
            this.lbtitulo.Location = new System.Drawing.Point(269, 64);
            this.lbtitulo.Name = "lbtitulo";
            this.lbtitulo.Size = new System.Drawing.Size(92, 16);
            this.lbtitulo.TabIndex = 8;
            this.lbtitulo.Text = "Temperaturas";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(617, 450);
            this.Controls.Add(this.lbtitulo);
            this.Controls.Add(this.lbKelvin);
            this.Controls.Add(this.lbFahrenheit);
            this.Controls.Add(this.lbCelsius);
            this.Controls.Add(this.tbKelvin);
            this.Controls.Add(this.tbFahrenheit);
            this.Controls.Add(this.tbCelsius);
            this.Controls.Add(this.bnLimpiar);
            this.Controls.Add(this.bnCalcular);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button bnCalcular;
        private System.Windows.Forms.Button bnLimpiar;
        private System.Windows.Forms.TextBox tbCelsius;
        private System.Windows.Forms.TextBox tbFahrenheit;
        private System.Windows.Forms.TextBox tbKelvin;
        private System.Windows.Forms.Label lbCelsius;
        private System.Windows.Forms.Label lbFahrenheit;
        private System.Windows.Forms.Label lbKelvin;
        private System.Windows.Forms.Label lbtitulo;
    }
}

