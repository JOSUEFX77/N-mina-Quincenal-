#nullable disable

namespace Nómina_quincenal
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
            grpDatos = new System.Windows.Forms.GroupBox();
            lblNombre = new System.Windows.Forms.Label();
            txtEmpleado = new System.Windows.Forms.TextBox();
            lblContrato = new System.Windows.Forms.Label();
            rdbFijo = new System.Windows.Forms.RadioButton();
            rdbTemporal = new System.Windows.Forms.RadioButton();
            grpRegistro = new System.Windows.Forms.GroupBox();
            lblCargo = new System.Windows.Forms.Label();
            cmbCargo = new System.Windows.Forms.ComboBox();
            lblHoras = new System.Windows.Forms.Label();
            txtHoras = new System.Windows.Forms.TextBox();
            chkTransporte = new System.Windows.Forms.CheckBox();
            btnRegistrar = new System.Windows.Forms.Button();
            grpNomina = new System.Windows.Forms.GroupBox();
            lstNomina = new System.Windows.Forms.ListBox();
            grpResumen = new System.Windows.Forms.GroupBox();
            lblTextoEmpleados = new System.Windows.Forms.Label();
            lblTextoBruto = new System.Windows.Forms.Label();
            lblTextoDeducciones = new System.Windows.Forms.Label();
            lblTextoNeto = new System.Windows.Forms.Label();
            lblEmpleados = new System.Windows.Forms.Label();
            lblBruto = new System.Windows.Forms.Label();
            lblDeducciones = new System.Windows.Forms.Label();
            lblNeto = new System.Windows.Forms.Label();
            btnResumen = new System.Windows.Forms.Button();
            btnLimpiar = new System.Windows.Forms.Button();
            btnSalir = new System.Windows.Forms.Button();
            grpDatos.SuspendLayout();
            grpRegistro.SuspendLayout();
            grpNomina.SuspendLayout();
            grpResumen.SuspendLayout();
            SuspendLayout();
            // 
            // grpDatos
            // 
            grpDatos.Controls.Add(lblNombre);
            grpDatos.Controls.Add(txtEmpleado);
            grpDatos.Controls.Add(lblContrato);
            grpDatos.Controls.Add(rdbFijo);
            grpDatos.Controls.Add(rdbTemporal);
            grpDatos.Location = new System.Drawing.Point(15, 15);
            grpDatos.Name = "grpDatos";
            grpDatos.Size = new System.Drawing.Size(360, 120);
            grpDatos.TabIndex = 0;
            grpDatos.TabStop = false;
            grpDatos.Text = "Datos del empleado";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new System.Drawing.Point(15, 38);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new System.Drawing.Size(54, 20);
            lblNombre.Text = "Nombre:";
            // 
            // txtEmpleado
            // 
            txtEmpleado.Location = new System.Drawing.Point(85, 35);
            txtEmpleado.Name = "txtEmpleado";
            txtEmpleado.PlaceholderText = "Ej.: Ana Gómez";
            txtEmpleado.Size = new System.Drawing.Size(260, 27);
            txtEmpleado.TabIndex = 0;
            // 
            // lblContrato
            // 
            lblContrato.AutoSize = true;
            lblContrato.Location = new System.Drawing.Point(15, 80);
            lblContrato.Name = "lblContrato";
            lblContrato.Size = new System.Drawing.Size(64, 20);
            lblContrato.Text = "Contrato:";
            // 
            // rdbFijo
            // 
            rdbFijo.AutoSize = true;
            rdbFijo.Checked = true;
            rdbFijo.Location = new System.Drawing.Point(85, 78);
            rdbFijo.Name = "rdbFijo";
            rdbFijo.Size = new System.Drawing.Size(52, 24);
            rdbFijo.TabIndex = 1;
            rdbFijo.TabStop = true;
            rdbFijo.Text = "Fijo";
            rdbFijo.UseVisualStyleBackColor = true;
            // 
            // rdbTemporal
            // 
            rdbTemporal.AutoSize = true;
            rdbTemporal.Location = new System.Drawing.Point(175, 78);
            rdbTemporal.Name = "rdbTemporal";
            rdbTemporal.Size = new System.Drawing.Size(91, 24);
            rdbTemporal.TabIndex = 2;
            rdbTemporal.Text = "Temporal";
            rdbTemporal.UseVisualStyleBackColor = true;
            // 
            // grpRegistro
            // 
            grpRegistro.Controls.Add(lblCargo);
            grpRegistro.Controls.Add(cmbCargo);
            grpRegistro.Controls.Add(lblHoras);
            grpRegistro.Controls.Add(txtHoras);
            grpRegistro.Controls.Add(chkTransporte);
            grpRegistro.Controls.Add(btnRegistrar);
            grpRegistro.Location = new System.Drawing.Point(15, 145);
            grpRegistro.Name = "grpRegistro";
            grpRegistro.Size = new System.Drawing.Size(360, 235);
            grpRegistro.TabIndex = 1;
            grpRegistro.TabStop = false;
            grpRegistro.Text = "Registro de pago";
            // 
            // lblCargo
            // 
            lblCargo.AutoSize = true;
            lblCargo.Location = new System.Drawing.Point(15, 38);
            lblCargo.Name = "lblCargo";
            lblCargo.Size = new System.Drawing.Size(48, 20);
            lblCargo.Text = "Cargo:";
            // 
            // cmbCargo
            // 
            cmbCargo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbCargo.FormattingEnabled = true;
            cmbCargo.Location = new System.Drawing.Point(85, 35);
            cmbCargo.Name = "cmbCargo";
            cmbCargo.Size = new System.Drawing.Size(260, 28);
            cmbCargo.TabIndex = 3;
            // 
            // lblHoras
            // 
            lblHoras.AutoSize = true;
            lblHoras.Location = new System.Drawing.Point(15, 82);
            lblHoras.Name = "lblHoras";
            lblHoras.Size = new System.Drawing.Size(224, 20);
            lblHoras.Text = "Horas trabajadas en la quincena:";
            // 
            // txtHoras
            // 
            txtHoras.Location = new System.Drawing.Point(15, 108);
            txtHoras.Name = "txtHoras";
            txtHoras.PlaceholderText = "Ej.: 88";
            txtHoras.Size = new System.Drawing.Size(120, 27);
            txtHoras.TabIndex = 4;
            // 
            // chkTransporte
            // 
            chkTransporte.AutoSize = true;
            chkTransporte.Location = new System.Drawing.Point(15, 150);
            chkTransporte.Name = "chkTransporte";
            chkTransporte.Size = new System.Drawing.Size(242, 24);
            chkTransporte.TabIndex = 5;
            chkTransporte.Text = "Recibe incentivo de transporte";
            chkTransporte.UseVisualStyleBackColor = true;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new System.Drawing.Point(15, 185);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new System.Drawing.Size(330, 36);
            btnRegistrar.TabIndex = 6;
            btnRegistrar.Text = "Registrar empleado";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // grpNomina
            // 
            grpNomina.Controls.Add(lstNomina);
            grpNomina.Location = new System.Drawing.Point(395, 15);
            grpNomina.Name = "grpNomina";
            grpNomina.Size = new System.Drawing.Size(350, 215);
            grpNomina.TabIndex = 2;
            grpNomina.TabStop = false;
            grpNomina.Text = "Nómina registrada";
            // 
            // lstNomina
            // 
            lstNomina.FormattingEnabled = true;
            lstNomina.HorizontalScrollbar = true;
            lstNomina.ItemHeight = 20;
            lstNomina.Location = new System.Drawing.Point(15, 28);
            lstNomina.Name = "lstNomina";
            lstNomina.Size = new System.Drawing.Size(320, 164);
            lstNomina.TabIndex = 7;
            // 
            // grpResumen
            // 
            grpResumen.Controls.Add(lblTextoEmpleados);
            grpResumen.Controls.Add(lblTextoBruto);
            grpResumen.Controls.Add(lblTextoDeducciones);
            grpResumen.Controls.Add(lblTextoNeto);
            grpResumen.Controls.Add(lblEmpleados);
            grpResumen.Controls.Add(lblBruto);
            grpResumen.Controls.Add(lblDeducciones);
            grpResumen.Controls.Add(lblNeto);
            grpResumen.Location = new System.Drawing.Point(395, 240);
            grpResumen.Name = "grpResumen";
            grpResumen.Size = new System.Drawing.Size(350, 140);
            grpResumen.TabIndex = 3;
            grpResumen.TabStop = false;
            grpResumen.Text = "Resumen";
            // 
            // lblTextoEmpleados
            // 
            lblTextoEmpleados.AutoSize = true;
            lblTextoEmpleados.Location = new System.Drawing.Point(15, 30);
            lblTextoEmpleados.Name = "lblTextoEmpleados";
            lblTextoEmpleados.Size = new System.Drawing.Size(146, 20);
            lblTextoEmpleados.Text = "Empleados registrados:";
            // 
            // lblTextoBruto
            // 
            lblTextoBruto.AutoSize = true;
            lblTextoBruto.Location = new System.Drawing.Point(15, 56);
            lblTextoBruto.Name = "lblTextoBruto";
            lblTextoBruto.Size = new System.Drawing.Size(81, 20);
            lblTextoBruto.Text = "Total bruto:";
            // 
            // lblTextoDeducciones
            // 
            lblTextoDeducciones.AutoSize = true;
            lblTextoDeducciones.Location = new System.Drawing.Point(15, 82);
            lblTextoDeducciones.Name = "lblTextoDeducciones";
            lblTextoDeducciones.Size = new System.Drawing.Size(123, 20);
            lblTextoDeducciones.Text = "Total deducciones:";
            // 
            // lblTextoNeto
            // 
            lblTextoNeto.AutoSize = true;
            lblTextoNeto.Location = new System.Drawing.Point(15, 108);
            lblTextoNeto.Name = "lblTextoNeto";
            lblTextoNeto.Size = new System.Drawing.Size(76, 20);
            lblTextoNeto.Text = "Total neto:";
            // 
            // lblEmpleados
            // 
            lblEmpleados.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblEmpleados.Location = new System.Drawing.Point(190, 30);
            lblEmpleados.Name = "lblEmpleados";
            lblEmpleados.Size = new System.Drawing.Size(145, 20);
            lblEmpleados.Text = "0";
            lblEmpleados.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblBruto
            // 
            lblBruto.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblBruto.Location = new System.Drawing.Point(190, 56);
            lblBruto.Name = "lblBruto";
            lblBruto.Size = new System.Drawing.Size(145, 20);
            lblBruto.Text = "RD$ 0.00";
            lblBruto.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblDeducciones
            // 
            lblDeducciones.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblDeducciones.Location = new System.Drawing.Point(190, 82);
            lblDeducciones.Name = "lblDeducciones";
            lblDeducciones.Size = new System.Drawing.Size(145, 20);
            lblDeducciones.Text = "RD$ 0.00";
            lblDeducciones.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblNeto
            // 
            lblNeto.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblNeto.Location = new System.Drawing.Point(190, 108);
            lblNeto.Name = "lblNeto";
            lblNeto.Size = new System.Drawing.Size(145, 20);
            lblNeto.Text = "RD$ 0.00";
            lblNeto.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // btnResumen
            // 
            btnResumen.Location = new System.Drawing.Point(15, 400);
            btnResumen.Name = "btnResumen";
            btnResumen.Size = new System.Drawing.Size(230, 36);
            btnResumen.TabIndex = 8;
            btnResumen.Text = "Mostrar resumen";
            btnResumen.UseVisualStyleBackColor = true;
            btnResumen.Click += btnResumen_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new System.Drawing.Point(265, 400);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new System.Drawing.Size(230, 36);
            btnLimpiar.TabIndex = 9;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new System.Drawing.Point(515, 400);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new System.Drawing.Size(230, 36);
            btnSalir.TabIndex = 10;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(760, 455);
            Controls.Add(grpDatos);
            Controls.Add(grpRegistro);
            Controls.Add(grpNomina);
            Controls.Add(grpResumen);
            Controls.Add(btnResumen);
            Controls.Add(btnLimpiar);
            Controls.Add(btnSalir);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Nómina Quincenal";
            Load += Form1_Load;
            grpDatos.ResumeLayout(false);
            grpDatos.PerformLayout();
            grpRegistro.ResumeLayout(false);
            grpRegistro.PerformLayout();
            grpNomina.ResumeLayout(false);
            grpResumen.ResumeLayout(false);
            grpResumen.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox grpDatos;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtEmpleado;
        private System.Windows.Forms.Label lblContrato;
        private System.Windows.Forms.RadioButton rdbFijo;
        private System.Windows.Forms.RadioButton rdbTemporal;
        private System.Windows.Forms.GroupBox grpRegistro;
        private System.Windows.Forms.Label lblCargo;
        private System.Windows.Forms.ComboBox cmbCargo;
        private System.Windows.Forms.Label lblHoras;
        private System.Windows.Forms.TextBox txtHoras;
        private System.Windows.Forms.CheckBox chkTransporte;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.GroupBox grpNomina;
        private System.Windows.Forms.ListBox lstNomina;
        private System.Windows.Forms.GroupBox grpResumen;
        private System.Windows.Forms.Label lblTextoEmpleados;
        private System.Windows.Forms.Label lblTextoBruto;
        private System.Windows.Forms.Label lblTextoDeducciones;
        private System.Windows.Forms.Label lblTextoNeto;
        private System.Windows.Forms.Label lblEmpleados;
        private System.Windows.Forms.Label lblBruto;
        private System.Windows.Forms.Label lblDeducciones;
        private System.Windows.Forms.Label lblNeto;
        private System.Windows.Forms.Button btnResumen;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnSalir;
    }
}
