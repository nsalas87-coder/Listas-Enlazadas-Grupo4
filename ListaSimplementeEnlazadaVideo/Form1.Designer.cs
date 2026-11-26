namespace ListaSimplementeEnlazadaVideo
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelBarra = new System.Windows.Forms.Panel();
            this.lblMarca = new System.Windows.Forms.Label();
            this.lblEnVivo = new System.Windows.Forms.Label();
            this.panelReproductor = new System.Windows.Forms.Panel();
            this.panelInfo = new System.Windows.Forms.Panel();
            this.lblContador = new System.Windows.Forms.Label();
            this.lblCategoria = new System.Windows.Forms.Label();
            this.lblNombreCanal = new System.Windows.Forms.Label();
            this.lblNumeroCanal = new System.Windows.Forms.Label();
            this.btnAnterior = new System.Windows.Forms.Button();
            this.btnReiniciar = new System.Windows.Forms.Button();
            this.btnSiguiente = new System.Windows.Forms.Button();
            this.btnReproducir = new System.Windows.Forms.Button();
            this.lblExplicacion = new System.Windows.Forms.Label();
            this.panelBarra.SuspendLayout();
            this.panelInfo.SuspendLayout();
            this.SuspendLayout();
            // panelBarra
            this.panelBarra.BackColor = System.Drawing.Color.FromArgb(9, 15, 30);
            this.panelBarra.Controls.Add(this.lblMarca);
            this.panelBarra.Controls.Add(this.lblEnVivo);
            this.panelBarra.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelBarra.Location = new System.Drawing.Point(0, 0);
            this.panelBarra.Name = "panelBarra";
            this.panelBarra.Size = new System.Drawing.Size(1180, 74);
            // lblMarca
            this.lblMarca.AutoSize = true;
            this.lblMarca.Font = new System.Drawing.Font("Segoe UI Semibold", 20F, System.Drawing.FontStyle.Bold);
            this.lblMarca.ForeColor = System.Drawing.Color.White;
            this.lblMarca.Location = new System.Drawing.Point(34, 18);
            this.lblMarca.Text = "NEXO TV";
            // lblEnVivo
            this.lblEnVivo.BackColor = System.Drawing.Color.FromArgb(233, 52, 73);
            this.lblEnVivo.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblEnVivo.ForeColor = System.Drawing.Color.White;
            this.lblEnVivo.Location = new System.Drawing.Point(1040, 23);
            this.lblEnVivo.Name = "lblEnVivo";
            this.lblEnVivo.Size = new System.Drawing.Size(102, 28);
            this.lblEnVivo.Text = "● MODO DEMO";
            this.lblEnVivo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // panelReproductor
            this.panelReproductor.BackColor = System.Drawing.Color.Black;
            this.panelReproductor.Location = new System.Drawing.Point(34, 103);
            this.panelReproductor.Name = "panelReproductor";
            this.panelReproductor.Padding = new System.Windows.Forms.Padding(5);
            this.panelReproductor.Size = new System.Drawing.Size(800, 480);
            // panelInfo
            this.panelInfo.BackColor = System.Drawing.Color.FromArgb(17, 27, 48);
            this.panelInfo.Controls.Add(this.lblContador);
            this.panelInfo.Controls.Add(this.lblCategoria);
            this.panelInfo.Controls.Add(this.lblNombreCanal);
            this.panelInfo.Controls.Add(this.lblNumeroCanal);
            this.panelInfo.Location = new System.Drawing.Point(858, 103);
            this.panelInfo.Name = "panelInfo";
            this.panelInfo.Size = new System.Drawing.Size(284, 274);
            // lblContador
            this.lblContador.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblContador.ForeColor = System.Drawing.Color.FromArgb(142, 161, 194);
            this.lblContador.Location = new System.Drawing.Point(24, 222);
            this.lblContador.Name = "lblContador";
            this.lblContador.Size = new System.Drawing.Size(236, 25);
            this.lblContador.Text = "1 / 4";
            // lblCategoria
            this.lblCategoria.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblCategoria.ForeColor = System.Drawing.Color.FromArgb(38, 211, 190);
            this.lblCategoria.Location = new System.Drawing.Point(24, 178);
            this.lblCategoria.Name = "lblCategoria";
            this.lblCategoria.Size = new System.Drawing.Size(236, 24);
            this.lblCategoria.Text = "ANIMACIÓN";
            // lblNombreCanal
            this.lblNombreCanal.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold);
            this.lblNombreCanal.ForeColor = System.Drawing.Color.White;
            this.lblNombreCanal.Location = new System.Drawing.Point(22, 79);
            this.lblNombreCanal.Name = "lblNombreCanal";
            this.lblNombreCanal.Size = new System.Drawing.Size(238, 87);
            this.lblNombreCanal.Text = "Nombre del canal";
            // lblNumeroCanal
            this.lblNumeroCanal.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblNumeroCanal.ForeColor = System.Drawing.Color.FromArgb(142, 161, 194);
            this.lblNumeroCanal.Location = new System.Drawing.Point(24, 27);
            this.lblNumeroCanal.Name = "lblNumeroCanal";
            this.lblNumeroCanal.Size = new System.Drawing.Size(236, 28);
            this.lblNumeroCanal.Text = "CANAL 01";
            // btnAnterior
            this.btnAnterior.BackColor = System.Drawing.Color.FromArgb(31, 45, 72);
            this.btnAnterior.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAnterior.FlatAppearance.BorderSize = 0;
            this.btnAnterior.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnterior.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.btnAnterior.ForeColor = System.Drawing.Color.White;
            this.btnAnterior.Location = new System.Drawing.Point(858, 402);
            this.btnAnterior.Name = "btnAnterior";
            this.btnAnterior.TabIndex = 0;
            this.btnAnterior.Size = new System.Drawing.Size(132, 61);
            this.btnAnterior.Text = "←\r\nANTERIOR";
            this.btnAnterior.UseVisualStyleBackColor = false;
            this.btnAnterior.Click += new System.EventHandler(this.btnAnterior_Click);
            // btnReiniciar
            this.btnReiniciar.BackColor = System.Drawing.Color.FromArgb(17, 27, 48);
            this.btnReiniciar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReiniciar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(53, 72, 107);
            this.btnReiniciar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReiniciar.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnReiniciar.ForeColor = System.Drawing.Color.FromArgb(203, 214, 233);
            this.btnReiniciar.Location = new System.Drawing.Point(858, 481);
            this.btnReiniciar.Name = "btnReiniciar";
            this.btnReiniciar.TabIndex = 2;
            this.btnReiniciar.Size = new System.Drawing.Size(284, 45);
            this.btnReiniciar.Text = "↺  VOLVER AL CANAL 01";
            this.btnReiniciar.UseVisualStyleBackColor = false;
            this.btnReiniciar.Click += new System.EventHandler(this.btnReiniciar_Click);
            // btnSiguiente
            this.btnSiguiente.BackColor = System.Drawing.Color.FromArgb(38, 211, 190);
            this.btnSiguiente.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSiguiente.FlatAppearance.BorderSize = 0;
            this.btnSiguiente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSiguiente.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.btnSiguiente.ForeColor = System.Drawing.Color.FromArgb(8, 22, 39);
            this.btnSiguiente.Location = new System.Drawing.Point(1010, 402);
            this.btnSiguiente.Name = "btnSiguiente";
            this.btnSiguiente.TabIndex = 1;
            this.btnSiguiente.Size = new System.Drawing.Size(132, 61);
            this.btnSiguiente.Text = "→\r\nSIGUIENTE";
            this.btnSiguiente.UseVisualStyleBackColor = false;
            this.btnSiguiente.Click += new System.EventHandler(this.btnSiguiente_Click);
            // btnReproducir
            this.btnReproducir.BackColor = System.Drawing.Color.FromArgb(31, 45, 72);
            this.btnReproducir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReproducir.Enabled = false;
            this.btnReproducir.FlatAppearance.BorderSize = 0;
            this.btnReproducir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReproducir.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnReproducir.ForeColor = System.Drawing.Color.White;
            this.btnReproducir.Location = new System.Drawing.Point(858, 540);
            this.btnReproducir.Name = "btnReproducir";
            this.btnReproducir.TabIndex = 3;
            this.btnReproducir.Size = new System.Drawing.Size(284, 43);
            this.btnReproducir.Text = "▶  REPRODUCIR CLIP";
            this.btnReproducir.UseVisualStyleBackColor = false;
            this.btnReproducir.Click += new System.EventHandler(this.btnReproducir_Click);
            // lblExplicacion
            this.lblExplicacion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblExplicacion.ForeColor = System.Drawing.Color.FromArgb(142, 161, 194);
            this.lblExplicacion.Location = new System.Drawing.Point(35, 607);
            this.lblExplicacion.Name = "lblExplicacion";
            this.lblExplicacion.Size = new System.Drawing.Size(1107, 52);
            this.lblExplicacion.Text = "LISTA DOBLEMENTE ENLAZADA CIRCULAR  ·  El último canal conecta con el primero y el primero conecta con el último.  Usa ← y → para navegar.";
            this.lblExplicacion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(9, 15, 30);
            this.ClientSize = new System.Drawing.Size(1180, 682);
            this.Controls.Add(this.lblExplicacion);
            this.Controls.Add(this.btnReproducir);
            this.Controls.Add(this.btnSiguiente);
            this.Controls.Add(this.btnReiniciar);
            this.Controls.Add(this.btnAnterior);
            this.Controls.Add(this.panelInfo);
            this.Controls.Add(this.panelReproductor);
            this.Controls.Add(this.panelBarra);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "NEXO TV · Lista doblemente enlazada circular";
            this.panelBarra.ResumeLayout(false);
            this.panelBarra.PerformLayout();
            this.panelInfo.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelBarra;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.Label lblEnVivo;
        private System.Windows.Forms.Panel panelReproductor;
        private System.Windows.Forms.Panel panelInfo;
        private System.Windows.Forms.Label lblNumeroCanal;
        private System.Windows.Forms.Label lblNombreCanal;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.Label lblContador;
        private System.Windows.Forms.Button btnAnterior;
        private System.Windows.Forms.Button btnReiniciar;
        private System.Windows.Forms.Button btnSiguiente;
        private System.Windows.Forms.Button btnReproducir;
        private System.Windows.Forms.Label lblExplicacion;
    }
}
