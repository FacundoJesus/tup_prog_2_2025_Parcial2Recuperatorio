namespace Ejercicio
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
            btnRecibirPaquete = new Button();
            tbDireccion = new TextBox();
            tbNombre = new TextBox();
            tbDNI = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            lsbVerSectorCarga = new ListBox();
            nudCapacidad = new NumericUpDown();
            label7 = new Label();
            btnPrepararCamion = new Button();
            groupBox3 = new GroupBox();
            lsbListadoAEntregar = new ListBox();
            label4 = new Label();
            btnEntregarPaquete = new Button();
            lbDatoEntrega = new Label();
            label5 = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCapacidad).BeginInit();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnRecibirPaquete);
            groupBox1.Controls.Add(tbDireccion);
            groupBox1.Controls.Add(tbNombre);
            groupBox1.Controls.Add(tbDNI);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(200, 226);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Sector de atención al Cliente";
            // 
            // btnRecibirPaquete
            // 
            btnRecibirPaquete.Location = new Point(34, 169);
            btnRecibirPaquete.Name = "btnRecibirPaquete";
            btnRecibirPaquete.Size = new Size(124, 36);
            btnRecibirPaquete.TabIndex = 6;
            btnRecibirPaquete.Text = "Recibir Paquete";
            btnRecibirPaquete.UseVisualStyleBackColor = true;
            btnRecibirPaquete.Click += btnRecibirPaquete_Click;
            // 
            // tbDireccion
            // 
            tbDireccion.Location = new Point(75, 131);
            tbDireccion.Name = "tbDireccion";
            tbDireccion.Size = new Size(117, 23);
            tbDireccion.TabIndex = 5;
            // 
            // tbNombre
            // 
            tbNombre.Location = new Point(75, 87);
            tbNombre.Name = "tbNombre";
            tbNombre.Size = new Size(119, 23);
            tbNombre.TabIndex = 4;
            // 
            // tbDNI
            // 
            tbDNI.Location = new Point(75, 40);
            tbDNI.Name = "tbDNI";
            tbDNI.Size = new Size(119, 23);
            tbDNI.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(9, 134);
            label3.Name = "label3";
            label3.Size = new Size(60, 15);
            label3.TabIndex = 2;
            label3.Text = "Dirección:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(9, 90);
            label2.Name = "label2";
            label2.Size = new Size(54, 15);
            label2.TabIndex = 1;
            label2.Text = "Nombre:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(9, 43);
            label1.Name = "label1";
            label1.Size = new Size(30, 15);
            label1.TabIndex = 0;
            label1.Text = "DNI:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lsbVerSectorCarga);
            groupBox2.Controls.Add(nudCapacidad);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(btnPrepararCamion);
            groupBox2.Location = new Point(218, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(223, 226);
            groupBox2.TabIndex = 7;
            groupBox2.TabStop = false;
            groupBox2.Text = "Paquetes en el Sector de Embarque";
            // 
            // lsbVerSectorCarga
            // 
            lsbVerSectorCarga.FormattingEnabled = true;
            lsbVerSectorCarga.ItemHeight = 15;
            lsbVerSectorCarga.Location = new Point(6, 30);
            lsbVerSectorCarga.Name = "lsbVerSectorCarga";
            lsbVerSectorCarga.Size = new Size(211, 124);
            lsbVerSectorCarga.TabIndex = 9;
            // 
            // nudCapacidad
            // 
            nudCapacidad.Location = new Point(132, 178);
            nudCapacidad.Name = "nudCapacidad";
            nudCapacidad.Size = new Size(76, 23);
            nudCapacidad.TabIndex = 8;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(132, 160);
            label7.Name = "label7";
            label7.Size = new Size(66, 15);
            label7.TabIndex = 7;
            label7.Text = "Capacidad:";
            // 
            // btnPrepararCamion
            // 
            btnPrepararCamion.Location = new Point(11, 169);
            btnPrepararCamion.Name = "btnPrepararCamion";
            btnPrepararCamion.Size = new Size(106, 36);
            btnPrepararCamion.TabIndex = 6;
            btnPrepararCamion.Text = "Preparar Camión";
            btnPrepararCamion.UseVisualStyleBackColor = true;
            btnPrepararCamion.Click += btnPrepararCamion_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(lsbListadoAEntregar);
            groupBox3.Controls.Add(label4);
            groupBox3.Controls.Add(btnEntregarPaquete);
            groupBox3.Controls.Add(lbDatoEntrega);
            groupBox3.Controls.Add(label5);
            groupBox3.Location = new Point(447, 12);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(223, 226);
            groupBox3.TabIndex = 10;
            groupBox3.TabStop = false;
            groupBox3.Text = "Camión de Reparto";
            // 
            // lsbListadoAEntregar
            // 
            lsbListadoAEntregar.FormattingEnabled = true;
            lsbListadoAEntregar.ItemHeight = 15;
            lsbListadoAEntregar.Location = new Point(6, 131);
            lsbListadoAEntregar.Name = "lsbListadoAEntregar";
            lsbListadoAEntregar.Size = new Size(202, 79);
            lsbListadoAEntregar.TabIndex = 10;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 113);
            label4.Name = "label4";
            label4.Size = new Size(101, 15);
            label4.TabIndex = 11;
            label4.Text = "Listado a entregar";
            // 
            // btnEntregarPaquete
            // 
            btnEntregarPaquete.Location = new Point(71, 59);
            btnEntregarPaquete.Name = "btnEntregarPaquete";
            btnEntregarPaquete.Size = new Size(106, 36);
            btnEntregarPaquete.TabIndex = 10;
            btnEntregarPaquete.Text = "Entregar Paquete";
            btnEntregarPaquete.UseVisualStyleBackColor = true;
            btnEntregarPaquete.Click += btnEntregarPaquete_Click;
            // 
            // lbDatoEntrega
            // 
            lbDatoEntrega.BackColor = SystemColors.ActiveCaption;
            lbDatoEntrega.Location = new Point(71, 30);
            lbDatoEntrega.Name = "lbDatoEntrega";
            lbDatoEntrega.Size = new Size(137, 15);
            lbDatoEntrega.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 30);
            label5.Name = "label5";
            label5.Size = new Size(59, 15);
            label5.TabIndex = 7;
            label5.Text = "Entrega a:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(683, 250);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Central de Despachos";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCapacidad).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Button btnPrepararCamion;
        private Button btnRecibirPaquete;
        private TextBox tbDireccion;
        private TextBox tbNombre;
        private TextBox tbDNI;
        private Label label3;
        private Label label2;
        private Label label1;
        private ListBox lsbVerSectorCarga;
        private NumericUpDown nudCapacidad;
        private Label label7;
        private GroupBox groupBox3;
        private ListBox lsbListadoAEntregar;
        private Label label4;
        private Button btnEntregarPaquete;
        private Label lbDatoEntrega;
        private Label label5;
    }
}
