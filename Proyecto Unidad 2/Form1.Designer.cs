namespace Proyecto_Unidad_2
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
            dgvAlumnos = new DataGridView();
            btnReporte = new Button();
            btnCerrar = new Button();
            lblTitulo = new Label();
            lblNumFilas = new Label();
            nudFilas = new NumericUpDown();
            btnCrear = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvAlumnos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudFilas).BeginInit();
            SuspendLayout();
            // 
            // dgvAlumnos
            // 
            dgvAlumnos.AllowUserToAddRows = false;
            dgvAlumnos.AllowUserToDeleteRows = false;
            dgvAlumnos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAlumnos.Location = new Point(65, 112);
            dgvAlumnos.Name = "dgvAlumnos";
            dgvAlumnos.RowHeadersWidth = 51;
            dgvAlumnos.Size = new Size(506, 315);
            dgvAlumnos.TabIndex = 0;
            // 
            // btnReporte
            // 
            btnReporte.Location = new Point(110, 455);
            btnReporte.Name = "btnReporte";
            btnReporte.Size = new Size(133, 29);
            btnReporte.TabIndex = 1;
            btnReporte.Text = "Ver Reporte";
            btnReporte.UseVisualStyleBackColor = true;
            btnReporte.Click += btnReporte_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(380, 455);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(94, 29);
            btnCerrar.TabIndex = 2;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(122, 19);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(371, 31);
            lblTitulo.TabIndex = 3;
            lblTitulo.Text = " Práctica 3 – Registro de Alumnos";
            // 
            // lblNumFilas
            // 
            lblNumFilas.AutoSize = true;
            lblNumFilas.Location = new Point(65, 70);
            lblNumFilas.Name = "lblNumFilas";
            lblNumFilas.Size = new Size(147, 20);
            lblNumFilas.TabIndex = 4;
            lblNumFilas.Text = "Numero de alumnos:";
            // 
            // nudFilas
            // 
            nudFilas.Location = new Point(233, 68);
            nudFilas.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            nudFilas.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudFilas.Name = "nudFilas";
            nudFilas.Size = new Size(150, 27);
            nudFilas.TabIndex = 5;
            nudFilas.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnCrear
            // 
            btnCrear.Location = new Point(455, 66);
            btnCrear.Name = "btnCrear";
            btnCrear.Size = new Size(94, 29);
            btnCrear.TabIndex = 6;
            btnCrear.Text = "Crear tabla";
            btnCrear.UseVisualStyleBackColor = true;
            btnCrear.Click += btnCrear_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(693, 533);
            Controls.Add(btnCrear);
            Controls.Add(nudFilas);
            Controls.Add(lblNumFilas);
            Controls.Add(lblTitulo);
            Controls.Add(btnCerrar);
            Controls.Add(btnReporte);
            Controls.Add(dgvAlumnos);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvAlumnos).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudFilas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvAlumnos;
        private Button btnReporte;
        private Button btnCerrar;
        private Label lblTitulo;
        private Label lblNumFilas;
        private NumericUpDown nudFilas;
        private Button btnCrear;
    }
}
