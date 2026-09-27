namespace ExamenUnidad1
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
            textNombre = new TextBox();
            textEdad = new TextBox();
            label1 = new Label();
            label2 = new Label();
            rbM = new RadioButton();
            rbF = new RadioButton();
            rbO = new RadioButton();
            cbD = new CheckBox();
            cbM = new CheckBox();
            cbL = new CheckBox();
            label4 = new Label();
            label5 = new Label();
            button1 = new Button();
            label7 = new Label();
            GBGenero = new GroupBox();
            GBGenero.SuspendLayout();
            SuspendLayout();
            // 
            // textNombre
            // 
            textNombre.Location = new Point(138, 116);
            textNombre.Name = "textNombre";
            textNombre.Size = new Size(243, 31);
            textNombre.TabIndex = 0;
            // 
            // textEdad
            // 
            textEdad.Location = new Point(138, 158);
            textEdad.Name = "textEdad";
            textEdad.Size = new Size(243, 31);
            textEdad.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(23, 116);
            label1.Name = "label1";
            label1.Size = new Size(119, 30);
            label1.TabIndex = 2;
            label1.Text = "NOMBRE:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(23, 164);
            label2.Name = "label2";
            label2.Size = new Size(83, 30);
            label2.TabIndex = 3;
            label2.Text = "EDAD:";
            // 
            // rbM
            // 
            rbM.AutoSize = true;
            rbM.Location = new Point(15, 30);
            rbM.Name = "rbM";
            rbM.Size = new Size(138, 29);
            rbM.TabIndex = 4;
            rbM.TabStop = true;
            rbM.Text = "MASCULINO";
            rbM.UseVisualStyleBackColor = true;
            // 
            // rbF
            // 
            rbF.AutoSize = true;
            rbF.Location = new Point(15, 65);
            rbF.Name = "rbF";
            rbF.Size = new Size(125, 29);
            rbF.TabIndex = 5;
            rbF.TabStop = true;
            rbF.Text = "FEMENINO";
            rbF.UseVisualStyleBackColor = true;
            // 
            // rbO
            // 
            rbO.AutoSize = true;
            rbO.Location = new Point(15, 100);
            rbO.Name = "rbO";
            rbO.Size = new Size(84, 29);
            rbO.TabIndex = 6;
            rbO.TabStop = true;
            rbO.Text = "OTRO";
            rbO.UseVisualStyleBackColor = true;
            // 
            // cbD
            // 
            cbD.AutoSize = true;
            cbD.Location = new Point(228, 253);
            cbD.Name = "cbD";
            cbD.Size = new Size(122, 29);
            cbD.TabIndex = 7;
            cbD.Text = "DEPORTES";
            cbD.UseVisualStyleBackColor = true;
            // 
            // cbM
            // 
            cbM.AutoSize = true;
            cbM.Location = new Point(228, 288);
            cbM.Name = "cbM";
            cbM.Size = new Size(104, 29);
            cbM.TabIndex = 8;
            cbM.Text = "MUSICA";
            cbM.UseVisualStyleBackColor = true;
            // 
            // cbL
            // 
            cbL.AutoSize = true;
            cbL.Location = new Point(228, 323);
            cbL.Name = "cbL";
            cbL.Size = new Size(110, 29);
            cbL.TabIndex = 9;
            cbL.Text = "LECTURA";
            cbL.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(228, 225);
            label4.Name = "label4";
            label4.Size = new Size(130, 30);
            label4.TabIndex = 11;
            label4.Text = "INTERESES";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Black", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(150, 37);
            label5.Name = "label5";
            label5.Size = new Size(397, 38);
            label5.TabIndex = 12;
            label5.Text = "FORMULARIO DE REGISTRO";
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(118, 390);
            button1.Name = "button1";
            button1.Size = new Size(145, 48);
            button1.TabIndex = 13;
            button1.Text = "GUARDAR";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(415, 116);
            label7.Name = "label7";
            label7.Size = new Size(32, 25);
            label7.TabIndex = 15;
            label7.Text = ".....";
            // 
            // GBGenero
            // 
            GBGenero.Controls.Add(rbM);
            GBGenero.Controls.Add(rbF);
            GBGenero.Controls.Add(rbO);
            GBGenero.Location = new Point(23, 225);
            GBGenero.Name = "GBGenero";
            GBGenero.Size = new Size(159, 150);
            GBGenero.TabIndex = 16;
            GBGenero.TabStop = false;
            GBGenero.Text = "GENERO";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(703, 450);
            Controls.Add(GBGenero);
            Controls.Add(label7);
            Controls.Add(button1);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(cbL);
            Controls.Add(cbM);
            Controls.Add(cbD);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textEdad);
            Controls.Add(textNombre);
            Name = "Form1";
            Text = "FORMULARIO DE REGISTRO";
            GBGenero.ResumeLayout(false);
            GBGenero.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textNombre;
        private TextBox textEdad;
        private Label label1;
        private Label label2;
        private RadioButton rbM;
        private RadioButton rbF;
        private RadioButton rbO;
        private CheckBox cbD;
        private CheckBox cbM;
        private CheckBox cbL;
        private Label label4;
        private Label label5;
        private Button button1;
        private Label label7;
        private GroupBox GBGenero;
    }
}
