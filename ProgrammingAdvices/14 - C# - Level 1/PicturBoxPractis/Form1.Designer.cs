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
            this.rbGirlImage = new System.Windows.Forms.RadioButton();
            this.rbBookImage = new System.Windows.Forms.RadioButton();
            this.rbPenImage = new System.Windows.Forms.RadioButton();
            this.lblImageName = new System.Windows.Forms.Label();
            this.btnBackImage = new System.Windows.Forms.Button();
            this.btnNextImage = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::PicturBoxPractis.Properties.Resources.Boy;
            this.pictureBox1.Location = new System.Drawing.Point(376, 66);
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
            this.rbBoyImage.Tag = "Boy";
            this.rbBoyImage.Text = "Boy";
            this.rbBoyImage.UseVisualStyleBackColor = true;
            this.rbBoyImage.CheckedChanged += new System.EventHandler(this.rbBoyImage_CheckedChanged);
            // 
            // rbGirlImage
            // 
            this.rbGirlImage.AutoSize = true;
            this.rbGirlImage.Location = new System.Drawing.Point(500, 446);
            this.rbGirlImage.Name = "rbGirlImage";
            this.rbGirlImage.Size = new System.Drawing.Size(58, 24);
            this.rbGirlImage.TabIndex = 2;
            this.rbGirlImage.TabStop = true;
            this.rbGirlImage.Tag = "Girl";
            this.rbGirlImage.Text = "Girl";
            this.rbGirlImage.UseVisualStyleBackColor = true;
            this.rbGirlImage.CheckedChanged += new System.EventHandler(this.ebGirlImage_CheckedChanged);
            // 
            // rbBookImage
            // 
            this.rbBookImage.AutoSize = true;
            this.rbBookImage.Location = new System.Drawing.Point(727, 446);
            this.rbBookImage.Name = "rbBookImage";
            this.rbBookImage.Size = new System.Drawing.Size(71, 24);
            this.rbBookImage.TabIndex = 3;
            this.rbBookImage.TabStop = true;
            this.rbBookImage.Tag = "Book";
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
            this.rbPenImage.Tag = "Pen";
            this.rbPenImage.Text = "Pen";
            this.rbPenImage.UseVisualStyleBackColor = true;
            this.rbPenImage.CheckedChanged += new System.EventHandler(this.rbPenImage_CheckedChanged);
            // 
            // lblImageName
            // 
            this.lblImageName.AutoSize = true;
            this.lblImageName.Font = new System.Drawing.Font("OCR A Extended", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblImageName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblImageName.Location = new System.Drawing.Point(557, 9);
            this.lblImageName.Name = "lblImageName";
            this.lblImageName.Size = new System.Drawing.Size(143, 41);
            this.lblImageName.TabIndex = 5;
            this.lblImageName.Text = "Titel";
            // 
            // btnBackImage
            // 
            this.btnBackImage.Location = new System.Drawing.Point(273, 66);
            this.btnBackImage.Name = "btnBackImage";
            this.btnBackImage.Size = new System.Drawing.Size(97, 353);
            this.btnBackImage.TabIndex = 6;
            this.btnBackImage.Text = "< Back";
            this.btnBackImage.UseVisualStyleBackColor = true;
            this.btnBackImage.Click += new System.EventHandler(this.btnBackImage_Click);
            // 
            // btnNextImage
            // 
            this.btnNextImage.Location = new System.Drawing.Point(919, 66);
            this.btnNextImage.Name = "btnNextImage";
            this.btnNextImage.Size = new System.Drawing.Size(96, 353);
            this.btnNextImage.TabIndex = 7;
            this.btnNextImage.Text = "Next >";
            this.btnNextImage.UseVisualStyleBackColor = true;
            this.btnNextImage.Click += new System.EventHandler(this.btnNextImage_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1333, 523);
            this.Controls.Add(this.btnNextImage);
            this.Controls.Add(this.btnBackImage);
            this.Controls.Add(this.lblImageName);
            this.Controls.Add(this.rbPenImage);
            this.Controls.Add(this.rbBookImage);
            this.Controls.Add(this.rbGirlImage);
            this.Controls.Add(this.rbBoyImage);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.RadioButton rbBoyImage;
        private System.Windows.Forms.RadioButton rbGirlImage;
        private System.Windows.Forms.RadioButton rbBookImage;
        private System.Windows.Forms.RadioButton rbPenImage;
        private System.Windows.Forms.Label lblImageName;
        private System.Windows.Forms.Button btnBackImage;
        private System.Windows.Forms.Button btnNextImage;
    }
}

