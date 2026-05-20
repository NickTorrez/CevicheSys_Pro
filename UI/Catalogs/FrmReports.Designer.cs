namespace CevicheSys_Pro.UI.Catalogs
{
    partial class FrmReports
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
            gbFiltros = new GroupBox();
            btnGenerar = new Button();
            dtpHasta = new DateTimePicker();
            dtpDesde = new DateTimePicker();
            tableLayoutPanel1 = new TableLayoutPanel();
            lblTotalVentas = new Label();
            lblTotalGastos = new Label();
            lblGanancia = new Label();
            dgvHistorialReportes = new DataGridView();
            gbFiltros.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistorialReportes).BeginInit();
            SuspendLayout();
            // 
            // gbFiltros
            // 
            gbFiltros.Controls.Add(btnGenerar);
            gbFiltros.Controls.Add(dtpHasta);
            gbFiltros.Controls.Add(dtpDesde);
            gbFiltros.Dock = DockStyle.Top;
            gbFiltros.Location = new Point(0, 0);
            gbFiltros.Name = "gbFiltros";
            gbFiltros.Size = new Size(800, 100);
            gbFiltros.TabIndex = 0;
            gbFiltros.TabStop = false;
            gbFiltros.Text = "Filtros de Fecha";
            // 
            // btnGenerar
            // 
            btnGenerar.BackColor = Color.Teal;
            btnGenerar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGenerar.ForeColor = Color.White;
            btnGenerar.Location = new Point(673, 36);
            btnGenerar.Name = "btnGenerar";
            btnGenerar.Size = new Size(101, 35);
            btnGenerar.TabIndex = 2;
            btnGenerar.Text = "Generar";
            btnGenerar.UseVisualStyleBackColor = false;
            btnGenerar.Click += btnGenerar_Click;
            // 
            // dtpHasta
            // 
            dtpHasta.Format = DateTimePickerFormat.Short;
            dtpHasta.Location = new Point(356, 40);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.Size = new Size(250, 27);
            dtpHasta.TabIndex = 1;
            // 
            // dtpDesde
            // 
            dtpDesde.Format = DateTimePickerFormat.Short;
            dtpDesde.Location = new Point(35, 40);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.Size = new Size(250, 27);
            dtpDesde.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = Color.White;
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.Controls.Add(lblTotalVentas, 0, 0);
            tableLayoutPanel1.Controls.Add(lblTotalGastos, 1, 0);
            tableLayoutPanel1.Controls.Add(lblGanancia, 2, 0);
            tableLayoutPanel1.Dock = DockStyle.Top;
            tableLayoutPanel1.Location = new Point(0, 100);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(800, 75);
            tableLayoutPanel1.TabIndex = 1;
            // 
            // lblTotalVentas
            // 
            lblTotalVentas.AutoSize = true;
            lblTotalVentas.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalVentas.ForeColor = Color.Green;
            lblTotalVentas.Location = new Point(3, 0);
            lblTotalVentas.Name = "lblTotalVentas";
            lblTotalVentas.Size = new Size(188, 31);
            lblTotalVentas.TabIndex = 2;
            lblTotalVentas.Text = "Ingresos: C$0.00";
            // 
            // lblTotalGastos
            // 
            lblTotalGastos.AutoSize = true;
            lblTotalGastos.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalGastos.ForeColor = Color.Red;
            lblTotalGastos.Location = new Point(269, 0);
            lblTotalGastos.Name = "lblTotalGastos";
            lblTotalGastos.Size = new Size(175, 31);
            lblTotalGastos.TabIndex = 3;
            lblTotalGastos.Text = "Gastos: C$ 0.00";
            // 
            // lblGanancia
            // 
            lblGanancia.AutoSize = true;
            lblGanancia.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGanancia.ForeColor = Color.Blue;
            lblGanancia.Location = new Point(535, 0);
            lblGanancia.Name = "lblGanancia";
            lblGanancia.Size = new Size(202, 31);
            lblGanancia.TabIndex = 4;
            lblGanancia.Text = "Ganancia: C$ 0.00";
            // 
            // dgvHistorialReportes
            // 
            dgvHistorialReportes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistorialReportes.Dock = DockStyle.Fill;
            dgvHistorialReportes.Location = new Point(0, 175);
            dgvHistorialReportes.Name = "dgvHistorialReportes";
            dgvHistorialReportes.RowHeadersWidth = 51;
            dgvHistorialReportes.Size = new Size(800, 275);
            dgvHistorialReportes.TabIndex = 2;
            // 
            // FrmReports
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvHistorialReportes);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(gbFiltros);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmReports";
            Text = "FrmReports";
            Load += FrmReports_Load;
            gbFiltros.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistorialReportes).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gbFiltros;
        private Button btnGenerar;
        private DateTimePicker dtpHasta;
        private DateTimePicker dtpDesde;
        private TableLayoutPanel tableLayoutPanel1;
        private Label lblTotalVentas;
        private Label lblTotalGastos;
        private Label lblGanancia;
        private DataGridView dgvHistorialReportes;
    }
}