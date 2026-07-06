namespace avance_proyecto
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            panelLateral = new Panel();
            button6 = new Button();
            button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            label16 = new Label();
            label14 = new Label();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            lblGestion = new Label();
            panelCampos = new Panel();
            txtDescripcion = new TextBox();
            label3 = new Label();
            txtNombre = new TextBox();
            label2 = new Label();
            panelBotones = new Panel();
            btnEliminar = new Button();
            btnEditar = new Button();
            btnCrear = new Button();
            lblListaCategorias = new Label();
            dgvCategorias = new DataGridView();
            lblFiltrar = new Label();
            cmbCategorias = new ComboBox();
            dgvProductos = new DataGridView();
            panelLateral.SuspendLayout();
            panelCampos.SuspendLayout();
            panelBotones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategorias).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            SuspendLayout();
            // 
            // panelLateral
            // 
            panelLateral.BackColor = Color.FromArgb(0, 0, 128);
            panelLateral.Controls.Add(button6);
            panelLateral.Controls.Add(button5);
            panelLateral.Controls.Add(button4);
            panelLateral.Controls.Add(button3);
            panelLateral.Controls.Add(button2);
            panelLateral.Controls.Add(button1);
            panelLateral.Controls.Add(label16);
            panelLateral.Controls.Add(label14);
            panelLateral.Controls.Add(label12);
            panelLateral.Controls.Add(label11);
            panelLateral.Controls.Add(label10);
            panelLateral.Controls.Add(label9);
            panelLateral.Controls.Add(label8);
            panelLateral.Dock = DockStyle.Left;
            panelLateral.Location = new Point(0, 0);
            panelLateral.Name = "panelLateral";
            panelLateral.Size = new Size(240, 780);
            panelLateral.TabIndex = 0;
            // 
            // button6
            // 
            button6.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic);
            button6.ImageAlign = ContentAlignment.MiddleLeft;
            button6.Location = new Point(3, 561);
            button6.Name = "button6";
            button6.Size = new Size(234, 52);
            button6.TabIndex = 27;
            button6.Text = "DASHBOARD";
            button6.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            button5.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic);
            button5.ImageAlign = ContentAlignment.MiddleLeft;
            button5.Location = new Point(3, 655);
            button5.Name = "button5";
            button5.Size = new Size(234, 52);
            button5.TabIndex = 26;
            button5.Text = "CERRAR SESIÓN";
            button5.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic);
            button4.ImageAlign = ContentAlignment.MiddleLeft;
            button4.Location = new Point(3, 489);
            button4.Name = "button4";
            button4.Size = new Size(234, 52);
            button4.TabIndex = 25;
            button4.Text = "REPORTES";
            button4.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic);
            button3.ImageAlign = ContentAlignment.MiddleLeft;
            button3.Location = new Point(3, 418);
            button3.Name = "button3";
            button3.Size = new Size(234, 52);
            button3.TabIndex = 24;
            button3.Text = "CONTROLES";
            button3.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic);
            button2.ImageAlign = ContentAlignment.MiddleLeft;
            button2.Location = new Point(3, 347);
            button2.Name = "button2";
            button2.Size = new Size(234, 52);
            button2.TabIndex = 23;
            button2.Text = "GESTIONES";
            button2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            button1.ImageAlign = ContentAlignment.MiddleLeft;
            button1.Location = new Point(3, 238);
            button1.Name = "button1";
            button1.Size = new Size(234, 52);
            button1.TabIndex = 22;
            button1.Text = "INICIO";
            button1.UseVisualStyleBackColor = true;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Showcard Gothic", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label16.ForeColor = SystemColors.ButtonFace;
            label16.Location = new Point(3, 607);
            label16.Name = "label16";
            label16.Size = new Size(234, 29);
            label16.TabIndex = 21;
            label16.Text = "_________________";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Showcard Gothic", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.ForeColor = SystemColors.ButtonFace;
            label14.Location = new Point(3, 293);
            label14.Name = "label14";
            label14.Size = new Size(234, 29);
            label14.TabIndex = 20;
            label14.Text = "_________________";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label12.ForeColor = SystemColors.InactiveCaption;
            label12.Location = new Point(60, 183);
            label12.Name = "label12";
            label12.Size = new Size(120, 23);
            label12.TabIndex = 19;
            label12.Text = "NORTHWIND";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold | FontStyle.Italic);
            label11.ForeColor = SystemColors.InactiveCaption;
            label11.Location = new Point(43, 102);
            label11.Name = "label11";
            label11.Size = new Size(148, 28);
            label11.TabIndex = 18;
            label11.Text = " DE SISTEMAS";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold | FontStyle.Italic);
            label10.ForeColor = SystemColors.InactiveCaption;
            label10.Location = new Point(43, 130);
            label10.Name = "label10";
            label10.Size = new Size(155, 28);
            label10.TabIndex = 17;
            label10.Text = "DE SOFTWARE";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold | FontStyle.Italic);
            label9.ForeColor = SystemColors.InactiveCaption;
            label9.Location = new Point(18, 74);
            label9.Name = "label9";
            label9.Size = new Size(206, 28);
            label9.TabIndex = 16;
            label9.Text = "IMPLEMENTACIÓN ";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Showcard Gothic", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = SystemColors.ButtonFace;
            label8.Location = new Point(3, 196);
            label8.Name = "label8";
            label8.Size = new Size(234, 29);
            label8.TabIndex = 15;
            label8.Text = "_________________";
            // 
            // lblGestion
            // 
            lblGestion.AutoSize = true;
            lblGestion.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblGestion.ForeColor = Color.FromArgb(10, 25, 74);
            lblGestion.Location = new Point(530, 20);
            lblGestion.Name = "lblGestion";
            lblGestion.Size = new Size(343, 37);
            lblGestion.TabIndex = 1;
            lblGestion.Text = "GESTIÓN DE CATEGORÍAS";
            // 
            // panelCampos
            // 
            panelCampos.BorderStyle = BorderStyle.FixedSingle;
            panelCampos.Controls.Add(txtDescripcion);
            panelCampos.Controls.Add(label3);
            panelCampos.Controls.Add(txtNombre);
            panelCampos.Controls.Add(label2);
            panelCampos.Location = new Point(265, 75);
            panelCampos.Name = "panelCampos";
            panelCampos.Size = new Size(880, 150);
            panelCampos.TabIndex = 2;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Font = new Font("Segoe UI", 10F);
            txtDescripcion.Location = new Point(510, 30);
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(340, 90);
            txtDescripcion.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(400, 33);
            label3.Name = "label3";
            label3.Size = new Size(102, 23);
            label3.TabIndex = 2;
            label3.Text = "Descripción:";
            // 
            // txtNombre
            // 
            txtNombre.Font = new Font("Segoe UI", 10F);
            txtNombre.Location = new Point(110, 30);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(260, 30);
            txtNombre.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(25, 33);
            label2.Name = "label2";
            label2.Size = new Size(77, 23);
            label2.TabIndex = 0;
            label2.Text = "Nombre:";
            // 
            // panelBotones
            // 
            panelBotones.BorderStyle = BorderStyle.FixedSingle;
            panelBotones.Controls.Add(btnEliminar);
            panelBotones.Controls.Add(btnEditar);
            panelBotones.Controls.Add(btnCrear);
            panelBotones.Location = new Point(265, 245);
            panelBotones.Name = "panelBotones";
            panelBotones.Size = new Size(880, 60);
            panelBotones.TabIndex = 3;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(140, 170, 210);
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(595, 12);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(255, 35);
            btnEliminar.TabIndex = 2;
            btnEliminar.Text = "ELIMINAR";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnEditar
            // 
            btnEditar.BackColor = Color.FromArgb(140, 170, 210);
            btnEditar.FlatStyle = FlatStyle.Flat;
            btnEditar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEditar.ForeColor = Color.White;
            btnEditar.Location = new Point(310, 12);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(255, 35);
            btnEditar.TabIndex = 1;
            btnEditar.Text = "MODIFICAR";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnCrear
            // 
            btnCrear.BackColor = Color.FromArgb(140, 170, 210);
            btnCrear.FlatStyle = FlatStyle.Flat;
            btnCrear.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCrear.ForeColor = Color.White;
            btnCrear.Location = new Point(25, 12);
            btnCrear.Name = "btnCrear";
            btnCrear.Size = new Size(255, 35);
            btnCrear.TabIndex = 0;
            btnCrear.Text = "AGREGAR";
            btnCrear.UseVisualStyleBackColor = false;
            btnCrear.Click += btnCrear_Click;
            // 
            // lblListaCategorias
            // 
            lblListaCategorias.AutoSize = true;
            lblListaCategorias.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblListaCategorias.ForeColor = Color.FromArgb(70, 130, 180);
            lblListaCategorias.Location = new Point(265, 320);
            lblListaCategorias.Name = "lblListaCategorias";
            lblListaCategorias.Size = new Size(191, 28);
            lblListaCategorias.TabIndex = 4;
            lblListaCategorias.Text = "Lista de Categorías";
            lblListaCategorias.Click += lblListaCategorias_Click;
            // 
            // dgvCategorias
            // 
            dgvCategorias.AllowUserToAddRows = false;
            dgvCategorias.AllowUserToDeleteRows = false;
            dgvCategorias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategorias.BackgroundColor = Color.White;
            dgvCategorias.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(0, 0, 128);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvCategorias.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvCategorias.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(30, 144, 255);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvCategorias.DefaultCellStyle = dataGridViewCellStyle2;
            dgvCategorias.EnableHeadersVisualStyles = false;
            dgvCategorias.Location = new Point(265, 355);
            dgvCategorias.Name = "dgvCategorias";
            dgvCategorias.ReadOnly = true;
            dgvCategorias.RowHeadersWidth = 51;
            dgvCategorias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategorias.Size = new Size(880, 160);
            dgvCategorias.TabIndex = 5;
            dgvCategorias.CellClick += dgvCategorias_CellClick;
            // 
            // lblFiltrar
            // 
            lblFiltrar.AutoSize = true;
            lblFiltrar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblFiltrar.ForeColor = Color.FromArgb(70, 130, 180);
            lblFiltrar.Location = new Point(265, 530);
            lblFiltrar.Name = "lblFiltrar";
            lblFiltrar.Size = new Size(305, 28);
            lblFiltrar.TabIndex = 6;
            lblFiltrar.Text = "Filtrar Productos por Categoría";
            // 
            // cmbCategorias
            // 
            cmbCategorias.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategorias.Font = new Font("Segoe UI", 10F);
            cmbCategorias.FormattingEnabled = true;
            cmbCategorias.Location = new Point(575, 529);
            cmbCategorias.Name = "cmbCategorias";
            cmbCategorias.Size = new Size(220, 31);
            cmbCategorias.TabIndex = 7;
            cmbCategorias.SelectedIndexChanged += cmbCategorias_SelectedIndexChanged;
            // 
            // dgvProductos
            // 
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.AllowUserToDeleteRows = false;
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductos.BackgroundColor = Color.White;
            dgvProductos.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(0, 0, 128);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvProductos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Window;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(30, 144, 255);
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvProductos.DefaultCellStyle = dataGridViewCellStyle4;
            dgvProductos.EnableHeadersVisualStyles = false;
            dgvProductos.Location = new Point(265, 575);
            dgvProductos.Name = "dgvProductos";
            dgvProductos.ReadOnly = true;
            dgvProductos.RowHeadersWidth = 51;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.Size = new Size(880, 180);
            dgvProductos.TabIndex = 8;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 245, 245);
            ClientSize = new Size(1170, 780);
            Controls.Add(dgvProductos);
            Controls.Add(cmbCategorias);
            Controls.Add(lblFiltrar);
            Controls.Add(dgvCategorias);
            Controls.Add(lblListaCategorias);
            Controls.Add(panelBotones);
            Controls.Add(panelCampos);
            Controls.Add(lblGestion);
            Controls.Add(panelLateral);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión de Categorías y Productos";
            Load += Form1_Load;
            panelLateral.ResumeLayout(false);
            panelLateral.PerformLayout();
            panelCampos.ResumeLayout(false);
            panelCampos.PerformLayout();
            panelBotones.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCategorias).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelLateral;
        private Label lblGestion;
        private Panel panelCampos;
        private TextBox txtDescripcion;
        private Label label3;
        private TextBox txtNombre;
        private Label label2;
        private Panel panelBotones;
        private Button btnEliminar;
        private Button btnEditar;
        private Button btnCrear;
        private Label lblListaCategorias;
        private DataGridView dgvCategorias;
        private Label lblFiltrar;
        private ComboBox cmbCategorias;
        private DataGridView dgvProductos;
        private Button button6;
        private Button button5;
        private Button button4;
        private Button button3;
        private Button button2;
        private Button button1;
        private Label label16;
        private Label label14;
        private Label label12;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label label8;
    }
}