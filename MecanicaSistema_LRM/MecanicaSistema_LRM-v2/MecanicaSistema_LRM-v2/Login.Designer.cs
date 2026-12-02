namespace MecanicaSistema_LRM
{
    partial class Login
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
            label2 = new Label();
            txtlogin = new TextBox();
            txtsenha = new TextBox();
            btnLogar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(208, 160);
            label1.Name = "label1";
            label1.Size = new Size(69, 30);
            label1.TabIndex = 0;
            label1.Text = "Login";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(204, 213);
            label2.Name = "label2";
            label2.Size = new Size(73, 30);
            label2.TabIndex = 1;
            label2.Text = "Senha";
            // 
            // txtlogin
            // 
            txtlogin.Location = new Point(283, 167);
            txtlogin.Name = "txtlogin";
            txtlogin.Size = new Size(235, 23);
            txtlogin.TabIndex = 2;
            // 
            // txtsenha
            // 
            txtsenha.Location = new Point(283, 220);
            txtsenha.Name = "txtsenha";
            txtsenha.Size = new Size(235, 23);
            txtsenha.TabIndex = 3;
            // 
            // btnLogar
            // 
            btnLogar.ForeColor = Color.Black;
            btnLogar.Location = new Point(336, 363);
            btnLogar.Name = "btnLogar";
            btnLogar.Size = new Size(141, 38);
            btnLogar.TabIndex = 4;
            btnLogar.Text = "Logar";
            btnLogar.UseVisualStyleBackColor = true;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLogar);
            Controls.Add(txtsenha);
            Controls.Add(txtlogin);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Login";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtlogin;
        private TextBox txtsenha;
        private Button btnLogar;
    }
}
