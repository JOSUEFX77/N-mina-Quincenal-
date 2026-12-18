NOMINA QUICENAL 

# Nómina Quincenal

**Estudiante:** Josué Rosario
**Matrícula:** 2026-0506
**Asignatura:** Programación Básica
**Actividad:** Individual – Nómina quincenal (C# Windows Forms)

Descripción

Aplicación de Windows Forms en C# que calcula el pago quincenal de empleados. El usuario registra a cada empleado, la aplicación calcula su pago neto y lo agrega a una lista. Al final, un resumen muestra la cantidad de empleados y los totales de bruto, deducciones y neto.

DATOS DE ENTRADA

`txtEmpleado` | Nombre del empleado |
`rdbFijo` / `rdbTemporal` | Tipo de contrato |
`cmbCargo` | Cargo (Auxiliar, Técnico, Supervisor, Gerente) |
`txtHoras` | Horas trabajadas en la quincena (entero de 1 a 120) |
 `chkTransporte` | Si recibe incentivo de transporte |

Tarifas por hora (RD$):** Auxiliar 180 · Técnico 250 · Supervisor 350 · Gerente 500

PROCESO

1. **Validación:** nombre no vacío, contrato y cargo seleccionados, horas enteras entre 1 y 120 (`int.TryParse`). Si algo falla, se muestra un `MessageBox`.
2. **Salario regular** = horas (hasta 88) × tarifa.
3. **Horas extra** = horas que pasan de 88 × tarifa × 1.35.
4. **Incentivo** = RD$ 1,500 si el CheckBox está marcado.
5. **Bruto** = salario regular + horas extra + incentivo.
6. **Deducciones:** contrato Fijo, (regular + extra) × (AFP 2.87 % + SFS 3.04 %), sin incluir el incentivo; contrato Temporal, sin deducciones.
7. **Neto** = bruto − deducciones.
8. La línea del empleado se agrega a `lstNomina` y se actualizan los acumuladores (variables a nivel de formulario).

 Salida

- **Lista de nómina:** `Nombre · Cargo · RD$ neto` por cada empleado registrado.
- **Resumen** (botón *Mostrar resumen*): cantidad de empleados, total bruto, total deducciones y total neto, con formato `RD$` y dos decimales. No se muestra si no hay empleados registrados.
- **Limpiar:** deja el formulario como al iniciar. **Salir:** cierra la aplicación.

Ejecución 

1. Abrir la solución en Visual Studio Comunity.
2. Presionar **F5** (o *Iniciar*).
