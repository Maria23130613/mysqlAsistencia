namespace mysqlAsistencia
{
    partial class frmRegistro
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
            label1 = new Label();
            txbNombre = new TextBox();
            label2 = new Label();
            txbNControl = new TextBox();
            btnInsertar = new Button();
            splitContainer1 = new SplitContainer();
            btnImportar = new Button();
            dgvAlumnos = new DataGridView();
            ofdExcel = new OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAlumnos).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(16, 10);
            label1.Name = "label1";
            label1.Size = new Size(120, 20);
            label1.TabIndex = 0;
            label1.Text = "Nombre Alumno";
            // 
            // txbNombre
            // 
            txbNombre.Location = new Point(152, 10);
            txbNombre.Name = "txbNombre";
            txbNombre.Size = new Size(380, 27);
            txbNombre.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(18, 66);
            label2.Name = "label2";
            label2.Size = new Size(85, 20);
            label2.TabIndex = 2;
            label2.Text = "No. Control";
            // 
            // txbNControl
            // 
            txbNControl.Location = new Point(118, 66);
            txbNControl.Name = "txbNControl";
            txbNControl.Size = new Size(239, 27);
            txbNControl.TabIndex = 3;
            // 
            // btnInsertar
            // 
            btnInsertar.Location = new Point(406, 66);
            btnInsertar.Name = "btnInsertar";
            btnInsertar.Size = new Size(94, 29);
            btnInsertar.TabIndex = 4;
            btnInsertar.Text = "Insertar";
            btnInsertar.UseVisualStyleBackColor = true;
            btnInsertar.Click += btnInsertar_Click;
            // 
            // splitContainer1
            // 
            splitContainer1.Location = new Point(3, 12);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(btnImportar);
            splitContainer1.Panel1.Controls.Add(label1);
            splitContainer1.Panel1.Controls.Add(btnInsertar);
            splitContainer1.Panel1.Controls.Add(txbNombre);
            splitContainer1.Panel1.Controls.Add(txbNControl);
            splitContainer1.Panel1.Controls.Add(label2);
         
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(dgvAlumnos);
            splitContainer1.Size = new Size(823, 481);
            splitContainer1.SplitterDistance = 127;
            splitContainer1.TabIndex = 5;
            // 
            // btnImportar
            // 
            btnImportar.Location = new Point(649, 10);
            btnImportar.Name = "btnImportar";
            btnImportar.Size = new Size(94, 29);
            btnImportar.TabIndex = 5;
            btnImportar.Text = "Importar";
            btnImportar.UseVisualStyleBackColor = true;
            btnImportar.Click += btnImportar_Click;
            // 
            // dgvAlumnos
            // 
            dgvAlumnos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAlumnos.Dock = DockStyle.Fill;
            dgvAlumnos.Location = new Point(0, 0);
            dgvAlumnos.Name = "dgvAlumnos";
            dgvAlumnos.RowHeadersWidth = 51;
            dgvAlumnos.Size = new Size(823, 350);
            dgvAlumnos.TabIndex = 0;
            // 
            // ofdExcel
            // 
            ofdExcel.FileName = "openFileDialog1";
            // 
            // frmRegistro
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(838, 505);
            Controls.Add(splitContainer1);
            Name = "frmRegistro";
            Text = "frmRegistro";
            Load += frmRegistro_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAlumnos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private TextBox txbNombre;
        private Label label2;
        private TextBox txbNControl;
        private Button btnInsertar;
        private SplitContainer splitContainer1;
        private DataGridView dgvAlumnos;
        private Button btnImportar;
        private OpenFileDialog ofdExcel;
    }
}