using mysqlAsistencia.Clases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace mysqlAsistencia
{
   
    public partial class frmAsistencia : Form
    {
        Datos datos = new Datos();

        public frmAsistencia()
        {
            InitializeComponent();
        }
       

        private void frmAsistencia_Load(object sender, EventArgs e)
        {
            dgvAsistencia.DataSource = new string[,] { { "FUNCIONA" } };
        }

       

        
        private void btnGuardar_Click(object sender, EventArgs e)
        {

        }
    }
}
    