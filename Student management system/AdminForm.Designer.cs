namespace Student_management_system
{
    partial class AdminForm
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
            this.button1 = new System.Windows.Forms.Button();
            this.Back_Btn = new System.Windows.Forms.Button();
            this.AdminorStudnet_txtbox = new System.Windows.Forms.TextBox();
            this.Password_Txtbox = new System.Windows.Forms.TextBox();
            this.Admin_radio_btun = new System.Windows.Forms.RadioButton();
            this.Student_radio_btn = new System.Windows.Forms.RadioButton();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(198, 250);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(113, 49);
            this.button1.TabIndex = 0;
            this.button1.Text = "Log in";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Back_Btn
            // 
            this.Back_Btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Back_Btn.Location = new System.Drawing.Point(360, 250);
            this.Back_Btn.Name = "Back_Btn";
            this.Back_Btn.Size = new System.Drawing.Size(113, 49);
            this.Back_Btn.TabIndex = 0;
            this.Back_Btn.Text = "Back";
            this.Back_Btn.UseVisualStyleBackColor = true;
            this.Back_Btn.Click += new System.EventHandler(this.Back_Btn_Click);
            // 
            // AdminorStudnet_txtbox
            // 
            this.AdminorStudnet_txtbox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdminorStudnet_txtbox.Location = new System.Drawing.Point(198, 56);
            this.AdminorStudnet_txtbox.Multiline = true;
            this.AdminorStudnet_txtbox.Name = "AdminorStudnet_txtbox";
            this.AdminorStudnet_txtbox.Size = new System.Drawing.Size(264, 25);
            this.AdminorStudnet_txtbox.TabIndex = 1;
            // 
            // Password_Txtbox
            // 
            this.Password_Txtbox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Password_Txtbox.Location = new System.Drawing.Point(198, 106);
            this.Password_Txtbox.Multiline = true;
            this.Password_Txtbox.Name = "Password_Txtbox";
            this.Password_Txtbox.Size = new System.Drawing.Size(264, 28);
            this.Password_Txtbox.TabIndex = 1;
            // 
            // Admin_radio_btun
            // 
            this.Admin_radio_btun.AutoSize = true;
            this.Admin_radio_btun.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Admin_radio_btun.Location = new System.Drawing.Point(198, 186);
            this.Admin_radio_btun.Name = "Admin_radio_btun";
            this.Admin_radio_btun.Size = new System.Drawing.Size(86, 29);
            this.Admin_radio_btun.TabIndex = 2;
            this.Admin_radio_btun.TabStop = true;
            this.Admin_radio_btun.Text = "Admin";
            this.Admin_radio_btun.UseVisualStyleBackColor = true;
            // 
            // Student_radio_btn
            // 
            this.Student_radio_btn.AutoSize = true;
            this.Student_radio_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Student_radio_btn.Location = new System.Drawing.Point(364, 186);
            this.Student_radio_btn.Name = "Student_radio_btn";
            this.Student_radio_btn.Size = new System.Drawing.Size(98, 29);
            this.Student_radio_btn.TabIndex = 2;
            this.Student_radio_btn.TabStop = true;
            this.Student_radio_btn.Text = "Student";
            this.Student_radio_btn.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(27, 56);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(142, 25);
            this.label1.TabIndex = 3;
            this.label1.Text = "Admin/Student";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(47, 114);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(98, 25);
            this.label2.TabIndex = 3;
            this.label2.Text = "Password";
            // 
            // AdminForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(636, 369);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Student_radio_btn);
            this.Controls.Add(this.Admin_radio_btun);
            this.Controls.Add(this.Password_Txtbox);
            this.Controls.Add(this.AdminorStudnet_txtbox);
            this.Controls.Add(this.Back_Btn);
            this.Controls.Add(this.button1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "AdminForm";
            this.Text = "AdminForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button Back_Btn;
        private System.Windows.Forms.TextBox AdminorStudnet_txtbox;
        private System.Windows.Forms.TextBox Password_Txtbox;
        private System.Windows.Forms.RadioButton Admin_radio_btun;
        private System.Windows.Forms.RadioButton Student_radio_btn;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}