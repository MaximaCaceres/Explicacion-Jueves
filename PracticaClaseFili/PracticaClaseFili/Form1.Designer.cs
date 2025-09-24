namespace PracticaClaseFili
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
            txtMostrar = new TextBox();
            btnAbrir = new Button();
            btnGuardar = new Button();
            txtPatente = new TextBox();
            btnActualizar = new Button();
            btnAgregar = new Button();
            txtImporte = new TextBox();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // txtMostrar
            // 
            txtMostrar.Location = new Point(12, 12);
            txtMostrar.Multiline = true;
            txtMostrar.Name = "txtMostrar";
            txtMostrar.Size = new Size(247, 222);
            txtMostrar.TabIndex = 0;
            // 
            // btnAbrir
            // 
            btnAbrir.Location = new Point(265, 12);
            btnAbrir.Name = "btnAbrir";
            btnAbrir.Size = new Size(75, 51);
            btnAbrir.TabIndex = 1;
            btnAbrir.Text = "Abrir";
            btnAbrir.UseVisualStyleBackColor = true;
            btnAbrir.Click += btnAbrir_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(265, 69);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 51);
            btnGuardar.TabIndex = 2;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // txtPatente
            // 
            txtPatente.Location = new Point(346, 154);
            txtPatente.Name = "txtPatente";
            txtPatente.Size = new Size(100, 23);
            txtPatente.TabIndex = 3;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(265, 126);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(75, 51);
            btnActualizar.TabIndex = 4;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(265, 183);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(75, 51);
            btnAgregar.TabIndex = 5;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // txtImporte
            // 
            txtImporte.Location = new Point(346, 211);
            txtImporte.Name = "txtImporte";
            txtImporte.Size = new Size(100, 23);
            txtImporte.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(346, 136);
            label1.Name = "label1";
            label1.Size = new Size(47, 15);
            label1.TabIndex = 7;
            label1.Text = "Patente";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(346, 193);
            label2.Name = "label2";
            label2.Size = new Size(49, 15);
            label2.TabIndex = 8;
            label2.Text = "Importe";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(453, 247);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtImporte);
            Controls.Add(btnAgregar);
            Controls.Add(btnActualizar);
            Controls.Add(txtPatente);
            Controls.Add(btnGuardar);
            Controls.Add(btnAbrir);
            Controls.Add(txtMostrar);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtMostrar;
        private Button btnAbrir;
        private Button btnGuardar;
        private TextBox txtPatente;
        private Button btnActualizar;
        private Button btnAgregar;
        private TextBox txtImporte;
        private Label label1;
        private Label label2;
    }
}
