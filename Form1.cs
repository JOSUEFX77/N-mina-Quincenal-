// Programación Básica - Actividad individual: Nómina quincenal
// Estudiante: Josué Rosario | Matrícula: 2026-0506

namespace Nómina_quincenal
{
    public partial class Form1 : Form
    {
        // ===================== CONSTANTES =====================

        // Reglas del cálculo
        const int HORAS_REGULARES = 88;        // horas normales de la quincena
        const double RECARGO_EXTRA = 1.35;     // horas extra se pagan con 35 % adicional
        const double INCENTIVO = 1500;         // incentivo de transporte
        const double AFP = 0.0287;             // tasa AFP (2.87 %)
        const double SFS = 0.0304;             // tasa SFS (3.04 %)

        // Tarifas por hora (RD$)
        const double TARIFA_AUXILIAR = 180;
        const double TARIFA_TECNICO = 250;
        const double TARIFA_SUPERVISOR = 350;
        const double TARIFA_GERENTE = 500;

        // Nombres de los cargos (se usan al cargar el ComboBox y al buscar la tarifa)
        const string CARGO_AUXILIAR = "Auxiliar";
        const string CARGO_TECNICO = "Técnico";
        const string CARGO_SUPERVISOR = "Supervisor";
        const string CARGO_GERENTE = "Gerente";

        // Límites de validación de las horas
        const int HORAS_MIN = 1;
        const int HORAS_MAX = 120;

        // ===================== ACUMULADORES (a nivel de formulario) =====================
        int cantidadEmpleados = 0;
        double totalBruto = 0;
        double totalDeducciones = 0;
        double totalNeto = 0;

        public Form1()
        {
            InitializeComponent();
            // Los eventos Click y Load los conecta el diseñador (Form1.Designer.cs).
            // No se suscriben aquí para que no se ejecuten dos veces.
        }

        // Evento Load: prepara el formulario al iniciar
        private void Form1_Load(object sender, EventArgs e)
        {
            // Cargar los cargos en el ComboBox
            cmbCargo.Items.Clear();
            cmbCargo.Items.Add(CARGO_AUXILIAR);
            cmbCargo.Items.Add(CARGO_TECNICO);
            cmbCargo.Items.Add(CARGO_SUPERVISOR);
            cmbCargo.Items.Add(CARGO_GERENTE);
            cmbCargo.DropDownStyle = ComboBoxStyle.DropDownList; // solo se puede elegir de la lista

            ReiniciarFormulario();
        }

        // Evento del botón Registrar: valida, calcula el neto y lo agrega a la lista
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            // ---- Validaciones ----

            // Nombre no vacío
            if (txtEmpleado.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese el nombre del empleado.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmpleado.Focus();
                return;
            }

            // Contrato seleccionado
            if (rdbFijo.Checked == false && rdbTemporal.Checked == false)
            {
                MessageBox.Show("Seleccione el tipo de contrato.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Cargo seleccionado
            if (cmbCargo.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un cargo.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCargo.Focus();
                return;
            }

            // Horas: deben ser un número entero
            int horas;
            if (int.TryParse(txtHoras.Text, out horas) == false)
            {
                MessageBox.Show("Ingrese las horas trabajadas como un número entero.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoras.Focus();
                return;
            }

            // Horas: rango permitido de 1 a 120
            if (horas < HORAS_MIN || horas > HORAS_MAX)
            {
                MessageBox.Show("Las horas deben estar entre " + HORAS_MIN + " y " + HORAS_MAX + ".",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoras.Focus();
                return;
            }

            // ---- Datos del empleado ----
            string nombre = txtEmpleado.Text.Trim();
            string cargo = cmbCargo.Text;

            // ---- Tarifa según el cargo ----
            double tarifa = 0;

            if (cargo == CARGO_AUXILIAR)
            {
                tarifa = TARIFA_AUXILIAR;
            }
            else if (cargo == CARGO_TECNICO)
            {
                tarifa = TARIFA_TECNICO;
            }
            else if (cargo == CARGO_SUPERVISOR)
            {
                tarifa = TARIFA_SUPERVISOR;
            }
            else if (cargo == CARGO_GERENTE)
            {
                tarifa = TARIFA_GERENTE;
            }

            // ---- Horas regulares y horas extra ----
            int horasRegulares = horas;
            int horasExtra = 0;

            if (horas > HORAS_REGULARES)
            {
                horasRegulares = HORAS_REGULARES;
                horasExtra = horas - HORAS_REGULARES;
            }

            // ---- Cálculos ----
            double salarioRegular = horasRegulares * tarifa;
            double pagoExtra = horasExtra * tarifa * RECARGO_EXTRA;

            // Incentivo de transporte (solo si el CheckBox está marcado)
            double incentivo = 0;
            if (chkTransporte.Checked == true)
            {
                incentivo = INCENTIVO;
            }

            double bruto = salarioRegular + pagoExtra + incentivo;

            // Deducciones: solo contrato Fijo, sobre (regular + extra), sin incentivo
            double deducciones = 0;
            if (rdbFijo.Checked == true)
            {
                deducciones = (salarioRegular + pagoExtra) * (AFP + SFS);
            }

            double neto = bruto - deducciones;

            // ---- Agregar la línea al ListBox ----
            lstNomina.Items.Add(nombre + " · " + cargo + " · RD$ " + neto.ToString("N2"));

            // ---- Actualizar los acumuladores ----
            cantidadEmpleados = cantidadEmpleados + 1;
            totalBruto = totalBruto + bruto;
            totalDeducciones = totalDeducciones + deducciones;
            totalNeto = totalNeto + neto;

            // ---- Dejar listo el formulario para el próximo empleado ----
            txtEmpleado.Clear();
            txtHoras.Clear();
            cmbCargo.SelectedIndex = -1;
            chkTransporte.Checked = false;
            rdbFijo.Checked = true;
            txtEmpleado.Focus();
        }

        // Evento del botón Mostrar resumen: muestra la cantidad y los totales
        private void btnResumen_Click(object sender, EventArgs e)
        {
            // No se muestra el resumen si no hay empleados registrados
            if (cantidadEmpleados == 0)
            {
                MessageBox.Show("No hay empleados registrados.", "Resumen",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            lblEmpleados.Text = cantidadEmpleados.ToString();
            lblBruto.Text = "RD$ " + totalBruto.ToString("N2");
            lblDeducciones.Text = "RD$ " + totalDeducciones.ToString("N2");
            lblNeto.Text = "RD$ " + totalNeto.ToString("N2");
        }

        // Evento del botón Limpiar: deja el formulario como al iniciar
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            ReiniciarFormulario();
        }

        // Evento del botón Salir: cierra la aplicación
        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Método auxiliar: deja todo en su estado inicial (lo usan Load y Limpiar)
        private void ReiniciarFormulario()
        {
            // Controles de entrada
            txtEmpleado.Clear();
            txtHoras.Clear();
            cmbCargo.SelectedIndex = -1;
            rdbFijo.Checked = true;
            chkTransporte.Checked = false;

            // Lista de nómina
            lstNomina.Items.Clear();

            // Acumuladores en cero
            cantidadEmpleados = 0;
            totalBruto = 0;
            totalDeducciones = 0;
            totalNeto = 0;

            // Resumen en cero
            lblEmpleados.Text = "0";
            lblBruto.Text = "RD$ " + 0.ToString("N2");
            lblDeducciones.Text = "RD$ " + 0.ToString("N2");
            lblNeto.Text = "RD$ " + 0.ToString("N2");

            txtEmpleado.Focus();
        }
    }
}
