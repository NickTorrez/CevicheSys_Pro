namespace CevicheSys_Pro.UI.Catalogs
{
    partial class FrmExpense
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
            gbGatos = new GroupBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            cmbCategoria = new ComboBox();
            dtpFecha = new DateTimePicker();
            numMonto = new NumericUpDown();
            txtDescripcion = new TextBox();
            flowLayoutPanel1 = new FlowLayoutPanel();
            btnGuardar = new Button();
            btnLimpiar = new Button();
            dgvGastos = new DataGridView();
            gbGatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numMonto).BeginInit();
            flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGastos).BeginInit();
            SuspendLayout();
            // 
            // gbGatos
            // 
            gbGatos.BackColor = Color.White;
            gbGatos.Controls.Add(label4);
            gbGatos.Controls.Add(label3);
            gbGatos.Controls.Add(label2);
            gbGatos.Controls.Add(label1);
            gbGatos.Controls.Add(cmbCategoria);
            gbGatos.Controls.Add(dtpFecha);
            gbGatos.Controls.Add(numMonto);
            gbGatos.Controls.Add(txtDescripcion);
            gbGatos.Dock = DockStyle.Top;
            gbGatos.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbGatos.Location = new Point(0, 0);
            gbGatos.Name = "gbGatos";
            gbGatos.Size = new Size(800, 180);
            gbGatos.TabIndex = 0;
            gbGatos.TabStop = false;
            gbGatos.Text = "Registro de Gastos Operativos";
            gbGatos.Enter += gbGatos_Enter;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(355, 44);
            label4.Name = "label4";
            label4.Size = new Size(76, 20);
            label4.TabIndex = 7;
            label4.Text = "Categoria";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(48, 143);
            label3.Name = "label3";
            label3.Size = new Size(49, 20);
            label3.TabIndex = 6;
            label3.Text = "Fecha";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(48, 91);
            label2.Name = "label2";
            label2.Size = new Size(56, 20);
            label2.TabIndex = 5;
            label2.Text = "Monto";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(42, 44);
            label1.Name = "label1";
            label1.Size = new Size(90, 20);
            label1.TabIndex = 4;
            label1.Text = "Descripcion";
            // 
            // cmbCategoria
            // 
            cmbCategoria.FormattingEnabled = true;
            cmbCategoria.Location = new Point(435, 41);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(151, 28);
            cmbCategoria.TabIndex = 3;
            // 
            // dtpFecha
            // 
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(135, 138);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(150, 27);
            dtpFecha.TabIndex = 2;
            // 
            // numMonto
            // 
            numMonto.DecimalPlaces = 2;
            numMonto.Location = new Point(135, 89);
            numMonto.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numMonto.Name = "numMonto";
            numMonto.Size = new Size(150, 27);
            numMonto.TabIndex = 1;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(135, 41);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(150, 27);
            txtDescripcion.TabIndex = 0;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = SystemColors.ButtonFace;
            flowLayoutPanel1.Controls.Add(btnGuardar);
            flowLayoutPanel1.Controls.Add(btnLimpiar);
            flowLayoutPanel1.Dock = DockStyle.Top;
            flowLayoutPanel1.FlowDirection = FlowDirection.RightToLeft;
            flowLayoutPanel1.Location = new Point(0, 180);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(800, 40);
            flowLayoutPanel1.TabIndex = 8;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.Teal;
            btnGuardar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(703, 3);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(94, 29);
            btnGuardar.TabIndex = 0;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.Gray;
            btnLimpiar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(603, 3);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(94, 29);
            btnLimpiar.TabIndex = 1;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // dgvGastos
            // 
            dgvGastos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGastos.Dock = DockStyle.Fill;
            dgvGastos.Location = new Point(0, 220);
            dgvGastos.Name = "dgvGastos";
            dgvGastos.RowHeadersWidth = 51;
            dgvGastos.Size = new Size(800, 230);
            dgvGastos.TabIndex = 9;
            // 
            // FrmExpense
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvGastos);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(gbGatos);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmExpense";
            Text = "FrmExpense";
            Load += FrmExpense_Load;
            gbGatos.ResumeLayout(false);
            gbGatos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numMonto).EndInit();
            flowLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvGastos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gbGatos;
        private DateTimePicker dtpFecha;
        private NumericUpDown numMonto;
        private TextBox txtDescripcion;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private ComboBox cmbCategoria;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button btnGuardar;
        private Button btnLimpiar;
        private DataGridView dgvGastos;
    }
}