using mysqlAsistencia.Clases;
using OfficeOpenXml;
using System.Data;

namespace mysqlAsistencia
{
    public partial class frmRegistro : Form
    {
        Datos datos = new Datos();
        public frmRegistro()
        {

            InitializeComponent();
        }

        private void frmRegistro_Load(object sender, EventArgs e)
        {
            CargarAlumnos();
        }
        private void btnInsertar_Click(object sender, EventArgs e)
        {
            string nombre = txbNombre.Text;
            string noControl = txbNControl.Text;

            string comando = $"INSERT INTO alumnos(nombre, noControl) " +
                             $"VALUES('{nombre}', '{noControl}')";

            datos.ejecutarComando(comando);
            MessageBox.Show("Alumno agregado");
            CargarAlumnos();
        }

        private void CargarAlumnos()
        {
            DataSet ds = datos.ejecutar("SELECT id, nombre, noControl FROM alumnos");

            if (ds != null)
            {
                dgvAlumnos.DataSource = ds.Tables[0];
            }
        }

        private void btnImportar_Click(object sender, EventArgs e)
        {
            string path;
            DialogResult dr = ofdExcel.ShowDialog();

            if (dr == DialogResult.OK)
            {
                path = ofdExcel.FileName;

                ExcelPackage.License.SetNonCommercialPersonal("Jose Luis");

                using (var package = new ExcelPackage(new FileInfo(path)))
                {
                    ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                    int rowCount = worksheet.Dimension.Rows;

                    for (int row = 2; row <= rowCount; row++)
                    {
                        string noControl = worksheet.Cells[row, 1].Value?.ToString();
                        string nombre = worksheet.Cells[row, 2].Value?.ToString();

                        string comando = $"INSERT INTO alumnos(nombre, noControl) " +
                                         $"VALUES('{nombre}','{noControl}')";

                        datos.ejecutarComando(comando);
                    }
                }

                MessageBox.Show("Importación completa");

                CargarAlumnos();
            }
        }
    }
}
