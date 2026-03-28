namespace Proyecto_Unidad_2
{
    partial class Form2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            cmbID = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtFecha = new TextBox();
            txtID = new TextBox();
            txtNom = new TextBox();
            txtAp = new TextBox();
            btnGenerar = new Button();
            btnRegrasar = new Button();
            lblTitulo = new Label();
            lblSelID = new Label();
            picFoto = new PictureBox();
            txtCorr = new TextBox();
            label5 = new Label();
            txtTel = new TextBox();
            label6 = new Label();
            txtCarr = new TextBox();
            label7 = new Label();
            txtSem = new TextBox();
            label8 = new Label();
            label9 = new Label();
            btnCerrar = new Button();
            ((System.ComponentModel.ISupportInitialize)picFoto).BeginInit();
            SuspendLayout();
            // 
            // cmbID
            // 
            cmbID.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbID.FormattingEnabled = true;
            cmbID.Location = new Point(175, 54);
            cmbID.Name = "cmbID";
            cmbID.Size = new Size(151, 28);
            cmbID.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(53, 121);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 1;
            label1.Text = "Fecha:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(53, 168);
            label2.Name = "label2";
            label2.Size = new Size(27, 20);
            label2.TabIndex = 2;
            label2.Text = "ID:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(53, 218);
            label3.Name = "label3";
            label3.Size = new Size(67, 20);
            label3.TabIndex = 3;
            label3.Text = "Nombre:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(53, 268);
            label4.Name = "label4";
            label4.Size = new Size(69, 20);
            label4.TabIndex = 4;
            label4.Text = "Apellido:";
            // 
            // txtFecha
            // 
            txtFecha.Location = new Point(175, 118);
            txtFecha.Name = "txtFecha";
            txtFecha.Size = new Size(125, 27);
            txtFecha.TabIndex = 5;
            // 
            // txtID
            // 
            txtID.Location = new Point(175, 161);
            txtID.Name = "txtID";
            txtID.Size = new Size(125, 27);
            txtID.TabIndex = 6;
            // 
            // txtNom
            // 
            txtNom.Location = new Point(175, 211);
            txtNom.Name = "txtNom";
            txtNom.Size = new Size(125, 27);
            txtNom.TabIndex = 7;
            // 
            // txtAp
            // 
            txtAp.Location = new Point(175, 268);
            txtAp.Name = "txtAp";
            txtAp.Size = new Size(125, 27);
            txtAp.TabIndex = 8;
            // 
            // btnGenerar
            // 
            btnGenerar.Location = new Point(357, 160);
            btnGenerar.Name = "btnGenerar";
            btnGenerar.Size = new Size(171, 29);
            btnGenerar.TabIndex = 9;
            btnGenerar.Text = "Generar Reporte";
            btnGenerar.UseVisualStyleBackColor = true;
            btnGenerar.Click += btnGenerar_Click;
            // 
            // btnRegrasar
            // 
            btnRegrasar.Location = new Point(357, 203);
            btnRegrasar.Name = "btnRegrasar";
            btnRegrasar.Size = new Size(171, 29);
            btnRegrasar.TabIndex = 10;
            btnRegrasar.Text = "Regresar";
            btnRegrasar.UseVisualStyleBackColor = true;
            btnRegrasar.Click += btnRegrasar_Click;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(77, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(223, 31);
            lblTitulo.TabIndex = 11;
            lblTitulo.Text = "Reporte de Alumno";
            // 
            // lblSelID
            // 
            lblSelID.AutoSize = true;
            lblSelID.Location = new Point(29, 62);
            lblSelID.Name = "lblSelID";
            lblSelID.Size = new Size(122, 20);
            lblSelID.TabIndex = 12;
            lblSelID.Text = "Selecciona un ID:";
            // 
            // picFoto
            // 
            picFoto.ErrorImage = (Image)resources.GetObject("picFoto.ErrorImage");
            picFoto.Image = (Image)resources.GetObject("picFoto.Image");
            picFoto.Location = new Point(397, 12);
            picFoto.Name = "picFoto";
            picFoto.Size = new Size(120, 120);
            picFoto.SizeMode = PictureBoxSizeMode.Zoom;
            picFoto.TabIndex = 13;
            picFoto.TabStop = false;
            // 
            // txtCorr
            // 
            txtCorr.Location = new Point(175, 318);
            txtCorr.Name = "txtCorr";
            txtCorr.Size = new Size(125, 27);
            txtCorr.TabIndex = 15;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(53, 318);
            label5.Name = "label5";
            label5.Size = new Size(57, 20);
            label5.TabIndex = 14;
            label5.Text = "Correo:";
            // 
            // txtTel
            // 
            txtTel.Location = new Point(175, 376);
            txtTel.Name = "txtTel";
            txtTel.Size = new Size(125, 27);
            txtTel.TabIndex = 17;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(53, 376);
            label6.Name = "label6";
            label6.Size = new Size(70, 20);
            label6.TabIndex = 16;
            label6.Text = "Telefono:";
            // 
            // txtCarr
            // 
            txtCarr.Location = new Point(175, 424);
            txtCarr.Name = "txtCarr";
            txtCarr.Size = new Size(125, 27);
            txtCarr.TabIndex = 19;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(53, 424);
            label7.Name = "label7";
            label7.Size = new Size(60, 20);
            label7.TabIndex = 18;
            label7.Text = "Carrera:";
            // 
            // txtSem
            // 
            txtSem.Location = new Point(175, 481);
            txtSem.Name = "txtSem";
            txtSem.Size = new Size(125, 27);
            txtSem.TabIndex = 21;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(53, 481);
            label8.Name = "label8";
            label8.Size = new Size(73, 20);
            label8.TabIndex = 20;
            label8.Text = "Semestre:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(105, 547);
            label9.Name = "label9";
            label9.Size = new Size(0, 20);
            label9.TabIndex = 22;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(357, 248);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(171, 29);
            btnCerrar.TabIndex = 23;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(548, 536);
            Controls.Add(btnCerrar);
            Controls.Add(label9);
            Controls.Add(txtSem);
            Controls.Add(label8);
            Controls.Add(txtCarr);
            Controls.Add(label7);
            Controls.Add(txtTel);
            Controls.Add(label6);
            Controls.Add(txtCorr);
            Controls.Add(label5);
            Controls.Add(picFoto);
            Controls.Add(lblSelID);
            Controls.Add(lblTitulo);
            Controls.Add(btnRegrasar);
            Controls.Add(btnGenerar);
            Controls.Add(txtAp);
            Controls.Add(txtNom);
            Controls.Add(txtID);
            Controls.Add(txtFecha);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cmbID);
            Name = "Form2";
            Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)picFoto).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbID;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtFecha;
        private TextBox txtID;
        private TextBox txtNom;
        private TextBox txtAp;
        private Button btnGenerar;
        private Button btnRegrasar;
        private Label lblTitulo;
        private Label lblSelID;
        private PictureBox picFoto;
        private TextBox txtCorr;
        private Label label5;
        private TextBox txtTel;
        private Label label6;
        private TextBox txtCarr;
        private Label label7;
        private TextBox txtSem;
        private Label label8;
        private Label label9;
        private Button btnCerrar;
    }
}