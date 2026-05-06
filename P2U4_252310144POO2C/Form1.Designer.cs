namespace P2U4_252310144POO2C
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
            groupBox1 = new GroupBox();
            cmbVehiculos = new ComboBox();
            label1 = new Label();
            gbDatosCliente = new GroupBox();
            txtEdad = new TextBox();
            lblEdad = new Label();
            txtNombre = new TextBox();
            lblNombre = new Label();
            lbVehiculos = new ListBox();
            groupBox1.SuspendLayout();
            gbDatosCliente.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lbVehiculos);
            groupBox1.Controls.Add(cmbVehiculos);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupBox1.Location = new Point(210, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(250, 202);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos del vehiculo";
            // 
            // cmbVehiculos
            // 
            cmbVehiculos.Font = new Font("Segoe UI", 9F);
            cmbVehiculos.FormattingEnabled = true;
            cmbVehiculos.Items.AddRange(new object[] { "Auto", "Camioneta", "Motocicleta" });
            cmbVehiculos.Location = new Point(6, 37);
            cmbVehiculos.Name = "cmbVehiculos";
            cmbVehiculos.Size = new Size(121, 23);
            cmbVehiculos.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F);
            label1.Location = new Point(6, 19);
            label1.Name = "label1";
            label1.Size = new Size(163, 15);
            label1.TabIndex = 1;
            label1.Text = "Seleccione el tipo de vehiculo";
            // 
            // gbDatosCliente
            // 
            gbDatosCliente.Controls.Add(txtEdad);
            gbDatosCliente.Controls.Add(lblEdad);
            gbDatosCliente.Controls.Add(txtNombre);
            gbDatosCliente.Controls.Add(lblNombre);
            gbDatosCliente.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            gbDatosCliente.Location = new Point(12, 12);
            gbDatosCliente.Name = "gbDatosCliente";
            gbDatosCliente.Size = new Size(192, 119);
            gbDatosCliente.TabIndex = 3;
            gbDatosCliente.TabStop = false;
            gbDatosCliente.Text = "Datos del cliente";
            // 
            // txtEdad
            // 
            txtEdad.Location = new Point(6, 83);
            txtEdad.Name = "txtEdad";
            txtEdad.Size = new Size(168, 23);
            txtEdad.TabIndex = 6;
            // 
            // lblEdad
            // 
            lblEdad.AutoSize = true;
            lblEdad.Font = new Font("Segoe UI", 9F);
            lblEdad.Location = new Point(6, 65);
            lblEdad.Name = "lblEdad";
            lblEdad.Size = new Size(33, 15);
            lblEdad.TabIndex = 5;
            lblEdad.Text = "Edad";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(6, 36);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(168, 23);
            txtNombre.TabIndex = 4;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 9F);
            lblNombre.Location = new Point(6, 19);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(51, 15);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "Nombre";
            // 
            // lbVehiculos
            // 
            lbVehiculos.FormattingEnabled = true;
            lbVehiculos.ItemHeight = 15;
            lbVehiculos.Location = new Point(7, 66);
            lbVehiculos.Name = "lbVehiculos";
            lbVehiculos.Size = new Size(120, 94);
            lbVehiculos.TabIndex = 2;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(gbDatosCliente);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            gbDatosCliente.ResumeLayout(false);
            gbDatosCliente.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private ComboBox cmbVehiculos;
        private Label label1;
        private GroupBox gbDatosCliente;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblEdad;
        private TextBox txtEdad;
        private ListBox lbVehiculos;
    }
}
