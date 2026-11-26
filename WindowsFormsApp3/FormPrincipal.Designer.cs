namespace ListaEnlazadaImagenes
{
    partial class FormPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (pictureBoxImagen != null) pictureBoxImagen.Image = null;
                if (galeria != null) galeria.Dispose();
                if (components != null) components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelSuperior = new System.Windows.Forms.Panel();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.panelTarjeta = new System.Windows.Forms.Panel();
            this.pictureBoxImagen = new System.Windows.Forms.PictureBox();
            this.lblTituloImagen = new System.Windows.Forms.Label();
            this.lblContador = new System.Windows.Forms.Label();
            this.lblEstado = new System.Windows.Forms.Label();
            this.btnAnterior = new System.Windows.Forms.Button();
            this.btnReiniciar = new System.Windows.Forms.Button();
            this.btnSiguiente = new System.Windows.Forms.Button();
            this.lblAyuda = new System.Windows.Forms.Label();
            this.panelSuperior.SuspendLayout();
            this.panelTarjeta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxImagen)).BeginInit();
            this.SuspendLayout();
            // panelSuperior
            this.panelSuperior.BackColor = System.Drawing.Color.FromArgb(42, 31, 74);
            this.panelSuperior.Controls.Add(this.lblSubtitulo);
            this.panelSuperior.Controls.Add(this.lblTitulo);
            this.panelSuperior.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSuperior.Location = new System.Drawing.Point(0, 0);
            this.panelSuperior.Name = "panelSuperior";
            this.panelSuperior.Size = new System.Drawing.Size(960, 105);
            // lblSubtitulo
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(205, 195, 230);
            this.lblSubtitulo.Location = new System.Drawing.Point(44, 66);
            this.lblSubtitulo.Text = "Cuatro paisajes de Costa Rica · Lista doblemente enlazada";
            // lblTitulo
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 24F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(40, 17);
            this.lblTitulo.Text = "Postales de Costa Rica";
            // panelTarjeta
            this.panelTarjeta.BackColor = System.Drawing.Color.White;
            this.panelTarjeta.Controls.Add(this.pictureBoxImagen);
            this.panelTarjeta.Location = new System.Drawing.Point(47, 120);
            this.panelTarjeta.Name = "panelTarjeta";
            this.panelTarjeta.Padding = new System.Windows.Forms.Padding(12);
            this.panelTarjeta.Size = new System.Drawing.Size(866, 325);
            // pictureBoxImagen
            this.pictureBoxImagen.BackColor = System.Drawing.Color.FromArgb(245, 243, 250);
            this.pictureBoxImagen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBoxImagen.Location = new System.Drawing.Point(12, 12);
            this.pictureBoxImagen.Name = "pictureBoxImagen";
            this.pictureBoxImagen.Size = new System.Drawing.Size(842, 381);
            this.pictureBoxImagen.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxImagen.TabStop = false;
            // lblTituloImagen
            this.lblTituloImagen.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold);
            this.lblTituloImagen.ForeColor = System.Drawing.Color.FromArgb(42, 31, 74);
            this.lblTituloImagen.Location = new System.Drawing.Point(47, 457);
            this.lblTituloImagen.Name = "lblTituloImagen";
            this.lblTituloImagen.Size = new System.Drawing.Size(600, 36);
            this.lblTituloImagen.Text = "Imagen";
            // lblContador
            this.lblContador.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.lblContador.ForeColor = System.Drawing.Color.FromArgb(121, 79, 181);
            this.lblContador.Location = new System.Drawing.Point(790, 461);
            this.lblContador.Name = "lblContador";
            this.lblContador.Size = new System.Drawing.Size(120, 28);
            this.lblContador.Text = "1 de 4";
            this.lblContador.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // lblEstado
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblEstado.ForeColor = System.Drawing.Color.FromArgb(102, 96, 119);
            this.lblEstado.Location = new System.Drawing.Point(49, 495);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(600, 28);
            this.lblEstado.Text = "Estado de la lista";
            // btnAnterior
            this.btnAnterior.BackColor = System.Drawing.Color.FromArgb(235, 229, 247);
            this.btnAnterior.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAnterior.FlatAppearance.BorderSize = 0;
            this.btnAnterior.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnterior.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.btnAnterior.ForeColor = System.Drawing.Color.FromArgb(76, 52, 120);
            this.btnAnterior.Location = new System.Drawing.Point(47, 533);
            this.btnAnterior.Name = "btnAnterior";
            this.btnAnterior.TabIndex = 0;
            this.btnAnterior.Size = new System.Drawing.Size(210, 48);
            this.btnAnterior.Text = "←  ANTERIOR";
            this.btnAnterior.UseVisualStyleBackColor = false;
            this.btnAnterior.Click += new System.EventHandler(this.btnAnterior_Click);
            // btnReiniciar
            this.btnReiniciar.BackColor = System.Drawing.Color.White;
            this.btnReiniciar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReiniciar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(180, 165, 210);
            this.btnReiniciar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReiniciar.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnReiniciar.ForeColor = System.Drawing.Color.FromArgb(76, 52, 120);
            this.btnReiniciar.Location = new System.Drawing.Point(374, 533);
            this.btnReiniciar.Name = "btnReiniciar";
            this.btnReiniciar.TabIndex = 1;
            this.btnReiniciar.Size = new System.Drawing.Size(210, 48);
            this.btnReiniciar.Text = "↺  REINICIAR";
            this.btnReiniciar.UseVisualStyleBackColor = false;
            this.btnReiniciar.Click += new System.EventHandler(this.btnReiniciar_Click);
            // btnSiguiente
            this.btnSiguiente.BackColor = System.Drawing.Color.FromArgb(121, 79, 181);
            this.btnSiguiente.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSiguiente.FlatAppearance.BorderSize = 0;
            this.btnSiguiente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSiguiente.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.btnSiguiente.ForeColor = System.Drawing.Color.White;
            this.btnSiguiente.Location = new System.Drawing.Point(703, 533);
            this.btnSiguiente.Name = "btnSiguiente";
            this.btnSiguiente.TabIndex = 2;
            this.btnSiguiente.Size = new System.Drawing.Size(210, 48);
            this.btnSiguiente.Text = "SIGUIENTE  →";
            this.btnSiguiente.UseVisualStyleBackColor = false;
            this.btnSiguiente.Click += new System.EventHandler(this.btnSiguiente_Click);
            // lblAyuda
            this.lblAyuda.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAyuda.ForeColor = System.Drawing.Color.FromArgb(126, 120, 140);
            this.lblAyuda.Location = new System.Drawing.Point(47, 595);
            this.lblAyuda.Name = "lblAyuda";
            this.lblAyuda.Size = new System.Drawing.Size(866, 24);
            this.lblAyuda.Text = "Consejo: también puedes usar ←, → y la tecla Inicio.";
            this.lblAyuda.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // FormPrincipal
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(246, 244, 250);
            this.ClientSize = new System.Drawing.Size(960, 635);
            this.Controls.Add(this.lblAyuda);
            this.Controls.Add(this.btnSiguiente);
            this.Controls.Add(this.btnReiniciar);
            this.Controls.Add(this.btnAnterior);
            this.Controls.Add(this.lblEstado);
            this.Controls.Add(this.lblContador);
            this.Controls.Add(this.lblTituloImagen);
            this.Controls.Add(this.panelTarjeta);
            this.Controls.Add(this.panelSuperior);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Postales de Costa Rica · Galería";
            this.panelSuperior.ResumeLayout(false);
            this.panelSuperior.PerformLayout();
            this.panelTarjeta.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxImagen)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelSuperior;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel panelTarjeta;
        private System.Windows.Forms.PictureBox pictureBoxImagen;
        private System.Windows.Forms.Label lblTituloImagen;
        private System.Windows.Forms.Label lblContador;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Button btnAnterior;
        private System.Windows.Forms.Button btnReiniciar;
        private System.Windows.Forms.Button btnSiguiente;
        private System.Windows.Forms.Label lblAyuda;
    }
}
