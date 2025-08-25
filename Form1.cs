using System.Windows.Forms;
using Microsoft.Win32.SafeHandles;

namespace Trabajo_Practico_5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void BFoto_Click(object sender, EventArgs e)
        {
            OpenFileDialog OFDFotos = new OpenFileDialog();

            // Subir un nivel desde bin\Debug para llegar a la raíz del proyecto
            string projectPath = Directory.GetParent(Application.StartupPath).Parent.FullName;
            string fotosPath = Path.Combine(projectPath, "Fotos");

            OFDFotos.InitialDirectory = fotosPath;

            if (OFDFotos.ShowDialog() == DialogResult.OK)
            {
                TBFotoPath.Text = OFDFotos.FileName;
                PBFoto.Image = Image.FromFile(OFDFotos.FileName);
                PBFoto.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        private void TBNombre_TextChanged(object sender, EventArgs e)
        {
            TextBox tb = sender as TextBox;
            if (tb.Text.Length > 0)
            {
                // Guardar la posición del cursor
                int cursorPosition = tb.SelectionStart;

                // Formatear el texto: primera letra mayúscula, resto minúsculas
                string formattedText = char.ToUpper(tb.Text[0]) + tb.Text.Substring(1).ToLower();

                // Solo actualizar si el texto cambió para evitar bucle infinito
                if (tb.Text != formattedText)
                {
                    tb.Text = formattedText;
                    // Restaurar la posición del cursor
                    tb.SelectionStart = cursorPosition;
                }
            }
        }

        private void TBApellido_TextChanged(object sender, EventArgs e)
        {
            TextBox tb = sender as TextBox;
            if (tb.Text.Length > 0)
            {
                // Guardar la posición del cursor
                int cursorPosition = tb.SelectionStart;

                // Formatear el texto: primera letra mayúscula, resto minúsculas
                string formattedText = char.ToUpper(tb.Text[0]) + tb.Text.Substring(1).ToLower();

                // Solo actualizar si el texto cambió para evitar bucle infinito
                if (tb.Text != formattedText)
                {
                    tb.Text = formattedText;
                    // Restaurar la posición del cursor
                    tb.SelectionStart = cursorPosition;
                }
            }
        }

        private void BAgregar_Click(object sender, EventArgs e)
        {
            // Validar campos vacíos
            if (string.IsNullOrWhiteSpace(TBNombre.Text) ||
                string.IsNullOrWhiteSpace(TBApellido.Text) ||
                string.IsNullOrWhiteSpace(TBSaldo.Text) ||
                PBFoto.Image == null ||
                string.IsNullOrWhiteSpace(TBFotoPath.Text))
            {
                MessageBox.Show("Por favor, completa todos los campos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar que nombre y apellido contengan solo letras
            if (!System.Text.RegularExpressions.Regex.IsMatch(TBNombre.Text, @"^[a-zA-Z]+$"))
            {
                MessageBox.Show("El nombre solo puede contener letras.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(TBApellido.Text, @"^[a-zA-Z]+$"))
            {
                MessageBox.Show("El apellido solo puede contener letras.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar que el saldo sea un numero valido y mayor o igual a 0
            if (!int.TryParse(TBSaldo.Text, out int saldo) || saldo < 0)
            {
                MessageBox.Show("El saldo debe ser un número válido mayor o igual a 0.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Capturar datos del formulario
            string nombre = TBNombre.Text;
            string apellido = TBApellido.Text;
            DateTime fechaNacimiento = DTPFecha.Value;
            string sexo = RBHombre.Checked ? "Hombre" : "Mujer";
            Image foto = PBFoto.Image;
            string fotoPath = TBFotoPath.Text;

            // Agregar fila al DataGridView
            int rowIndex = DGV.Rows.Add(); // agregamos fila vacía
            DataGridViewRow row = DGV.Rows[rowIndex]; // obtenemos la fila recién agregada

            row.Cells["DGVNombre"].Value = nombre; // asignamos el nombre a su respectiva celda
            row.Cells["DGVApellido"].Value = apellido; // asignamos el apellido a su respectiva celda
            row.Cells["DGVFechaNacimiento"].Value = fechaNacimiento.ToShortDateString(); // asignamos la fecha a su respectiva celda
            row.Cells["DGVSexo"].Value = sexo;  // asignamos el sexo a su respectiva celda
            row.Cells["DGVEliminar"].Value = null; //  asignamos null a la celda eliminar para que muestre el botón
            row.Cells["DGVSaldo"].Value = saldo;   // asignamos el saldo a su respectiva celda
            row.Cells["DGVFoto"].Value = foto; //asignamos la foto a su respectiva celda
            row.Cells["DGVRuta"].Value = fotoPath; //asignamos la ruta de la foto a su respectiva celda

            if (saldo <= 50)
            {
                row.DefaultCellStyle.BackColor = Color.Red;
                row.DefaultCellStyle.ForeColor = Color.White; // opcional
            }
        }

        private void DGV_EliminarClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Asegurarse de que no sea el encabezado
            {
                if (DGV.Columns[e.ColumnIndex].Name == "DGVEliminar") // Verificar si la columna es la de eliminar
                {

                    DialogResult resultado = MessageBox.Show( // Mensaje de confirmación
                        "¿Seguro que deseas eliminar este registro?",
                        "Confirmar eliminación",
                        MessageBoxButtons.YesNo, // Opciones Yes y No
                        MessageBoxIcon.Warning // Icono de advertencia
                    );

                    // Solo eliminamos si el usuario hace clic en Yes 
                    if (resultado == DialogResult.Yes) // Si el usuario confirma
                    {
                        DGV.Rows.RemoveAt(e.RowIndex); // Eliminar la fila
                    }
                }
            }
        }

        private void DGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Asegurarse de que no sea el encabezado
            {
                string sexo = DGV.Rows[e.RowIndex].Cells["DGVSexo"].Value.ToString();

                if (sexo == "Hombre")
                {
                    RBHombre.Checked = true;
                    RBMujer.Checked = false;
                }
                else if (sexo == "Mujer")
                {
                    RBMujer.Checked = true;
                    RBHombre.Checked = false;

                }
                Image foto = (Image)DGV.Rows[e.RowIndex].Cells["DGVFoto"].Value;
                PBFoto.Image = foto;
                PBFoto.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }
    }
}
