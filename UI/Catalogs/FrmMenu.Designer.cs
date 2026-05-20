namespace CevicheSys_Pro.UI.Catalogs
{
    partial class FrmMenu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMenu));
            pnlLateral = new Panel();
            btnReportes = new Button();
            btnGastos = new Button();
            btnProveedores = new Button();
            btnInventario = new Button();
            btnVentas = new Button();
            pnlLogo = new Panel();
            pictureBox1 = new PictureBox();
            pnlHeader = new Panel();
            btnCerrarHijo = new Button();
            lblTitulo = new Label();
            pnlEscritorio = new Panel();
            pnlLateral.SuspendLayout();
            pnlLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlLateral
            // 
            pnlLateral.BackColor = Color.FromArgb(31, 30, 68);
            pnlLateral.Controls.Add(btnReportes);
            pnlLateral.Controls.Add(btnGastos);
            pnlLateral.Controls.Add(btnProveedores);
            pnlLateral.Controls.Add(btnInventario);
            pnlLateral.Controls.Add(btnVentas);
            pnlLateral.Controls.Add(pnlLogo);
            pnlLateral.Dock = DockStyle.Left;
            pnlLateral.Location = new Point(0, 0);
            pnlLateral.Name = "pnlLateral";
            pnlLateral.Size = new Size(220, 653);
            pnlLateral.TabIndex = 0;
            // 
            // btnReportes
            // 
            btnReportes.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnReportes.BackColor = Color.FromArgb(0, 150, 136);
            btnReportes.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnReportes.ForeColor = Color.White;
            btnReportes.Location = new Point(61, 497);
            btnReportes.Name = "btnReportes";
            btnReportes.Size = new Size(94, 29);
            btnReportes.TabIndex = 4;
            btnReportes.Text = "Reportes";
            btnReportes.UseVisualStyleBackColor = false;
            btnReportes.Click += btnReportes_Click;
            // 
            // btnGastos
            // 
            btnGastos.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnGastos.BackColor = Color.FromArgb(0, 150, 136);
            btnGastos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGastos.ForeColor = Color.White;
            btnGastos.Location = new Point(61, 410);
            btnGastos.Name = "btnGastos";
            btnGastos.Size = new Size(94, 29);
            btnGastos.TabIndex = 3;
            btnGastos.Text = "Gastos";
            btnGastos.UseVisualStyleBackColor = false;
            btnGastos.Click += btnGastos_Click;
            // 
            // btnProveedores
            // 
            btnProveedores.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnProveedores.BackColor = Color.FromArgb(0, 150, 136);
            btnProveedores.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnProveedores.ForeColor = Color.White;
            btnProveedores.Location = new Point(63, 318);
            btnProveedores.Name = "btnProveedores";
            btnProveedores.Size = new Size(94, 29);
            btnProveedores.TabIndex = 2;
            btnProveedores.Text = "Proveedores";
            btnProveedores.UseVisualStyleBackColor = false;
            btnProveedores.Click += btnProveedores_Click;
            // 
            // btnInventario
            // 
            btnInventario.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnInventario.BackColor = Color.FromArgb(0, 150, 136);
            btnInventario.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnInventario.ForeColor = Color.White;
            btnInventario.Location = new Point(61, 227);
            btnInventario.Name = "btnInventario";
            btnInventario.Size = new Size(94, 29);
            btnInventario.TabIndex = 1;
            btnInventario.Text = "Inventario";
            btnInventario.UseVisualStyleBackColor = false;
            btnInventario.Click += btnInventario_Click;
            // 
            // btnVentas
            // 
            btnVentas.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnVentas.BackColor = Color.FromArgb(0, 150, 136);
            btnVentas.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVentas.ForeColor = Color.White;
            btnVentas.Location = new Point(61, 142);
            btnVentas.Name = "btnVentas";
            btnVentas.Size = new Size(94, 29);
            btnVentas.TabIndex = 0;
            btnVentas.Text = "Ventas";
            btnVentas.UseVisualStyleBackColor = false;
            btnVentas.Click += btnVentas_Click;
            // 
            // pnlLogo
            // 
            pnlLogo.Controls.Add(pictureBox1);
            pnlLogo.Dock = DockStyle.Top;
            pnlLogo.Location = new Point(0, 0);
            pnlLogo.Name = "pnlLogo";
            pnlLogo.Size = new Size(220, 75);
            pnlLogo.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(220, 75);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(btnCerrarHijo);
            pnlHeader.Controls.Add(lblTitulo);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(220, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(862, 75);
            pnlHeader.TabIndex = 1;
            // 
            // btnCerrarHijo
            // 
            btnCerrarHijo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCerrarHijo.Location = new Point(756, 30);
            btnCerrarHijo.Name = "btnCerrarHijo";
            btnCerrarHijo.Size = new Size(94, 29);
            btnCerrarHijo.TabIndex = 0;
            btnCerrarHijo.Text = "x";
            btnCerrarHijo.UseVisualStyleBackColor = true;
            btnCerrarHijo.Visible = false;
            btnCerrarHijo.Click += btnCerrarHijo_Click;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(381, 18);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(0, 41);
            lblTitulo.TabIndex = 0;
            // 
            // pnlEscritorio
            // 
            pnlEscritorio.BackColor = Color.FromArgb(240, 242, 245);
            pnlEscritorio.Dock = DockStyle.Fill;
            pnlEscritorio.Location = new Point(220, 75);
            pnlEscritorio.Name = "pnlEscritorio";
            pnlEscritorio.Size = new Size(862, 578);
            pnlEscritorio.TabIndex = 2;
            // 
            // FrmMenu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CausesValidation = false;
            ClientSize = new Size(1082, 653);
            Controls.Add(pnlEscritorio);
            Controls.Add(pnlHeader);
            Controls.Add(pnlLateral);
            MinimumSize = new Size(1100, 700);
            Name = "FrmMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Menu Principal";
            Load += FrmMenu_Load;
            pnlLateral.ResumeLayout(false);
            pnlLogo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlLateral;
        private Panel pnlHeader;
        private Panel pnlEscritorio;
        private Panel pnlLogo;
        private PictureBox pictureBox1;
        private Button btnProveedores;
        private Button btnInventario;
        private Button btnVentas;
        private Button btnReportes;
        private Button btnGastos;
        private Label lblTitulo;
        private Button btnCerrarHijo;
    }
}