namespace Trabajo_Practico_5
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            TBNombre = new TextBox();
            TBApellido = new TextBox();
            RBHombre = new RadioButton();
            RBMujer = new RadioButton();
            TBSaldo = new TextBox();
            TBFotoPath = new TextBox();
            BFoto = new Button();
            LNombre = new Label();
            LApellido = new Label();
            LFechaNacimiento = new Label();
            LSexo = new Label();
            LSaldo = new Label();
            BAgregar = new Button();
            PBFoto = new PictureBox();
            DGV = new DataGridView();
            DGVNombre = new DataGridViewTextBoxColumn();
            DGVApellido = new DataGridViewTextBoxColumn();
            DGVFechaNacimiento = new DataGridViewTextBoxColumn();
            DGVSexo = new DataGridViewTextBoxColumn();
            DGVEliminar = new DataGridViewButtonColumn();
            DGVSaldo = new DataGridViewTextBoxColumn();
            DGVFoto = new DataGridViewImageColumn();
            DGVRuta = new DataGridViewTextBoxColumn();
            PanelForm = new Panel();
            DTPFecha = new DateTimePicker();
            OFDFotos = new OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)PBFoto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DGV).BeginInit();
            PanelForm.SuspendLayout();
            SuspendLayout();
            // 
            // TBNombre
            // 
            TBNombre.Font = new Font("Calibri", 9.75F);
            TBNombre.Location = new Point(129, 31);
            TBNombre.Name = "TBNombre";
            TBNombre.Size = new Size(327, 23);
            TBNombre.TabIndex = 0;
            TBNombre.TextChanged += TBNombre_TextChanged;
            // 
            // TBApellido
            // 
            TBApellido.Font = new Font("Calibri", 9.75F);
            TBApellido.Location = new Point(129, 69);
            TBApellido.Name = "TBApellido";
            TBApellido.Size = new Size(327, 23);
            TBApellido.TabIndex = 1;
            TBApellido.TextChanged += TBApellido_TextChanged;
            // 
            // RBHombre
            // 
            RBHombre.BackColor = Color.Transparent;
            RBHombre.Font = new Font("Segoe Print", 13F);
            RBHombre.ForeColor = Color.White;
            RBHombre.Location = new Point(108, 141);
            RBHombre.Name = "RBHombre";
            RBHombre.Size = new Size(118, 40);
            RBHombre.TabIndex = 3;
            RBHombre.TabStop = true;
            RBHombre.Text = "Hombre";
            RBHombre.UseVisualStyleBackColor = false;
            // 
            // RBMujer
            // 
            RBMujer.AutoSize = true;
            RBMujer.BackColor = Color.Transparent;
            RBMujer.Font = new Font("Segoe Print", 13F);
            RBMujer.ForeColor = Color.White;
            RBMujer.Location = new Point(232, 141);
            RBMujer.Name = "RBMujer";
            RBMujer.Size = new Size(84, 35);
            RBMujer.TabIndex = 4;
            RBMujer.Text = "Mujer";
            RBMujer.UseVisualStyleBackColor = false;
            // 
            // TBSaldo
            // 
            TBSaldo.Font = new Font("Calibri", 9.75F);
            TBSaldo.Location = new Point(129, 200);
            TBSaldo.Name = "TBSaldo";
            TBSaldo.Size = new Size(327, 23);
            TBSaldo.TabIndex = 5;
            // 
            // TBFotoPath
            // 
            TBFotoPath.Font = new Font("Calibri", 9.75F);
            TBFotoPath.Location = new Point(129, 237);
            TBFotoPath.Name = "TBFotoPath";
            TBFotoPath.Size = new Size(327, 23);
            TBFotoPath.TabIndex = 7;
            // 
            // BFoto
            // 
            BFoto.Font = new Font("Calibri", 10F);
            BFoto.Location = new Point(17, 231);
            BFoto.Name = "BFoto";
            BFoto.Size = new Size(78, 28);
            BFoto.TabIndex = 6;
            BFoto.Text = "Foto";
            BFoto.UseVisualStyleBackColor = true;
            BFoto.Click += BFoto_Click;
            // 
            // LNombre
            // 
            LNombre.AutoSize = true;
            LNombre.BackColor = Color.Transparent;
            LNombre.Font = new Font("Segoe Print", 15.75F);
            LNombre.ForeColor = SystemColors.Control;
            LNombre.Location = new Point(17, 18);
            LNombre.Name = "LNombre";
            LNombre.Size = new Size(106, 36);
            LNombre.TabIndex = 7;
            LNombre.Text = "Nombre:";
            LNombre.TextAlign = ContentAlignment.MiddleRight;
            // 
            // LApellido
            // 
            LApellido.AutoSize = true;
            LApellido.BackColor = Color.Transparent;
            LApellido.Font = new Font("Segoe Print", 15.75F);
            LApellido.ForeColor = SystemColors.Control;
            LApellido.Location = new Point(17, 56);
            LApellido.Name = "LApellido";
            LApellido.Size = new Size(106, 36);
            LApellido.TabIndex = 6;
            LApellido.Text = "Apellido:";
            LApellido.TextAlign = ContentAlignment.MiddleRight;
            // 
            // LFechaNacimiento
            // 
            LFechaNacimiento.AutoSize = true;
            LFechaNacimiento.BackColor = Color.Transparent;
            LFechaNacimiento.Font = new Font("Segoe Print", 15.75F);
            LFechaNacimiento.ForeColor = SystemColors.Control;
            LFechaNacimiento.Location = new Point(17, 98);
            LFechaNacimiento.Name = "LFechaNacimiento";
            LFechaNacimiento.Size = new Size(209, 36);
            LFechaNacimiento.TabIndex = 5;
            LFechaNacimiento.Text = "Fecha Nacimiento:";
            LFechaNacimiento.TextAlign = ContentAlignment.MiddleRight;
            // 
            // LSexo
            // 
            LSexo.AutoSize = true;
            LSexo.BackColor = Color.Transparent;
            LSexo.Font = new Font("Segoe Print", 15.75F);
            LSexo.ForeColor = SystemColors.Control;
            LSexo.Location = new Point(17, 141);
            LSexo.Name = "LSexo";
            LSexo.Size = new Size(68, 36);
            LSexo.TabIndex = 4;
            LSexo.Text = "Sexo:";
            LSexo.TextAlign = ContentAlignment.MiddleRight;
            // 
            // LSaldo
            // 
            LSaldo.AutoSize = true;
            LSaldo.BackColor = Color.Transparent;
            LSaldo.Font = new Font("Segoe Print", 15.75F);
            LSaldo.ForeColor = SystemColors.Control;
            LSaldo.Location = new Point(17, 187);
            LSaldo.Name = "LSaldo";
            LSaldo.Size = new Size(78, 36);
            LSaldo.TabIndex = 13;
            LSaldo.Text = "Saldo:";
            LSaldo.TextAlign = ContentAlignment.MiddleRight;
            // 
            // BAgregar
            // 
            BAgregar.Font = new Font("Calibri", 10F);
            BAgregar.Image = Properties.Resources.disk_guardar;
            BAgregar.ImageAlign = ContentAlignment.MiddleLeft;
            BAgregar.Location = new Point(208, 264);
            BAgregar.Name = "BAgregar";
            BAgregar.Size = new Size(104, 52);
            BAgregar.TabIndex = 8;
            BAgregar.Text = "Agregar";
            BAgregar.TextAlign = ContentAlignment.MiddleRight;
            BAgregar.UseVisualStyleBackColor = true;
            BAgregar.Click += BAgregar_Click;
            // 
            // PBFoto
            // 
            PBFoto.Anchor = AnchorStyles.None;
            PBFoto.BackgroundImageLayout = ImageLayout.Stretch;
            PBFoto.Image = Properties.Resources._360_F_124656969_x3y8YVzvrqFZyv3YLWNo6PJaC88SYxqM;
            PBFoto.Location = new Point(627, 41);
            PBFoto.Name = "PBFoto";
            PBFoto.Size = new Size(269, 313);
            PBFoto.SizeMode = PictureBoxSizeMode.CenterImage;
            PBFoto.TabIndex = 14;
            PBFoto.TabStop = false;
            // 
            // DGV
            // 
            DGV.AllowUserToAddRows = false;
            DGV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGV.Columns.AddRange(new DataGridViewColumn[] { DGVNombre, DGVApellido, DGVFechaNacimiento, DGVSexo, DGVEliminar, DGVSaldo, DGVFoto, DGVRuta });
            DGV.Location = new Point(54, 402);
            DGV.Name = "DGV";
            DGV.RowTemplate.Height = 100;
            DGV.Size = new Size(902, 254);
            DGV.TabIndex = 1;
            DGV.CellClick += DGV_CellClick;
            DGV.CellContentClick += DGV_EliminarClick;
            // 
            // DGVNombre
            // 
            DGVNombre.HeaderText = "Nombre";
            DGVNombre.Name = "DGVNombre";
            // 
            // DGVApellido
            // 
            DGVApellido.HeaderText = "Apellido";
            DGVApellido.Name = "DGVApellido";
            // 
            // DGVFechaNacimiento
            // 
            DGVFechaNacimiento.HeaderText = "Fecha Nacimiento";
            DGVFechaNacimiento.Name = "DGVFechaNacimiento";
            // 
            // DGVSexo
            // 
            DGVSexo.HeaderText = "Sexo";
            DGVSexo.Name = "DGVSexo";
            // 
            // DGVEliminar
            // 
            DGVEliminar.HeaderText = "Eliminar";
            DGVEliminar.Name = "DGVEliminar";
            DGVEliminar.Resizable = DataGridViewTriState.True;
            DGVEliminar.SortMode = DataGridViewColumnSortMode.Automatic;
            DGVEliminar.Text = "Eliminar";
            DGVEliminar.UseColumnTextForButtonValue = true;
            // 
            // DGVSaldo
            // 
            DGVSaldo.HeaderText = "Saldo";
            DGVSaldo.Name = "DGVSaldo";
            // 
            // DGVFoto
            // 
            DGVFoto.FillWeight = 400F;
            DGVFoto.HeaderText = "Foto";
            DGVFoto.ImageLayout = DataGridViewImageCellLayout.Stretch;
            DGVFoto.Name = "DGVFoto";
            DGVFoto.Resizable = DataGridViewTriState.True;
            DGVFoto.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // DGVRuta
            // 
            DGVRuta.HeaderText = "Ruta";
            DGVRuta.Name = "DGVRuta";
            // 
            // PanelForm
            // 
            PanelForm.AutoSize = true;
            PanelForm.BackColor = SystemColors.Desktop;
            PanelForm.BackgroundImage = (Image)resources.GetObject("PanelForm.BackgroundImage");
            PanelForm.BackgroundImageLayout = ImageLayout.Stretch;
            PanelForm.Controls.Add(DTPFecha);
            PanelForm.Controls.Add(TBApellido);
            PanelForm.Controls.Add(TBNombre);
            PanelForm.Controls.Add(BAgregar);
            PanelForm.Controls.Add(RBHombre);
            PanelForm.Controls.Add(LSaldo);
            PanelForm.Controls.Add(RBMujer);
            PanelForm.Controls.Add(LSexo);
            PanelForm.Controls.Add(TBSaldo);
            PanelForm.Controls.Add(LFechaNacimiento);
            PanelForm.Controls.Add(TBFotoPath);
            PanelForm.Controls.Add(LApellido);
            PanelForm.Controls.Add(BFoto);
            PanelForm.Controls.Add(LNombre);
            PanelForm.Font = new Font("Calibri", 8.25F);
            PanelForm.Location = new Point(86, 23);
            PanelForm.Name = "PanelForm";
            PanelForm.Size = new Size(498, 348);
            PanelForm.TabIndex = 0;
            // 
            // DTPFecha
            // 
            DTPFecha.Font = new Font("Calibri", 11F);
            DTPFecha.Format = DateTimePickerFormat.Short;
            DTPFecha.Location = new Point(232, 108);
            DTPFecha.Margin = new Padding(0);
            DTPFecha.Name = "DTPFecha";
            DTPFecha.Size = new Size(97, 25);
            DTPFecha.TabIndex = 2;
            DTPFecha.Value = new DateTime(2025, 8, 25, 15, 24, 0, 0);
            // 
            // OFDFotos
            // 
            OFDFotos.FileName = "openFileDialog1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources._3d_geometric_abstract_hexagonal_background;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1012, 712);
            Controls.Add(PanelForm);
            Controls.Add(DGV);
            Controls.Add(PBFoto);
            Name = "Form1";
            Text = "Formulario con DataGrid";
            ((System.ComponentModel.ISupportInitialize)PBFoto).EndInit();
            ((System.ComponentModel.ISupportInitialize)DGV).EndInit();
            PanelForm.ResumeLayout(false);
            PanelForm.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox TBNombre;
        private TextBox TBApellido;
        private RadioButton RBHombre;
        private RadioButton RBMujer;
        private TextBox TBSaldo;
        private TextBox TBFotoPath;
        private Button BFoto;
        private Label LNombre;
        private Label LApellido;
        private Label LFechaNacimiento;
        private Label LSexo;
        private Label LSaldo;
        private Button BAgregar;
        private PictureBox PBFoto;
        private DataGridView DGV;
        private Panel PanelForm;
        private DateTimePicker DTPFecha;
        private OpenFileDialog OFDFotos;
        private DataGridViewTextBoxColumn DGVNombre;
        private DataGridViewTextBoxColumn DGVApellido;
        private DataGridViewTextBoxColumn DGVFechaNacimiento;
        private DataGridViewTextBoxColumn DGVSexo;
        private DataGridViewButtonColumn DGVEliminar;
        private DataGridViewTextBoxColumn DGVSaldo;
        private DataGridViewImageColumn DGVFoto;
        private DataGridViewTextBoxColumn DGVRuta;
    }
}
