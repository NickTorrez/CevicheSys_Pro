namespace CevicheSys_Pro.UI.Catalogs
{
    partial class FrmInventory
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
            gbRegistro = new GroupBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            cmbUnidad = new ComboBox();
            numPrecio = new NumericUpDown();
            numMinimo = new NumericUpDown();
            numStock = new NumericUpDown();
            cmbTipo = new ComboBox();
            txtNombre = new TextBox();
            flowLayoutPanel1 = new FlowLayoutPanel();
            btnGuardar = new Button();
            btnLimpiar = new Button();
            dgvInventario = new DataGridView();
            gbRegistro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numPrecio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMinimo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numStock).BeginInit();
            flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInventario).BeginInit();
            SuspendLayout();
            // 
            // gbRegistro
            // 
            gbRegistro.Controls.Add(label6);
            gbRegistro.Controls.Add(label5);
            gbRegistro.Controls.Add(label4);
            gbRegistro.Controls.Add(label3);
            gbRegistro.Controls.Add(label2);
            gbRegistro.Controls.Add(label1);
            gbRegistro.Controls.Add(cmbUnidad);
            gbRegistro.Controls.Add(numPrecio);
            gbRegistro.Controls.Add(numMinimo);
            gbRegistro.Controls.Add(numStock);
            gbRegistro.Controls.Add(cmbTipo);
            gbRegistro.Controls.Add(txtNombre);
            gbRegistro.Controls.Add(flowLayoutPanel1);
            gbRegistro.Dock = DockStyle.Top;
            gbRegistro.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbRegistro.Location = new Point(0, 0);
            gbRegistro.Name = "gbRegistro";
            gbRegistro.Size = new Size(800, 200);
            gbRegistro.TabIndex = 0;
            gbRegistro.TabStop = false;
            gbRegistro.Text = "Registro de Nuevo Insumo";
            gbRegistro.Enter += gbRegistro_Enter;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(453, 165);
            label6.Name = "label6";
            label6.Size = new Size(59, 20);
            label6.TabIndex = 16;
            label6.Text = "Unidad";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(453, 124);
            label5.Name = "label5";
            label5.Size = new Size(52, 20);
            label5.TabIndex = 15;
            label5.Text = "Precio";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(453, 82);
            label4.Name = "label4";
            label4.Size = new Size(101, 20);
            label4.TabIndex = 7;
            label4.Text = "StockMinimo";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(87, 165);
            label3.Name = "label3";
            label3.Size = new Size(47, 20);
            label3.TabIndex = 14;
            label3.Text = "Stock";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(87, 124);
            label2.Name = "label2";
            label2.Size = new Size(76, 20);
            label2.TabIndex = 13;
            label2.Text = "Categoria";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(87, 82);
            label1.Name = "label1";
            label1.Size = new Size(67, 20);
            label1.TabIndex = 12;
            label1.Text = "Nombre";
            // 
            // cmbUnidad
            // 
            cmbUnidad.FormattingEnabled = true;
            cmbUnidad.Location = new Point(559, 162);
            cmbUnidad.Name = "cmbUnidad";
            cmbUnidad.Size = new Size(151, 28);
            cmbUnidad.TabIndex = 11;
            // 
            // numPrecio
            // 
            numPrecio.Location = new Point(560, 121);
            numPrecio.Name = "numPrecio";
            numPrecio.Size = new Size(150, 27);
            numPrecio.TabIndex = 10;
            // 
            // numMinimo
            // 
            numMinimo.Location = new Point(560, 80);
            numMinimo.Name = "numMinimo";
            numMinimo.Size = new Size(150, 27);
            numMinimo.TabIndex = 9;
            // 
            // numStock
            // 
            numStock.Location = new Point(178, 163);
            numStock.Name = "numStock";
            numStock.Size = new Size(150, 27);
            numStock.TabIndex = 7;
            // 
            // cmbTipo
            // 
            cmbTipo.Location = new Point(178, 121);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(151, 28);
            cmbTipo.TabIndex = 8;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(178, 79);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(151, 27);
            txtNombre.TabIndex = 7;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(btnGuardar);
            flowLayoutPanel1.Controls.Add(btnLimpiar);
            flowLayoutPanel1.Dock = DockStyle.Top;
            flowLayoutPanel1.FlowDirection = FlowDirection.RightToLeft;
            flowLayoutPanel1.Location = new Point(3, 23);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Padding = new Padding(10, 5, 20, 0);
            flowLayoutPanel1.Size = new Size(794, 50);
            flowLayoutPanel1.TabIndex = 6;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.Teal;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI Black", 10.2F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(667, 8);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(94, 29);
            btnGuardar.TabIndex = 0;
            btnGuardar.Text = "Guardar";
            btnGuardar.TextAlign = ContentAlignment.TopCenter;
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.Gray;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI Black", 10.2F, FontStyle.Bold);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(567, 8);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(94, 29);
            btnLimpiar.TabIndex = 1;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.TextAlign = ContentAlignment.TopCenter;
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // dgvInventario
            // 
            dgvInventario.BackgroundColor = Color.WhiteSmoke;
            dgvInventario.BorderStyle = BorderStyle.None;
            dgvInventario.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInventario.Dock = DockStyle.Fill;
            dgvInventario.Location = new Point(0, 200);
            dgvInventario.Margin = new Padding(20);
            dgvInventario.Name = "dgvInventario";
            dgvInventario.RowHeadersWidth = 51;
            dgvInventario.Size = new Size(800, 250);
            dgvInventario.TabIndex = 6;
            // 
            // FrmInventory
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvInventario);
            Controls.Add(gbRegistro);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmInventory";
            Text = "Inventario de Insumos";
            Load += FrmInventory_Load;
            gbRegistro.ResumeLayout(false);
            gbRegistro.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numPrecio).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMinimo).EndInit();
            ((System.ComponentModel.ISupportInitialize)numStock).EndInit();
            flowLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvInventario).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gbRegistro;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button btnGuardar;
        private Button btnLimpiar;
        private TextBox txtNombre;
        private DataGridView dgvInventario;
        private NumericUpDown numPrecio;
        private NumericUpDown numMinimo;
        private NumericUpDown numStock;
        private ComboBox cmbTipo;
        private ComboBox cmbUnidad;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
    }
}