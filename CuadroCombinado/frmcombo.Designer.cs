namespace CuadroCombinado
{
    partial class frmcombo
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
            btnver = new Button();
            button2 = new Button();
            label1 = new Label();
            cmbpais = new ComboBox();
            SuspendLayout();
            // 
            // btnver
            // 
            btnver.Font = new Font("Cambria", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnver.Location = new Point(43, 159);
            btnver.Name = "btnver";
            btnver.Size = new Size(133, 69);
            btnver.TabIndex = 0;
            btnver.Text = "Ver";
            btnver.UseVisualStyleBackColor = true;
            btnver.Click += btnver_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Cambria", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(245, 159);
            button2.Name = "button2";
            button2.Size = new Size(133, 69);
            button2.TabIndex = 1;
            button2.Text = "Salir";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Cambria", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(77, 19);
            label1.Name = "label1";
            label1.Size = new Size(301, 40);
            label1.TabIndex = 2;
            label1.Text = "Seleccione un pais";
            // 
            // cmbpais
            // 
            cmbpais.FormattingEnabled = true;
            cmbpais.Location = new Point(121, 93);
            cmbpais.Name = "cmbpais";
            cmbpais.Size = new Size(176, 28);
            cmbpais.TabIndex = 3;
            cmbpais.SelectedIndexChanged += cmbpais_SelectedIndexChanged;
            // 
            // frmcombo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 267);
            Controls.Add(cmbpais);
            Controls.Add(label1);
            Controls.Add(button2);
            Controls.Add(btnver);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmcombo";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Uso de cuadro combinado";
            Load += frmcombo_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnver;
        private Button button2;
        private Label label1;
        private ComboBox cmbpais;
    }
}