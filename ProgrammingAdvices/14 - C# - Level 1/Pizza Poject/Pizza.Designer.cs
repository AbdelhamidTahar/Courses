namespace Pizza_Poject
{
    partial class Pizza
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
            this.label1 = new System.Windows.Forms.Label();
            this.grbCrustType = new System.Windows.Forms.GroupBox();
            this.rdbThinkCrusts = new System.Windows.Forms.RadioButton();
            this.rdbThinCrust = new System.Windows.Forms.RadioButton();
            this.grbWhereToEat = new System.Windows.Forms.GroupBox();
            this.rdbEatOutChoice = new System.Windows.Forms.RadioButton();
            this.rdbEatInChoice = new System.Windows.Forms.RadioButton();
            this.grbToppings = new System.Windows.Forms.GroupBox();
            this.chkGreenPeppersChoice = new System.Windows.Forms.CheckBox();
            this.chkOlivesChoice = new System.Windows.Forms.CheckBox();
            this.chkOnionChoice = new System.Windows.Forms.CheckBox();
            this.chkTomatoesChoice = new System.Windows.Forms.CheckBox();
            this.chkMushroomsChoice = new System.Windows.Forms.CheckBox();
            this.chkExtraCheesChoice = new System.Windows.Forms.CheckBox();
            this.grbOrderSummary = new System.Windows.Forms.GroupBox();
            this.lblSizeContant = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblCrustContant = new System.Windows.Forms.Label();
            this.lblToppingsContant = new System.Windows.Forms.Label();
            this.lblTotalPriceContant = new System.Windows.Forms.Label();
            this.lblTotalPrice = new System.Windows.Forms.Label();
            this.lblWhereToEat = new System.Windows.Forms.Label();
            this.lblCrustType = new System.Windows.Forms.Label();
            this.lblToppings = new System.Windows.Forms.Label();
            this.lblSize = new System.Windows.Forms.Label();
            this.grbSizeChoice = new System.Windows.Forms.GroupBox();
            this.rdbLargChoise = new System.Windows.Forms.RadioButton();
            this.rdbMeduimChoise = new System.Windows.Forms.RadioButton();
            this.rdbSmallChoise = new System.Windows.Forms.RadioButton();
            this.btnOrderPizza = new System.Windows.Forms.Button();
            this.btnResetForm = new System.Windows.Forms.Button();
            this.grbCrustType.SuspendLayout();
            this.grbWhereToEat.SuspendLayout();
            this.grbToppings.SuspendLayout();
            this.grbOrderSummary.SuspendLayout();
            this.grbSizeChoice.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Snap ITC", 36F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(290, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(754, 93);
            this.label1.TabIndex = 0;
            this.label1.Text = "Make Your Pizza";
            // 
            // grbCrustType
            // 
            this.grbCrustType.Controls.Add(this.rdbThinkCrusts);
            this.grbCrustType.Controls.Add(this.rdbThinCrust);
            this.grbCrustType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grbCrustType.Location = new System.Drawing.Point(30, 448);
            this.grbCrustType.Name = "grbCrustType";
            this.grbCrustType.Size = new System.Drawing.Size(209, 131);
            this.grbCrustType.TabIndex = 5;
            this.grbCrustType.TabStop = false;
            this.grbCrustType.Text = "Crust Type";
            // 
            // rdbThinkCrusts
            // 
            this.rdbThinkCrusts.AutoSize = true;
            this.rdbThinkCrusts.Location = new System.Drawing.Point(28, 81);
            this.rdbThinkCrusts.Name = "rdbThinkCrusts";
            this.rdbThinkCrusts.Size = new System.Drawing.Size(128, 26);
            this.rdbThinkCrusts.TabIndex = 3;
            this.rdbThinkCrusts.Tag = "10";
            this.rdbThinkCrusts.Text = "Think Crust";
            this.rdbThinkCrusts.UseVisualStyleBackColor = true;
            this.rdbThinkCrusts.CheckedChanged += new System.EventHandler(this.rdbThinkCrusts_CheckedChanged);
            // 
            // rdbThinCrust
            // 
            this.rdbThinCrust.AutoSize = true;
            this.rdbThinCrust.Checked = true;
            this.rdbThinCrust.Location = new System.Drawing.Point(28, 33);
            this.rdbThinCrust.Name = "rdbThinCrust";
            this.rdbThinCrust.Size = new System.Drawing.Size(119, 26);
            this.rdbThinCrust.TabIndex = 2;
            this.rdbThinCrust.TabStop = true;
            this.rdbThinCrust.Tag = "5";
            this.rdbThinCrust.Text = "Thin Crust";
            this.rdbThinCrust.UseVisualStyleBackColor = true;
            this.rdbThinCrust.CheckedChanged += new System.EventHandler(this.rdbThinCrust_CheckedChanged);
            // 
            // grbWhereToEat
            // 
            this.grbWhereToEat.Controls.Add(this.rdbEatOutChoice);
            this.grbWhereToEat.Controls.Add(this.rdbEatInChoice);
            this.grbWhereToEat.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grbWhereToEat.Location = new System.Drawing.Point(387, 465);
            this.grbWhereToEat.Name = "grbWhereToEat";
            this.grbWhereToEat.Size = new System.Drawing.Size(382, 88);
            this.grbWhereToEat.TabIndex = 6;
            this.grbWhereToEat.TabStop = false;
            this.grbWhereToEat.Text = "Where To Eat";
            // 
            // rdbEatOutChoice
            // 
            this.rdbEatOutChoice.AutoSize = true;
            this.rdbEatOutChoice.Location = new System.Drawing.Point(207, 33);
            this.rdbEatOutChoice.Name = "rdbEatOutChoice";
            this.rdbEatOutChoice.Size = new System.Drawing.Size(96, 26);
            this.rdbEatOutChoice.TabIndex = 3;
            this.rdbEatOutChoice.Text = "Eat Out";
            this.rdbEatOutChoice.UseVisualStyleBackColor = true;
            this.rdbEatOutChoice.CheckedChanged += new System.EventHandler(this.rdbEatOutChoice_CheckedChanged);
            // 
            // rdbEatInChoice
            // 
            this.rdbEatInChoice.AutoSize = true;
            this.rdbEatInChoice.Checked = true;
            this.rdbEatInChoice.Location = new System.Drawing.Point(28, 33);
            this.rdbEatInChoice.Name = "rdbEatInChoice";
            this.rdbEatInChoice.Size = new System.Drawing.Size(81, 26);
            this.rdbEatInChoice.TabIndex = 2;
            this.rdbEatInChoice.TabStop = true;
            this.rdbEatInChoice.Text = "Eat In";
            this.rdbEatInChoice.UseVisualStyleBackColor = true;
            this.rdbEatInChoice.CheckedChanged += new System.EventHandler(this.rdbEatInChoice_CheckedChanged);
            // 
            // grbToppings
            // 
            this.grbToppings.Controls.Add(this.chkGreenPeppersChoice);
            this.grbToppings.Controls.Add(this.chkOlivesChoice);
            this.grbToppings.Controls.Add(this.chkOnionChoice);
            this.grbToppings.Controls.Add(this.chkTomatoesChoice);
            this.grbToppings.Controls.Add(this.chkMushroomsChoice);
            this.grbToppings.Controls.Add(this.chkExtraCheesChoice);
            this.grbToppings.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grbToppings.Location = new System.Drawing.Point(387, 131);
            this.grbToppings.Name = "grbToppings";
            this.grbToppings.Size = new System.Drawing.Size(382, 287);
            this.grbToppings.TabIndex = 7;
            this.grbToppings.TabStop = false;
            this.grbToppings.Text = "Toppings";
            // 
            // chkGreenPeppersChoice
            // 
            this.chkGreenPeppersChoice.AutoSize = true;
            this.chkGreenPeppersChoice.Location = new System.Drawing.Point(207, 168);
            this.chkGreenPeppersChoice.Name = "chkGreenPeppersChoice";
            this.chkGreenPeppersChoice.Size = new System.Drawing.Size(158, 26);
            this.chkGreenPeppersChoice.TabIndex = 5;
            this.chkGreenPeppersChoice.Tag = "4";
            this.chkGreenPeppersChoice.Text = "Green Peppers";
            this.chkGreenPeppersChoice.UseVisualStyleBackColor = true;
            this.chkGreenPeppersChoice.CheckedChanged += new System.EventHandler(this.chkGreenPeppersChoice_CheckedChanged);
            // 
            // chkOlivesChoice
            // 
            this.chkOlivesChoice.AutoSize = true;
            this.chkOlivesChoice.Location = new System.Drawing.Point(207, 104);
            this.chkOlivesChoice.Name = "chkOlivesChoice";
            this.chkOlivesChoice.Size = new System.Drawing.Size(86, 26);
            this.chkOlivesChoice.TabIndex = 4;
            this.chkOlivesChoice.Tag = "4";
            this.chkOlivesChoice.Text = "Olives";
            this.chkOlivesChoice.UseVisualStyleBackColor = true;
            this.chkOlivesChoice.CheckedChanged += new System.EventHandler(this.chkOlivesChoice_CheckedChanged);
            // 
            // chkOnionChoice
            // 
            this.chkOnionChoice.AutoSize = true;
            this.chkOnionChoice.Location = new System.Drawing.Point(207, 40);
            this.chkOnionChoice.Name = "chkOnionChoice";
            this.chkOnionChoice.Size = new System.Drawing.Size(84, 26);
            this.chkOnionChoice.TabIndex = 3;
            this.chkOnionChoice.Tag = "4";
            this.chkOnionChoice.Text = "Onion";
            this.chkOnionChoice.UseVisualStyleBackColor = true;
            this.chkOnionChoice.CheckedChanged += new System.EventHandler(this.chkOnionChoice_CheckedChanged);
            // 
            // chkTomatoesChoice
            // 
            this.chkTomatoesChoice.AutoSize = true;
            this.chkTomatoesChoice.Location = new System.Drawing.Point(20, 168);
            this.chkTomatoesChoice.Name = "chkTomatoesChoice";
            this.chkTomatoesChoice.Size = new System.Drawing.Size(116, 26);
            this.chkTomatoesChoice.TabIndex = 2;
            this.chkTomatoesChoice.Tag = "4";
            this.chkTomatoesChoice.Text = "Tomatoes";
            this.chkTomatoesChoice.UseVisualStyleBackColor = true;
            this.chkTomatoesChoice.CheckedChanged += new System.EventHandler(this.chkTomatoesChoice_CheckedChanged);
            // 
            // chkMushroomsChoice
            // 
            this.chkMushroomsChoice.AutoSize = true;
            this.chkMushroomsChoice.Location = new System.Drawing.Point(20, 104);
            this.chkMushroomsChoice.Name = "chkMushroomsChoice";
            this.chkMushroomsChoice.Size = new System.Drawing.Size(128, 26);
            this.chkMushroomsChoice.TabIndex = 1;
            this.chkMushroomsChoice.Tag = "4";
            this.chkMushroomsChoice.Text = "Mushrooms";
            this.chkMushroomsChoice.UseVisualStyleBackColor = true;
            this.chkMushroomsChoice.CheckedChanged += new System.EventHandler(this.chkMushroomsChoice_CheckedChanged);
            // 
            // chkExtraCheesChoice
            // 
            this.chkExtraCheesChoice.AutoSize = true;
            this.chkExtraCheesChoice.Location = new System.Drawing.Point(20, 40);
            this.chkExtraCheesChoice.Name = "chkExtraCheesChoice";
            this.chkExtraCheesChoice.Size = new System.Drawing.Size(135, 26);
            this.chkExtraCheesChoice.TabIndex = 0;
            this.chkExtraCheesChoice.Tag = "4";
            this.chkExtraCheesChoice.Text = "Extra Chees";
            this.chkExtraCheesChoice.UseVisualStyleBackColor = true;
            this.chkExtraCheesChoice.CheckedChanged += new System.EventHandler(this.chkExtraCheesChoice_CheckedChanged);
            // 
            // grbOrderSummary
            // 
            this.grbOrderSummary.Controls.Add(this.lblSizeContant);
            this.grbOrderSummary.Controls.Add(this.label5);
            this.grbOrderSummary.Controls.Add(this.lblCrustContant);
            this.grbOrderSummary.Controls.Add(this.lblToppingsContant);
            this.grbOrderSummary.Controls.Add(this.lblTotalPriceContant);
            this.grbOrderSummary.Controls.Add(this.lblTotalPrice);
            this.grbOrderSummary.Controls.Add(this.lblWhereToEat);
            this.grbOrderSummary.Controls.Add(this.lblCrustType);
            this.grbOrderSummary.Controls.Add(this.lblToppings);
            this.grbOrderSummary.Controls.Add(this.lblSize);
            this.grbOrderSummary.Location = new System.Drawing.Point(802, 105);
            this.grbOrderSummary.Name = "grbOrderSummary";
            this.grbOrderSummary.Size = new System.Drawing.Size(695, 498);
            this.grbOrderSummary.TabIndex = 8;
            this.grbOrderSummary.TabStop = false;
            this.grbOrderSummary.Text = "Order Summary";
            // 
            // lblSizeContant
            // 
            this.lblSizeContant.AutoSize = true;
            this.lblSizeContant.Location = new System.Drawing.Point(71, 69);
            this.lblSizeContant.Name = "lblSizeContant";
            this.lblSizeContant.Size = new System.Drawing.Size(41, 20);
            this.lblSizeContant.TabIndex = 9;
            this.lblSizeContant.Text = "Larg";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(139, 338);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(52, 20);
            this.label5.TabIndex = 8;
            this.label5.Text = "Eat In";
            // 
            // lblCrustContant
            // 
            this.lblCrustContant.AutoSize = true;
            this.lblCrustContant.Location = new System.Drawing.Point(131, 237);
            this.lblCrustContant.Name = "lblCrustContant";
            this.lblCrustContant.Size = new System.Drawing.Size(81, 20);
            this.lblCrustContant.TabIndex = 7;
            this.lblCrustContant.Text = "Thin Crust";
            // 
            // lblToppingsContant
            // 
            this.lblToppingsContant.AutoSize = true;
            this.lblToppingsContant.Location = new System.Drawing.Point(51, 160);
            this.lblToppingsContant.Name = "lblToppingsContant";
            this.lblToppingsContant.Size = new System.Drawing.Size(98, 20);
            this.lblToppingsContant.TabIndex = 6;
            this.lblToppingsContant.Text = "No Toppings";
            // 
            // lblTotalPriceContant
            // 
            this.lblTotalPriceContant.AutoSize = true;
            this.lblTotalPriceContant.Font = new System.Drawing.Font("MV Boli", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalPriceContant.ForeColor = System.Drawing.Color.Green;
            this.lblTotalPriceContant.Location = new System.Drawing.Point(213, 419);
            this.lblTotalPriceContant.Name = "lblTotalPriceContant";
            this.lblTotalPriceContant.Size = new System.Drawing.Size(60, 41);
            this.lblTotalPriceContant.TabIndex = 5;
            this.lblTotalPriceContant.Text = "$0";
            // 
            // lblTotalPrice
            // 
            this.lblTotalPrice.AutoSize = true;
            this.lblTotalPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalPrice.Location = new System.Drawing.Point(35, 375);
            this.lblTotalPrice.Name = "lblTotalPrice";
            this.lblTotalPrice.Size = new System.Drawing.Size(99, 20);
            this.lblTotalPrice.TabIndex = 4;
            this.lblTotalPrice.Text = "Total Price:";
            // 
            // lblWhereToEat
            // 
            this.lblWhereToEat.AutoSize = true;
            this.lblWhereToEat.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWhereToEat.Location = new System.Drawing.Point(25, 303);
            this.lblWhereToEat.Name = "lblWhereToEat";
            this.lblWhereToEat.Size = new System.Drawing.Size(124, 20);
            this.lblWhereToEat.TabIndex = 3;
            this.lblWhereToEat.Text = "Where To Eat:";
            // 
            // lblCrustType
            // 
            this.lblCrustType.AutoSize = true;
            this.lblCrustType.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCrustType.Location = new System.Drawing.Point(25, 237);
            this.lblCrustType.Name = "lblCrustType";
            this.lblCrustType.Size = new System.Drawing.Size(100, 20);
            this.lblCrustType.TabIndex = 2;
            this.lblCrustType.Text = "Crust Type:";
            // 
            // lblToppings
            // 
            this.lblToppings.AutoSize = true;
            this.lblToppings.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblToppings.Location = new System.Drawing.Point(25, 131);
            this.lblToppings.Name = "lblToppings";
            this.lblToppings.Size = new System.Drawing.Size(87, 20);
            this.lblToppings.TabIndex = 1;
            this.lblToppings.Text = "Toppings:";
            // 
            // lblSize
            // 
            this.lblSize.AutoSize = true;
            this.lblSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSize.Location = new System.Drawing.Point(25, 67);
            this.lblSize.Name = "lblSize";
            this.lblSize.Size = new System.Drawing.Size(49, 20);
            this.lblSize.TabIndex = 0;
            this.lblSize.Text = "Size:";
            // 
            // grbSizeChoice
            // 
            this.grbSizeChoice.Controls.Add(this.rdbLargChoise);
            this.grbSizeChoice.Controls.Add(this.rdbMeduimChoise);
            this.grbSizeChoice.Controls.Add(this.rdbSmallChoise);
            this.grbSizeChoice.Location = new System.Drawing.Point(17, 131);
            this.grbSizeChoice.Name = "grbSizeChoice";
            this.grbSizeChoice.Size = new System.Drawing.Size(280, 284);
            this.grbSizeChoice.TabIndex = 9;
            this.grbSizeChoice.TabStop = false;
            this.grbSizeChoice.Text = "Size";
            // 
            // rdbLargChoise
            // 
            this.rdbLargChoise.AutoSize = true;
            this.rdbLargChoise.Checked = true;
            this.rdbLargChoise.Location = new System.Drawing.Point(23, 180);
            this.rdbLargChoise.Name = "rdbLargChoise";
            this.rdbLargChoise.Size = new System.Drawing.Size(75, 24);
            this.rdbLargChoise.TabIndex = 2;
            this.rdbLargChoise.TabStop = true;
            this.rdbLargChoise.Tag = "15";
            this.rdbLargChoise.Text = "Large";
            this.rdbLargChoise.UseVisualStyleBackColor = true;
            this.rdbLargChoise.CheckedChanged += new System.EventHandler(this.rdbLargChoise_CheckedChanged);
            // 
            // rdbMeduimChoise
            // 
            this.rdbMeduimChoise.AutoSize = true;
            this.rdbMeduimChoise.Location = new System.Drawing.Point(23, 115);
            this.rdbMeduimChoise.Name = "rdbMeduimChoise";
            this.rdbMeduimChoise.Size = new System.Drawing.Size(90, 24);
            this.rdbMeduimChoise.TabIndex = 1;
            this.rdbMeduimChoise.Tag = "10";
            this.rdbMeduimChoise.Text = "Meduim";
            this.rdbMeduimChoise.UseVisualStyleBackColor = true;
            this.rdbMeduimChoise.CheckedChanged += new System.EventHandler(this.rdbMeduimChoise_CheckedChanged);
            // 
            // rdbSmallChoise
            // 
            this.rdbSmallChoise.AutoSize = true;
            this.rdbSmallChoise.Location = new System.Drawing.Point(23, 50);
            this.rdbSmallChoise.Name = "rdbSmallChoise";
            this.rdbSmallChoise.Size = new System.Drawing.Size(73, 24);
            this.rdbSmallChoise.TabIndex = 0;
            this.rdbSmallChoise.Tag = "5";
            this.rdbSmallChoise.Text = "Small";
            this.rdbSmallChoise.UseVisualStyleBackColor = true;
            this.rdbSmallChoise.CheckedChanged += new System.EventHandler(this.rdbSmallChoise_CheckedChanged);
            // 
            // btnOrderPizza
            // 
            this.btnOrderPizza.Location = new System.Drawing.Point(387, 559);
            this.btnOrderPizza.Name = "btnOrderPizza";
            this.btnOrderPizza.Size = new System.Drawing.Size(109, 44);
            this.btnOrderPizza.TabIndex = 10;
            this.btnOrderPizza.Text = "Order Pizza";
            this.btnOrderPizza.UseVisualStyleBackColor = true;
            this.btnOrderPizza.Click += new System.EventHandler(this.btnOrderPizza_Click);
            // 
            // btnResetForm
            // 
            this.btnResetForm.Location = new System.Drawing.Point(581, 559);
            this.btnResetForm.Name = "btnResetForm";
            this.btnResetForm.Size = new System.Drawing.Size(109, 44);
            this.btnResetForm.TabIndex = 11;
            this.btnResetForm.Text = "Reset Form";
            this.btnResetForm.UseVisualStyleBackColor = true;
            this.btnResetForm.Click += new System.EventHandler(this.button1_Click);
            // 
            // Pizza
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1691, 635);
            this.Controls.Add(this.btnResetForm);
            this.Controls.Add(this.btnOrderPizza);
            this.Controls.Add(this.grbSizeChoice);
            this.Controls.Add(this.grbOrderSummary);
            this.Controls.Add(this.grbToppings);
            this.Controls.Add(this.grbWhereToEat);
            this.Controls.Add(this.grbCrustType);
            this.Controls.Add(this.label1);
            this.Name = "Pizza";
            this.Text = "Pizza Order";
            this.grbCrustType.ResumeLayout(false);
            this.grbCrustType.PerformLayout();
            this.grbWhereToEat.ResumeLayout(false);
            this.grbWhereToEat.PerformLayout();
            this.grbToppings.ResumeLayout(false);
            this.grbToppings.PerformLayout();
            this.grbOrderSummary.ResumeLayout(false);
            this.grbOrderSummary.PerformLayout();
            this.grbSizeChoice.ResumeLayout(false);
            this.grbSizeChoice.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox grbCrustType;
        private System.Windows.Forms.RadioButton rdbThinkCrusts;
        private System.Windows.Forms.RadioButton rdbThinCrust;
        private System.Windows.Forms.GroupBox grbWhereToEat;
        private System.Windows.Forms.RadioButton rdbEatOutChoice;
        private System.Windows.Forms.RadioButton rdbEatInChoice;
        private System.Windows.Forms.GroupBox grbToppings;
        private System.Windows.Forms.CheckBox chkGreenPeppersChoice;
        private System.Windows.Forms.CheckBox chkOlivesChoice;
        private System.Windows.Forms.CheckBox chkOnionChoice;
        private System.Windows.Forms.CheckBox chkTomatoesChoice;
        private System.Windows.Forms.CheckBox chkMushroomsChoice;
        private System.Windows.Forms.CheckBox chkExtraCheesChoice;
        private System.Windows.Forms.GroupBox grbOrderSummary;
        private System.Windows.Forms.Label lblWhereToEat;
        private System.Windows.Forms.Label lblCrustType;
        private System.Windows.Forms.Label lblToppings;
        private System.Windows.Forms.Label lblSize;
        private System.Windows.Forms.Label lblTotalPriceContant;
        private System.Windows.Forms.Label lblTotalPrice;
        private System.Windows.Forms.GroupBox grbSizeChoice;
        private System.Windows.Forms.RadioButton rdbLargChoise;
        private System.Windows.Forms.RadioButton rdbMeduimChoise;
        private System.Windows.Forms.RadioButton rdbSmallChoise;
        private System.Windows.Forms.Label lblToppingsContant;
        private System.Windows.Forms.Label lblCrustContant;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnOrderPizza;
        private System.Windows.Forms.Button btnResetForm;
        private System.Windows.Forms.Label lblSizeContant;
    }
}

