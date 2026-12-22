namespace Messages
{
    partial class Form1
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
            this.btnShowNormalMessage = new System.Windows.Forms.Button();
            this.btnShowNormalMessageWithTitle = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnShowNormalMessage
            // 
            this.btnShowNormalMessage.Location = new System.Drawing.Point(31, 122);
            this.btnShowNormalMessage.Name = "btnShowNormalMessage";
            this.btnShowNormalMessage.Size = new System.Drawing.Size(249, 58);
            this.btnShowNormalMessage.TabIndex = 0;
            this.btnShowNormalMessage.Text = "simpel message";
            this.btnShowNormalMessage.UseVisualStyleBackColor = true;
            this.btnShowNormalMessage.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnShowNormalMessageWithTitle
            // 
            this.btnShowNormalMessageWithTitle.Location = new System.Drawing.Point(31, 238);
            this.btnShowNormalMessageWithTitle.Name = "btnShowNormalMessageWithTitle";
            this.btnShowNormalMessageWithTitle.Size = new System.Drawing.Size(249, 64);
            this.btnShowNormalMessageWithTitle.TabIndex = 1;
            this.btnShowNormalMessageWithTitle.Text = "simpel message With Title";
            this.btnShowNormalMessageWithTitle.UseVisualStyleBackColor = true;
            this.btnShowNormalMessageWithTitle.Click += new System.EventHandler(this.btnShowNormalMessageWithTitle_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(31, 328);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(249, 64);
            this.button1.TabIndex = 2;
            this.button1.Text = "simpel message With Title And Ok,Cancel btn";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(31, 424);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(349, 70);
            this.button2.TabIndex = 3;
            this.button2.Text = "simpel message With Title And Ok,Cancel btn if enter any button show message";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(413, 424);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(349, 70);
            this.button3.TabIndex = 4;
            this.button3.Text = "simpel message With Title And Ok,Cancel btn if enter any button show message and " +
    "icon";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button4
            // 
            this.button4.FlatAppearance.BorderColor = System.Drawing.Color.Cyan;
            this.button4.FlatAppearance.BorderSize = 5;
            this.button4.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button4.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button4.Location = new System.Drawing.Point(413, 110);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(349, 70);
            this.button4.TabIndex = 5;
            this.button4.Text = "Message With defult Button";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1167, 580);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnShowNormalMessageWithTitle);
            this.Controls.Add(this.btnShowNormalMessage);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnShowNormalMessage;
        private System.Windows.Forms.Button btnShowNormalMessageWithTitle;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
    }
}

