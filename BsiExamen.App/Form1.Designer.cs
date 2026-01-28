namespace BsiExamen.App
{
    partial class frmMain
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
            pnlDatos = new Panel();
            txtId = new TextBox();
            btnEliminar = new Button();
            btnActualizar = new Button();
            btnCancelar = new Button();
            btnGuardar = new Button();
            btnConsultar = new Button();
            btnAgregar = new Button();
            cmbDatos = new ComboBox();
            txtDescripcion = new TextBox();
            txtNombre = new TextBox();
            lblDescripcion = new Label();
            lblNombre = new Label();
            lblDatos = new Label();
            lblId = new Label();
            grdExamenes = new DataGridView();
            pnlDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grdExamenes).BeginInit();
            SuspendLayout();
            // 
            // pnlDatos
            // 
            pnlDatos.Controls.Add(txtId);
            pnlDatos.Controls.Add(btnEliminar);
            pnlDatos.Controls.Add(btnActualizar);
            pnlDatos.Controls.Add(btnCancelar);
            pnlDatos.Controls.Add(btnGuardar);
            pnlDatos.Controls.Add(btnConsultar);
            pnlDatos.Controls.Add(btnAgregar);
            pnlDatos.Controls.Add(cmbDatos);
            pnlDatos.Controls.Add(txtDescripcion);
            pnlDatos.Controls.Add(txtNombre);
            pnlDatos.Controls.Add(lblDescripcion);
            pnlDatos.Controls.Add(lblNombre);
            pnlDatos.Controls.Add(lblDatos);
            pnlDatos.Controls.Add(lblId);
            pnlDatos.Dock = DockStyle.Top;
            pnlDatos.Location = new Point(0, 0);
            pnlDatos.Name = "pnlDatos";
            pnlDatos.Size = new Size(1212, 218);
            pnlDatos.TabIndex = 0;
            // 
            // txtId
            // 
            txtId.Location = new Point(24, 46);
            txtId.Name = "txtId";
            txtId.Size = new Size(125, 27);
            txtId.TabIndex = 5;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(959, 165);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(166, 35);
            btnEliminar.TabIndex = 4;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(787, 165);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(166, 35);
            btnActualizar.TabIndex = 4;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(787, 165);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(166, 35);
            btnCancelar.TabIndex = 4;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(959, 165);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(166, 35);
            btnGuardar.TabIndex = 4;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnConsultar
            // 
            btnConsultar.Location = new Point(443, 165);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(166, 35);
            btnConsultar.TabIndex = 4;
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = true;
            btnConsultar.Click += btnConsultar_Click;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(615, 165);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(166, 35);
            btnAgregar.TabIndex = 4;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // cmbDatos
            // 
            cmbDatos.FormattingEnabled = true;
            cmbDatos.Items.AddRange(new object[] { "Acceso por Librería", "Acceso por Web Service" });
            cmbDatos.Location = new Point(21, 110);
            cmbDatos.Name = "cmbDatos";
            cmbDatos.Size = new Size(295, 28);
            cmbDatos.TabIndex = 3;
            cmbDatos.SelectedIndexChanged += cmbDatos_SelectedIndexChanged;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDescripcion.Location = new Point(359, 110);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(527, 27);
            txtDescripcion.TabIndex = 2;
            // 
            // txtNombre
            // 
            txtNombre.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtNombre.Location = new Point(359, 40);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(527, 27);
            txtNombre.TabIndex = 2;
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(359, 87);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(90, 20);
            lblDescripcion.TabIndex = 1;
            lblDescripcion.Text = "Descripción:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(359, 17);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "Nombre:";
            // 
            // lblDatos
            // 
            lblDatos.AutoSize = true;
            lblDatos.Location = new Point(21, 87);
            lblDatos.Name = "lblDatos";
            lblDatos.Size = new Size(112, 20);
            lblDatos.TabIndex = 0;
            lblDatos.Text = "Acceso a datos:";
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(21, 18);
            lblId.Name = "lblId";
            lblId.Size = new Size(81, 20);
            lblId.TabIndex = 0;
            lblId.Text = "Id Examen:";
            // 
            // grdExamenes
            // 
            grdExamenes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grdExamenes.Dock = DockStyle.Fill;
            grdExamenes.Location = new Point(0, 218);
            grdExamenes.MultiSelect = false;
            grdExamenes.Name = "grdExamenes";
            grdExamenes.ReadOnly = true;
            grdExamenes.RowHeadersWidth = 51;
            grdExamenes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grdExamenes.Size = new Size(1212, 515);
            grdExamenes.TabIndex = 1;
            grdExamenes.SelectionChanged += grdExamenes_SelectionChanged;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1212, 733);
            Controls.Add(grdExamenes);
            Controls.Add(pnlDatos);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bansi Examen";
            WindowState = FormWindowState.Maximized;
            Load += frmMain_Load;
            pnlDatos.ResumeLayout(false);
            pnlDatos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)grdExamenes).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlDatos;
        private DataGridView grdExamenes;
        private TextBox txtDescripcion;
        private TextBox txtNombre;
        private Label lblDescripcion;
        private Label lblNombre;
        private Label lblId;
        private ComboBox cmbDatos;
        private Label lblDatos;
        private TextBox txtId;
        private Button btnEliminar;
        private Button btnActualizar;
        private Button btnConsultar;
        private Button btnAgregar;
        private Button btnCancelar;
        private Button btnGuardar;
    }
}
