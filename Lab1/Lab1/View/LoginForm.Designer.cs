namespace Lab1
{
    partial class LoginForm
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
            button1 = new Button();
            button2 = new Button();
            Text = new Label();
            Password = new Label();
            Login = new TextBox();
            textBox2 = new TextBox();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(336, 298);
            button1.Name = "button1";
            button1.Size = new Size(145, 29);
            button1.TabIndex = 0;
            button1.Text = "Увійти";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(336, 333);
            button2.Name = "button2";
            button2.Size = new Size(145, 29);
            button2.TabIndex = 1;
            button2.Text = "Зареєструватися";
            button2.UseVisualStyleBackColor = true;
            // 
            // Text
            // 
            Text.AutoSize = true;
            Text.Location = new Point(368, 139);
            Text.Name = "Text";
            Text.Size = new Size(100, 20);
            Text.TabIndex = 2;
            Text.Text = "Введіть логін";
            // 
            // Password
            // 
            Password.AutoSize = true;
            Password.Location = new Point(356, 205);
            Password.Name = "Password";
            Password.Size = new Size(115, 20);
            Password.TabIndex = 3;
            Password.Text = "Введіть пароль";
            // 
            // Login
            // 
            Login.Location = new Point(356, 162);
            Login.Name = "Login";
            Login.Size = new Size(125, 27);
            Login.TabIndex = 4;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(356, 228);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(125, 27);
            textBox2.TabIndex = 5;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(textBox2);
            Controls.Add(Login);
            Controls.Add(Password);
            Controls.Add(Text);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "LoginForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private Label Text;
        private Label Password;
        private TextBox Login;
        private TextBox textBox2;
    }
}
