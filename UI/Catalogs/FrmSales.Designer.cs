namespace CevicheSys_Pro.UI.Catalogs
{
    partial class FrmSales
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            pnlCatalogo = new Panel();
            flpProductos = new FlowLayoutPanel();
            btnCevicheCP50 = new Button();
            btnCevicheCP100 = new Button();
            btnCevicheCP120 = new Button();
            btnCevicheCP130 = new Button();
            btnCevicheCP150 = new Button();
            btnCevicheCPC50 = new Button();
            btnCevicheCPC100 = new Button();
            btnCevicheCPC120 = new Button();
            btnCevicheCPC130 = new Button();
            btnCevicheCPC150 = new Button();
            btnCevicheCPL50 = new Button();
            btnCevicheCPL100 = new Button();
            btnCevicheCPL120 = new Button();
            btnCevicheCPL130 = new Button();
            btnCevicheCPL150 = new Button();
            pnlFactura = new Panel();
            btnFinalizar = new Button();
            lblTotal = new Label();
            lblTotalTexto = new Label();
            dgvPedido = new DataGridView();
            Producto = new DataGridViewTextBoxColumn();
            Cantidad = new DataGridViewTextBoxColumn();
            Precio = new DataGridViewTextBoxColumn();
            Subtotal = new DataGridViewTextBoxColumn();
            pnlHeaderDetalle = new Panel();
            label1 = new Label();
            pnlCatalogo.SuspendLayout();
            flpProductos.SuspendLayout();
            pnlFactura.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPedido).BeginInit();
            pnlHeaderDetalle.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCatalogo
            // 
            pnlCatalogo.Controls.Add(flpProductos);
            pnlCatalogo.Dock = DockStyle.Left;
            pnlCatalogo.Location = new Point(10, 10);
            pnlCatalogo.Name = "pnlCatalogo";
            pnlCatalogo.Size = new Size(675, 498);
            pnlCatalogo.TabIndex = 1;
            // 
            // flpProductos
            // 
            flpProductos.AutoScroll = true;
            flpProductos.Controls.Add(btnCevicheCP50);
            flpProductos.Controls.Add(btnCevicheCP100);
            flpProductos.Controls.Add(btnCevicheCP120);
            flpProductos.Controls.Add(btnCevicheCP130);
            flpProductos.Controls.Add(btnCevicheCP150);
            flpProductos.Controls.Add(btnCevicheCPC50);
            flpProductos.Controls.Add(btnCevicheCPC100);
            flpProductos.Controls.Add(btnCevicheCPC120);
            flpProductos.Controls.Add(btnCevicheCPC130);
            flpProductos.Controls.Add(btnCevicheCPC150);
            flpProductos.Controls.Add(btnCevicheCPL50);
            flpProductos.Controls.Add(btnCevicheCPL100);
            flpProductos.Controls.Add(btnCevicheCPL120);
            flpProductos.Controls.Add(btnCevicheCPL130);
            flpProductos.Controls.Add(btnCevicheCPL150);
            flpProductos.Dock = DockStyle.Fill;
            flpProductos.Location = new Point(0, 0);
            flpProductos.Name = "flpProductos";
            flpProductos.Padding = new Padding(10);
            flpProductos.Size = new Size(675, 498);
            flpProductos.TabIndex = 0;
            // 
            // btnCevicheCP50
            // 
            btnCevicheCP50.FlatStyle = FlatStyle.Flat;
            btnCevicheCP50.Location = new Point(13, 13);
            btnCevicheCP50.Name = "btnCevicheCP50";
            btnCevicheCP50.Size = new Size(120, 120);
            btnCevicheCP50.TabIndex = 0;
            btnCevicheCP50.Tag = "50";
            btnCevicheCP50.Text = "Ceviche de Camarón y Pescado \\n C$50";
            btnCevicheCP50.TextAlign = ContentAlignment.BottomCenter;
            btnCevicheCP50.UseVisualStyleBackColor = true;
            btnCevicheCP50.Click += AgregarProducto_Click;
            // 
            // btnCevicheCP100
            // 
            btnCevicheCP100.Cursor = Cursors.Hand;
            btnCevicheCP100.FlatStyle = FlatStyle.Flat;
            btnCevicheCP100.Location = new Point(139, 13);
            btnCevicheCP100.Name = "btnCevicheCP100";
            btnCevicheCP100.Size = new Size(120, 120);
            btnCevicheCP100.TabIndex = 1;
            btnCevicheCP100.Tag = "100";
            btnCevicheCP100.Text = "Ceviche de Camarón y Pescado \\n C$100";
            btnCevicheCP100.TextAlign = ContentAlignment.BottomCenter;
            btnCevicheCP100.UseVisualStyleBackColor = true;
            btnCevicheCP100.Click += AgregarProducto_Click;
            // 
            // btnCevicheCP120
            // 
            btnCevicheCP120.FlatStyle = FlatStyle.Flat;
            btnCevicheCP120.Location = new Point(265, 13);
            btnCevicheCP120.Name = "btnCevicheCP120";
            btnCevicheCP120.Size = new Size(120, 120);
            btnCevicheCP120.TabIndex = 2;
            btnCevicheCP120.Tag = "120";
            btnCevicheCP120.Text = "Ceviche de Camarón y Pescado \\n C$120";
            btnCevicheCP120.TextAlign = ContentAlignment.BottomCenter;
            btnCevicheCP120.UseVisualStyleBackColor = true;
            btnCevicheCP120.Click += AgregarProducto_Click;
            // 
            // btnCevicheCP130
            // 
            btnCevicheCP130.FlatStyle = FlatStyle.Flat;
            btnCevicheCP130.Location = new Point(391, 13);
            btnCevicheCP130.Name = "btnCevicheCP130";
            btnCevicheCP130.Size = new Size(120, 120);
            btnCevicheCP130.TabIndex = 3;
            btnCevicheCP130.Tag = "130";
            btnCevicheCP130.Text = "Ceviche de Camarón y Pescado \\n C$130";
            btnCevicheCP130.TextAlign = ContentAlignment.BottomCenter;
            btnCevicheCP130.UseVisualStyleBackColor = true;
            btnCevicheCP130.Click += AgregarProducto_Click;
            // 
            // btnCevicheCP150
            // 
            btnCevicheCP150.FlatStyle = FlatStyle.Flat;
            btnCevicheCP150.Location = new Point(517, 13);
            btnCevicheCP150.Name = "btnCevicheCP150";
            btnCevicheCP150.Size = new Size(120, 120);
            btnCevicheCP150.TabIndex = 4;
            btnCevicheCP150.Tag = "150";
            btnCevicheCP150.Text = "Ceviche de Camarón y Pescado \\n C$150";
            btnCevicheCP150.TextAlign = ContentAlignment.BottomCenter;
            btnCevicheCP150.UseVisualStyleBackColor = true;
            btnCevicheCP150.Click += AgregarProducto_Click;
            // 
            // btnCevicheCPC50
            // 
            btnCevicheCPC50.FlatStyle = FlatStyle.Flat;
            btnCevicheCPC50.Location = new Point(13, 139);
            btnCevicheCPC50.Name = "btnCevicheCPC50";
            btnCevicheCPC50.Size = new Size(120, 155);
            btnCevicheCPC50.TabIndex = 5;
            btnCevicheCPC50.Tag = "50";
            btnCevicheCPC50.Text = "Ceviche de Camarón, Pescado y Concha Negra \\n C$50";
            btnCevicheCPC50.TextAlign = ContentAlignment.BottomCenter;
            btnCevicheCPC50.UseVisualStyleBackColor = true;
            btnCevicheCPC50.Click += AgregarProducto_Click;
            // 
            // btnCevicheCPC100
            // 
            btnCevicheCPC100.FlatStyle = FlatStyle.Flat;
            btnCevicheCPC100.Location = new Point(139, 139);
            btnCevicheCPC100.Name = "btnCevicheCPC100";
            btnCevicheCPC100.Size = new Size(120, 155);
            btnCevicheCPC100.TabIndex = 6;
            btnCevicheCPC100.Tag = "100";
            btnCevicheCPC100.Text = "Ceviche de Camarón, Pescado y Concha Negra \\n C$100";
            btnCevicheCPC100.TextAlign = ContentAlignment.BottomCenter;
            btnCevicheCPC100.UseVisualStyleBackColor = true;
            btnCevicheCPC100.Click += AgregarProducto_Click;
            // 
            // btnCevicheCPC120
            // 
            btnCevicheCPC120.FlatStyle = FlatStyle.Flat;
            btnCevicheCPC120.Location = new Point(265, 139);
            btnCevicheCPC120.Name = "btnCevicheCPC120";
            btnCevicheCPC120.Size = new Size(120, 155);
            btnCevicheCPC120.TabIndex = 7;
            btnCevicheCPC120.Tag = "120";
            btnCevicheCPC120.Text = "Ceviche de Camarón, Pescado y Concha Negra \\n C$120";
            btnCevicheCPC120.TextAlign = ContentAlignment.BottomCenter;
            btnCevicheCPC120.UseVisualStyleBackColor = true;
            btnCevicheCPC120.Click += AgregarProducto_Click;
            // 
            // btnCevicheCPC130
            // 
            btnCevicheCPC130.FlatStyle = FlatStyle.Flat;
            btnCevicheCPC130.Location = new Point(391, 139);
            btnCevicheCPC130.Name = "btnCevicheCPC130";
            btnCevicheCPC130.Size = new Size(120, 155);
            btnCevicheCPC130.TabIndex = 8;
            btnCevicheCPC130.Tag = "130";
            btnCevicheCPC130.Text = "Ceviche de Camarón, Pescado y Concha Negra \\n C$130";
            btnCevicheCPC130.TextAlign = ContentAlignment.BottomCenter;
            btnCevicheCPC130.UseVisualStyleBackColor = true;
            btnCevicheCPC130.Click += AgregarProducto_Click;
            // 
            // btnCevicheCPC150
            // 
            btnCevicheCPC150.FlatStyle = FlatStyle.Flat;
            btnCevicheCPC150.Location = new Point(517, 139);
            btnCevicheCPC150.Name = "btnCevicheCPC150";
            btnCevicheCPC150.Size = new Size(120, 155);
            btnCevicheCPC150.TabIndex = 9;
            btnCevicheCPC150.Tag = "150";
            btnCevicheCPC150.Text = "Ceviche de Camarón, Pescado y Concha Negra \\n C$150";
            btnCevicheCPC150.TextAlign = ContentAlignment.BottomCenter;
            btnCevicheCPC150.UseVisualStyleBackColor = true;
            btnCevicheCPC150.Click += AgregarProducto_Click;
            // 
            // btnCevicheCPL50
            // 
            btnCevicheCPL50.FlatStyle = FlatStyle.Flat;
            btnCevicheCPL50.Location = new Point(13, 300);
            btnCevicheCPL50.Name = "btnCevicheCPL50";
            btnCevicheCPL50.Size = new Size(120, 155);
            btnCevicheCPL50.TabIndex = 10;
            btnCevicheCPL50.Tag = "50";
            btnCevicheCPL50.Text = "Ceviche de Camarón, Pescado y Calamar \\n C$50";
            btnCevicheCPL50.TextAlign = ContentAlignment.BottomCenter;
            btnCevicheCPL50.UseVisualStyleBackColor = true;
            btnCevicheCPL50.Click += AgregarProducto_Click;
            // 
            // btnCevicheCPL100
            // 
            btnCevicheCPL100.FlatStyle = FlatStyle.Flat;
            btnCevicheCPL100.Location = new Point(139, 300);
            btnCevicheCPL100.Name = "btnCevicheCPL100";
            btnCevicheCPL100.Size = new Size(120, 155);
            btnCevicheCPL100.TabIndex = 11;
            btnCevicheCPL100.Tag = "100";
            btnCevicheCPL100.Text = "Ceviche de Camarón, Pescado y Calamar \\n C$100";
            btnCevicheCPL100.TextAlign = ContentAlignment.BottomCenter;
            btnCevicheCPL100.UseVisualStyleBackColor = true;
            btnCevicheCPL100.Click += AgregarProducto_Click;
            // 
            // btnCevicheCPL120
            // 
            btnCevicheCPL120.FlatStyle = FlatStyle.Flat;
            btnCevicheCPL120.Location = new Point(265, 300);
            btnCevicheCPL120.Name = "btnCevicheCPL120";
            btnCevicheCPL120.Size = new Size(120, 155);
            btnCevicheCPL120.TabIndex = 12;
            btnCevicheCPL120.Tag = "120";
            btnCevicheCPL120.Text = "Ceviche de Camarón, Pescado y Calamar \\n C$120";
            btnCevicheCPL120.TextAlign = ContentAlignment.BottomCenter;
            btnCevicheCPL120.UseVisualStyleBackColor = true;
            btnCevicheCPL120.Click += AgregarProducto_Click;
            // 
            // btnCevicheCPL130
            // 
            btnCevicheCPL130.FlatStyle = FlatStyle.Flat;
            btnCevicheCPL130.Location = new Point(391, 300);
            btnCevicheCPL130.Name = "btnCevicheCPL130";
            btnCevicheCPL130.Size = new Size(120, 155);
            btnCevicheCPL130.TabIndex = 13;
            btnCevicheCPL130.Tag = "130";
            btnCevicheCPL130.Text = "Ceviche de Camarón, Pescado y Calamar \\n C$130";
            btnCevicheCPL130.TextAlign = ContentAlignment.BottomCenter;
            btnCevicheCPL130.UseVisualStyleBackColor = true;
            btnCevicheCPL130.Click += AgregarProducto_Click;
            // 
            // btnCevicheCPL150
            // 
            btnCevicheCPL150.FlatStyle = FlatStyle.Flat;
            btnCevicheCPL150.Location = new Point(517, 300);
            btnCevicheCPL150.Name = "btnCevicheCPL150";
            btnCevicheCPL150.Size = new Size(120, 155);
            btnCevicheCPL150.TabIndex = 14;
            btnCevicheCPL150.Tag = "150";
            btnCevicheCPL150.Text = "Ceviche de Camarón, Pescado y Calamar \\n C$150";
            btnCevicheCPL150.TextAlign = ContentAlignment.BottomCenter;
            btnCevicheCPL150.UseVisualStyleBackColor = true;
            btnCevicheCPL150.Click += AgregarProducto_Click;
            // 
            // pnlFactura
            // 
            pnlFactura.BackColor = Color.FromArgb(240, 245, 250);
            pnlFactura.Controls.Add(btnFinalizar);
            pnlFactura.Controls.Add(lblTotal);
            pnlFactura.Controls.Add(lblTotalTexto);
            pnlFactura.Controls.Add(dgvPedido);
            pnlFactura.Controls.Add(pnlHeaderDetalle);
            pnlFactura.Dock = DockStyle.Fill;
            pnlFactura.Location = new Point(685, 10);
            pnlFactura.Name = "pnlFactura";
            pnlFactura.Size = new Size(205, 498);
            pnlFactura.TabIndex = 2;
            // 
            // btnFinalizar
            // 
            btnFinalizar.BackColor = Color.FromArgb(0, 191, 166);
            btnFinalizar.Dock = DockStyle.Bottom;
            btnFinalizar.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFinalizar.ForeColor = Color.White;
            btnFinalizar.Location = new Point(0, 418);
            btnFinalizar.Name = "btnFinalizar";
            btnFinalizar.Size = new Size(205, 80);
            btnFinalizar.TabIndex = 4;
            btnFinalizar.Text = "Finalizar Venta";
            btnFinalizar.UseVisualStyleBackColor = false;
            btnFinalizar.Click += btnFinalizar_Click_1;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.BackColor = Color.White;
            lblTotal.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.ForeColor = Color.ForestGreen;
            lblTotal.Location = new Point(51, 365);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(109, 46);
            lblTotal.TabIndex = 3;
            lblTotal.Text = "$0.00";
            lblTotal.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTotalTexto
            // 
            lblTotalTexto.AutoSize = true;
            lblTotalTexto.BackColor = Color.White;
            lblTotalTexto.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalTexto.Location = new Point(12, 334);
            lblTotalTexto.Name = "lblTotalTexto";
            lblTotalTexto.Size = new Size(185, 31);
            lblTotalTexto.TabIndex = 2;
            lblTotalTexto.Text = "TOTAL A PAGAR";
            // 
            // dgvPedido
            // 
            dgvPedido.AllowUserToAddRows = false;
            dgvPedido.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPedido.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(0, 0, 192);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvPedido.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvPedido.ColumnHeadersHeight = 29;
            dgvPedido.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvPedido.Columns.AddRange(new DataGridViewColumn[] { Producto, Cantidad, Precio, Subtotal });
            dgvPedido.Dock = DockStyle.Fill;
            dgvPedido.EnableHeadersVisualStyles = false;
            dgvPedido.GridColor = Color.LightGray;
            dgvPedido.Location = new Point(0, 40);
            dgvPedido.Name = "dgvPedido";
            dgvPedido.RowHeadersVisible = false;
            dgvPedido.RowHeadersWidth = 51;
            dgvPedido.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPedido.Size = new Size(205, 458);
            dgvPedido.TabIndex = 1;
            dgvPedido.CellDoubleClick += dgvPedido_CellDoubleClick;
            // 
            // Producto
            // 
            Producto.FillWeight = 200F;
            Producto.HeaderText = "Producto";
            Producto.MinimumWidth = 6;
            Producto.Name = "Producto";
            // 
            // Cantidad
            // 
            Cantidad.HeaderText = "Cant";
            Cantidad.MinimumWidth = 6;
            Cantidad.Name = "Cantidad";
            // 
            // Precio
            // 
            Precio.HeaderText = "Precio";
            Precio.MinimumWidth = 6;
            Precio.Name = "Precio";
            // 
            // Subtotal
            // 
            Subtotal.HeaderText = "Subtotal";
            Subtotal.MinimumWidth = 6;
            Subtotal.Name = "Subtotal";
            // 
            // pnlHeaderDetalle
            // 
            pnlHeaderDetalle.Controls.Add(label1);
            pnlHeaderDetalle.Dock = DockStyle.Top;
            pnlHeaderDetalle.Location = new Point(0, 0);
            pnlHeaderDetalle.Name = "pnlHeaderDetalle";
            pnlHeaderDetalle.Size = new Size(205, 40);
            pnlHeaderDetalle.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(4, 8);
            label1.Name = "label1";
            label1.Size = new Size(195, 25);
            label1.TabIndex = 0;
            label1.Text = "DETALLE DEL PEDIDO";
            // 
            // FrmSales
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(900, 518);
            Controls.Add(pnlFactura);
            Controls.Add(pnlCatalogo);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmSales";
            Padding = new Padding(10);
            Text = "Gestión de Pedidos y Venta";
            Load += FrmSales_Load;
            pnlCatalogo.ResumeLayout(false);
            flpProductos.ResumeLayout(false);
            pnlFactura.ResumeLayout(false);
            pnlFactura.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPedido).EndInit();
            pnlHeaderDetalle.ResumeLayout(false);
            pnlHeaderDetalle.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Panel pnlCatalogo;
        private FlowLayoutPanel flpProductos;
        private Button btnCevicheCP50;
        private Panel pnlFactura;
        private DataGridView dgvPedido;
        private Label label1;
        private Label lblTotalTexto;
        private Button btnFinalizar;
        private Label lblTotal;
        private Button btnCevicheCP100;
        private Button btnCevicheCP120;
        private Button btnCevicheCP130;
        private Panel pnlHeaderDetalle;
        private DataGridViewTextBoxColumn Producto;
        private DataGridViewTextBoxColumn Cantidad;
        private DataGridViewTextBoxColumn Precio;
        private DataGridViewTextBoxColumn Subtotal;
        private Button btnCevicheCP150;
        private Button btnCevicheCPC50;
        private Button btnCevicheCPC100;
        private Button btnCevicheCPC120;
        private Button btnCevicheCPC130;
        private Button btnCevicheCPC150;
        private Button btnCevicheCPL50;
        private Button btnCevicheCPL100;
        private Button btnCevicheCPL120;
        private Button btnCevicheCPL130;
        private Button btnCevicheCPL150;
    }
}