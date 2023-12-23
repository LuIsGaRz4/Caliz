namespace Sistema.Inventarios
{
    partial class frmSignUser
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
            txtFirstname = new TextBox();
            btnSignIn = new Button();
            cboQuestion = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            txtLastname = new TextBox();
            label3 = new Label();
            txtUsername = new TextBox();
            label4 = new Label();
            txtPassword = new TextBox();
            label5 = new Label();
            txtConfirmPassword = new TextBox();
            label6 = new Label();
            txtAnswer = new TextBox();
            label7 = new Label();
            SuspendLayout();
            // 
            // btnSignIn
            // 
            btnSignIn.Location = new Point(551, 15);
            btnSignIn.Name = "btnSignIn";
            btnSignIn.Size = new Size(75, 23);
            btnSignIn.TabIndex = 0;
            btnSignIn.Text = "Registrar";
            btnSignIn.UseVisualStyleBackColor = true;
            btnSignIn.Click += btnSignIn_Click;
            // 
            // txtFirstname
            // 
            txtFirstname.AcceptsTab = true;
            txtFirstname.Location = new Point(174, 12);
            txtFirstname.Name = "txtFirstname";
            txtFirstname.Size = new Size(210, 23);
            txtFirstname.TabIndex = 1;
            // 
            // cboQuestion
            // 
            cboQuestion.FormattingEnabled = true;
            cboQuestion.Items.AddRange(new object[] { "¿Cual fue el nombre de tu primera mascota?", "¿Cual es tu pelicula favorita?", "¿Cual es el nombre de la calle en que creciste?", "¿Cual es el modelo de tu auto favorito?", "¿Cual es el nombre de tu mejor amigo de la infancia?" });
            cboQuestion.Location = new Point(174, 188);
            cboQuestion.Name = "cboQuestion";
            cboQuestion.Size = new Size(210, 23);
            cboQuestion.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(117, 15);
            label1.Name = "label1";
            label1.Size = new Size(51, 15);
            label1.TabIndex = 8;
            label1.Text = "Nombre";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(117, 44);
            label2.Name = "label2";
            label2.Size = new Size(51, 15);
            label2.TabIndex = 10;
            label2.Text = "Apellido";
            // 
            // txtLastname
            // 
            txtLastname.AcceptsTab = true;
            txtLastname.Location = new Point(174, 41);
            txtLastname.Name = "txtLastname";
            txtLastname.Size = new Size(210, 23);
            txtLastname.TabIndex = 9;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(136, 73);
            label3.Name = "label3";
            label3.Size = new Size(32, 15);
            label3.TabIndex = 12;
            label3.Text = "Alias";
            // 
            // txtUsername
            // 
            txtUsername.AcceptsTab = true;
            txtUsername.Location = new Point(174, 70);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(210, 23);
            txtUsername.TabIndex = 11;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(101, 102);
            label4.Name = "label4";
            label4.Size = new Size(67, 15);
            label4.TabIndex = 14;
            label4.Text = "Contraseña";
            // 
            // txtPassword
            // 
            txtPassword.AcceptsTab = true;
            txtPassword.Location = new Point(174, 99);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(210, 23);
            txtPassword.TabIndex = 13;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(50, 131);
            label5.Name = "label5";
            label5.Size = new Size(118, 15);
            label5.TabIndex = 16;
            label5.Text = "Confirme contraseña";
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.AcceptsTab = true;
            txtConfirmPassword.Location = new Point(174, 128);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.PasswordChar = '*';
            txtConfirmPassword.Size = new Size(210, 23);
            txtConfirmPassword.TabIndex = 15;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(108, 220);
            label6.Name = "label6";
            label6.Size = new Size(60, 15);
            label6.TabIndex = 18;
            label6.Text = "Respuesta";
            // 
            // txtAnswer
            // 
            txtAnswer.AcceptsTab = true;
            txtAnswer.Location = new Point(174, 217);
            txtAnswer.Name = "txtAnswer";
            txtAnswer.Size = new Size(210, 23);
            txtAnswer.TabIndex = 17;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(136, 170);
            label7.Name = "label7";
            label7.Size = new Size(277, 15);
            label7.TabIndex = 19;
            label7.Text = "Elija una pregunta para recuperación de contraseña";
            // 
            // frmSignUser
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(btnSignIn);
            Controls.Add(txtAnswer);
            Controls.Add(label5);
            Controls.Add(txtConfirmPassword);
            Controls.Add(label4);
            Controls.Add(txtPassword);
            Controls.Add(label3);
            Controls.Add(txtUsername);
            Controls.Add(label2);
            Controls.Add(txtLastname);
            Controls.Add(label1);
            Controls.Add(cboQuestion);
            Controls.Add(txtFirstname);
            
            Name = "frmSignUser";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtFirstname;
        private TextBox txtLastname;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtConfirmPassword;
        private ComboBox cboQuestion;
        private TextBox txtAnswer;
        private Button btnSignIn;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
    }
}