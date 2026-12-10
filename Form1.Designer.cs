namespace ExamenFinalPractico
{
    partial class frmPrestamos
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
            label1 = new Label();
            txtEstudiante = new TextBox();
            dtpPrestamo = new DateTimePicker();
            btnPrestar = new Button();
            label2 = new Label();
            txtTitulo = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtDias = new TextBox();
            btnDevolver = new Button();
            btnSalir = new Button();
            label6 = new Label();
            dtpDevolucion = new DateTimePicker();
            lblFechaLim = new Label();
            lblRetraso = new Label();
            lblMora = new Label();
            txtCodigo = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(77, 19);
            label1.TabIndex = 0;
            label1.Text = "Estudiante:";
            // 
            // txtEstudiante
            // 
            txtEstudiante.BackColor = Color.FromArgb(255, 192, 255);
            txtEstudiante.Location = new Point(92, 5);
            txtEstudiante.Name = "txtEstudiante";
            txtEstudiante.Size = new Size(239, 23);
            txtEstudiante.TabIndex = 1;
            // 
            // dtpPrestamo
            // 
            dtpPrestamo.CalendarFont = new Font("Segoe UI", 12F);
            dtpPrestamo.Location = new Point(474, 67);
            dtpPrestamo.Name = "dtpPrestamo";
            dtpPrestamo.Size = new Size(200, 23);
            dtpPrestamo.TabIndex = 2;
            // 
            // btnPrestar
            // 
            btnPrestar.BackColor = Color.FromArgb(128, 255, 128);
            btnPrestar.Font = new Font("Segoe UI", 14F);
            btnPrestar.Location = new Point(12, 267);
            btnPrestar.Name = "btnPrestar";
            btnPrestar.Size = new Size(151, 39);
            btnPrestar.TabIndex = 3;
            btnPrestar.Text = "Prestar";
            btnPrestar.UseVisualStyleBackColor = false;
            btnPrestar.Click += btnPrestar_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(12, 71);
            label2.Name = "label2";
            label2.Size = new Size(49, 19);
            label2.TabIndex = 4;
            label2.Text = "Titulo:";
            // 
            // txtTitulo
            // 
            txtTitulo.BackColor = Color.FromArgb(255, 192, 255);
            txtTitulo.Location = new Point(92, 67);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(239, 23);
            txtTitulo.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(411, 9);
            label3.Name = "label3";
            label3.Size = new Size(57, 19);
            label3.TabIndex = 6;
            label3.Text = "Codigo:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(411, 71);
            label4.Name = "label4";
            label4.Size = new Size(48, 19);
            label4.TabIndex = 7;
            label4.Text = "Fecha:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.Location = new Point(690, 69);
            label5.Name = "label5";
            label5.Size = new Size(38, 19);
            label5.TabIndex = 8;
            label5.Text = "Dias:";
            // 
            // txtDias
            // 
            txtDias.BackColor = Color.FromArgb(255, 192, 255);
            txtDias.Location = new Point(734, 67);
            txtDias.Name = "txtDias";
            txtDias.Size = new Size(93, 23);
            txtDias.TabIndex = 9;
            // 
            // btnDevolver
            // 
            btnDevolver.BackColor = Color.FromArgb(128, 255, 128);
            btnDevolver.Font = new Font("Segoe UI", 14F);
            btnDevolver.Location = new Point(180, 267);
            btnDevolver.Name = "btnDevolver";
            btnDevolver.Size = new Size(151, 39);
            btnDevolver.TabIndex = 10;
            btnDevolver.Text = "Devolver";
            btnDevolver.UseVisualStyleBackColor = false;
            btnDevolver.Click += btnDevolver_Click;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.FromArgb(255, 128, 128);
            btnSalir.Font = new Font("Segoe UI", 14F);
            btnSalir.Location = new Point(676, 267);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(151, 39);
            btnSalir.TabIndex = 11;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F);
            label6.Location = new Point(12, 177);
            label6.Name = "label6";
            label6.Size = new Size(80, 19);
            label6.TabIndex = 12;
            label6.Text = "Devuelto el:";
            // 
            // dtpDevolucion
            // 
            dtpDevolucion.CalendarFont = new Font("Segoe UI", 12F);
            dtpDevolucion.CalendarMonthBackground = Color.White;
            dtpDevolucion.Location = new Point(98, 173);
            dtpDevolucion.Name = "dtpDevolucion";
            dtpDevolucion.Size = new Size(200, 23);
            dtpDevolucion.TabIndex = 13;
            // 
            // lblFechaLim
            // 
            lblFechaLim.AutoSize = true;
            lblFechaLim.Font = new Font("Segoe UI", 12F);
            lblFechaLim.Location = new Point(12, 125);
            lblFechaLim.Name = "lblFechaLim";
            lblFechaLim.Size = new Size(79, 19);
            lblFechaLim.TabIndex = 14;
            lblFechaLim.Text = "lblFechaLim";
            // 
            // lblRetraso
            // 
            lblRetraso.AutoSize = true;
            lblRetraso.Font = new Font("Segoe UI", 12F);
            lblRetraso.Location = new Point(316, 175);
            lblRetraso.Name = "lblRetraso";
            lblRetraso.Size = new Size(74, 19);
            lblRetraso.TabIndex = 15;
            lblRetraso.Text = "lblRetraso";
            // 
            // lblMora
            // 
            lblMora.AutoSize = true;
            lblMora.Font = new Font("Segoe UI", 12F);
            lblMora.Location = new Point(486, 177);
            lblMora.Name = "lblMora";
            lblMora.Size = new Size(57, 19);
            lblMora.TabIndex = 16;
            lblMora.Text = "lblMora";
            // 
            // txtCodigo
            // 
            txtCodigo.BackColor = Color.FromArgb(255, 192, 255);
            txtCodigo.Location = new Point(474, 4);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(93, 23);
            txtCodigo.TabIndex = 17;
            // 
            // frmPrestamos
            // 
            AutoScaleDimensions = new SizeF(6F, 14F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 255, 192);
            ClientSize = new Size(856, 318);
            Controls.Add(txtCodigo);
            Controls.Add(lblMora);
            Controls.Add(lblRetraso);
            Controls.Add(lblFechaLim);
            Controls.Add(dtpDevolucion);
            Controls.Add(label6);
            Controls.Add(btnSalir);
            Controls.Add(btnDevolver);
            Controls.Add(txtDias);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(txtTitulo);
            Controls.Add(label2);
            Controls.Add(btnPrestar);
            Controls.Add(dtpPrestamo);
            Controls.Add(txtEstudiante);
            Controls.Add(label1);
            Name = "frmPrestamos";
            Text = "Biblioteca-Prestamos";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtEstudiante;
        private DateTimePicker dtpPrestamo;
        private Button btnPrestar;
        private Label label2;
        private TextBox txtTitulo;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtDias;
        private Button btnDevolver;
        private Button btnSalir;
        private Label label6;
        private DateTimePicker dtpDevolucion;
        private Label lblFechaLim;
        private Label lblRetraso;
        private Label lblMora;
        private TextBox txtCodigo;
    }
}
