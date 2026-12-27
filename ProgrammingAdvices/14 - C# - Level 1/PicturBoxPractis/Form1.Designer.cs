namespace PicturBoxPractis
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
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.rbBoyImage = new System.Windows.Forms.RadioButton();
            this.ebGirlImage = new System.Windows.Forms.RadioButton();
            this.rbBookImage = new System.Windows.Forms.RadioButton();
            this.rbPenImage = new System.Windows.Forms.RadioButton();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(373, 32);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(538, 353);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // rbBoyImage
            // 
            this.rbBoyImage.AutoSize = true;
            this.rbBoyImage.Location = new System.Drawing.Point(273, 446);
            this.rbBoyImage.Name = "rbBoyImage";
            this.rbBoyImage.Size = new System.Drawing.Size(61, 24);
            this.rbBoyImage.TabIndex = 1;
            this.rbBoyImage.TabStop = true;
            this.rbBoyImage.Text = "Boy";
            this.rbBoyImage.UseVisualStyleBackColor = true;
            this.rbBoyImage.CheckedChanged += new System.EventHandler(this.rbBoyImage_CheckedChanged);
            // 
            // ebGirlImage
            // 
            this.ebGirlImage.AutoSize = true;
            this.ebGirlImage.Location = new System.Drawing.Point(500, 446);
            this.ebGirlImage.Name = "ebGirlImage";
            this.ebGirlImage.Size = new System.Drawing.Size(58, 24);
            this.ebGirlImage.TabIndex = 2;
            this.ebGirlImage.TabStop = true;
            this.ebGirlImage.Text = "Girl";
            this.ebGirlImage.UseVisualStyleBackColor = true;
            this.ebGirlImage.CheckedChanged += new System.EventHandler(this.ebGirlImage_CheckedChanged);
            // 
            // rbBookImage
            // 
            this.rbBookImage.AutoSize = true;
            this.rbBookImage.Location = new System.Drawing.Point(727, 446);
            this.rbBookImage.Name = "rbBookImage";
            this.rbBookImage.Size = new System.Drawing.Size(71, 24);
            this.rbBookImage.TabIndex = 3;
            this.rbBookImage.TabStop = true;
            this.rbBookImage.Text = "Book";
            this.rbBookImage.UseVisualStyleBackColor = true;
            this.rbBookImage.CheckedChanged += new System.EventHandler(this.rbBookImage_CheckedChanged);
            // 
            // rbPenImage
            // 
            this.rbPenImage.AutoSize = true;
            this.rbPenImage.Location = new System.Drawing.Point(932, 446);
            this.rbPenImage.Name = "rbPenImage";
            this.rbPenImage.Size = new System.Drawing.Size(62, 24);
            this.rbPenImage.TabIndex = 4;
            this.rbPenImage.TabStop = true;
            this.rbPenImage.Text = "Pen";
            this.rbPenImage.UseVisualStyleBackColor = true;
            this.rbPenImage.CheckedChanged += new System.EventHandler(this.rbPenImage_CheckedChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1333, 523);
            this.Controls.Add(this.rbPenImage);
            this.Controls.Add(this.rbBookImage);
            this.Controls.Add(this.ebGirlImage);
            this.Controls.Add(this.rbBoyImage);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.RadioButton rbBoyImage;
        private System.Windows.Forms.RadioButton ebGirlImage;
        private System.Windows.Forms.RadioButton rbBookImage;
        private System.Windows.Forms.RadioButton rbPenImage;
    }
}

