namespace WindowsFormsApp21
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
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rbSmall = new System.Windows.Forms.RadioButton();
            this.rbMeduim = new System.Windows.Forms.RadioButton();
            this.radioButton3 = new System.Windows.Forms.RadioButton();
            this.rbLarg = new System.Windows.Forms.RadioButton();
            this.rbThin = new System.Windows.Forms.RadioButton();
            this.rbThick = new System.Windows.Forms.RadioButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.ChkExtraChees = new System.Windows.Forms.CheckBox();
            this.ChkMushrooms = new System.Windows.Forms.CheckBox();
            this.ChkTomatoes = new System.Windows.Forms.CheckBox();
            this.ChkOnions = new System.Windows.Forms.CheckBox();
            this.ChkOlives = new System.Windows.Forms.CheckBox();
            this.ChkGreenPaper = new System.Windows.Forms.CheckBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.ChkMayo = new System.Windows.Forms.CheckBox();
            this.ChkKetchup = new System.Windows.Forms.CheckBox();
            this.ChkBBQ = new System.Windows.Forms.CheckBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.rbEatIn = new System.Windows.Forms.RadioButton();
            this.rbTakeOut = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lbSize = new System.Windows.Forms.Label();
            this.TxtToppings = new System.Windows.Forms.TextBox();
            this.lbCrust = new System.Windows.Forms.Label();
            this.lbWhereToEat = new System.Windows.Forms.Label();
            this.lbPrice = new System.Windows.Forms.Label();
            this.btnOrder = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.TxtSauces = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Wide Latin", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(110, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(554, 46);
            this.label1.TabIndex = 0;
            this.label1.Text = "Make Your Pizza";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rbLarg);
            this.groupBox1.Controls.Add(this.radioButton3);
            this.groupBox1.Controls.Add(this.rbMeduim);
            this.groupBox1.Controls.Add(this.rbSmall);
            this.groupBox1.Location = new System.Drawing.Point(12, 58);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(200, 118);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Size";
            // 
            // rbSmall
            // 
            this.rbSmall.AutoSize = true;
            this.rbSmall.Location = new System.Drawing.Point(32, 19);
            this.rbSmall.Name = "rbSmall";
            this.rbSmall.Size = new System.Drawing.Size(49, 17);
            this.rbSmall.TabIndex = 0;
            this.rbSmall.TabStop = true;
            this.rbSmall.Tag = "10";
            this.rbSmall.Text = "Small";
            this.rbSmall.UseVisualStyleBackColor = true;
            this.rbSmall.CheckedChanged += new System.EventHandler(this.rbSmall_CheckedChanged);
            // 
            // rbMeduim
            // 
            this.rbMeduim.AutoSize = true;
            this.rbMeduim.Location = new System.Drawing.Point(32, 53);
            this.rbMeduim.Name = "rbMeduim";
            this.rbMeduim.Size = new System.Drawing.Size(61, 17);
            this.rbMeduim.TabIndex = 1;
            this.rbMeduim.TabStop = true;
            this.rbMeduim.Tag = "20";
            this.rbMeduim.Text = "Meduim";
            this.rbMeduim.UseVisualStyleBackColor = true;
            this.rbMeduim.CheckedChanged += new System.EventHandler(this.rbMeduim_CheckedChanged);
            // 
            // radioButton3
            // 
            this.radioButton3.AutoSize = true;
            this.radioButton3.Location = new System.Drawing.Point(206, 53);
            this.radioButton3.Name = "radioButton3";
            this.radioButton3.Size = new System.Drawing.Size(87, 17);
            this.radioButton3.TabIndex = 2;
            this.radioButton3.TabStop = true;
            this.radioButton3.Text = "radioButton3";
            this.radioButton3.UseVisualStyleBackColor = true;
            // 
            // rbLarg
            // 
            this.rbLarg.AutoSize = true;
            this.rbLarg.Location = new System.Drawing.Point(32, 86);
            this.rbLarg.Name = "rbLarg";
            this.rbLarg.Size = new System.Drawing.Size(43, 17);
            this.rbLarg.TabIndex = 3;
            this.rbLarg.TabStop = true;
            this.rbLarg.Tag = "30";
            this.rbLarg.Text = "larg";
            this.rbLarg.UseVisualStyleBackColor = true;
            this.rbLarg.CheckedChanged += new System.EventHandler(this.rbLarg_CheckedChanged);
            // 
            // rbThin
            // 
            this.rbThin.AutoSize = true;
            this.rbThin.Location = new System.Drawing.Point(14, 31);
            this.rbThin.Name = "rbThin";
            this.rbThin.Size = new System.Drawing.Size(74, 17);
            this.rbThin.TabIndex = 3;
            this.rbThin.TabStop = true;
            this.rbThin.Tag = "0";
            this.rbThin.Text = "Thin Crust";
            this.rbThin.UseVisualStyleBackColor = true;
            this.rbThin.CheckedChanged += new System.EventHandler(this.rbThin_CheckedChanged);
            // 
            // rbThick
            // 
            this.rbThick.AutoSize = true;
            this.rbThick.Location = new System.Drawing.Point(14, 67);
            this.rbThick.Name = "rbThick";
            this.rbThick.Size = new System.Drawing.Size(78, 17);
            this.rbThick.TabIndex = 4;
            this.rbThick.TabStop = true;
            this.rbThick.Tag = "10";
            this.rbThick.Text = "Thick Crust";
            this.rbThick.UseVisualStyleBackColor = true;
            this.rbThick.CheckedChanged += new System.EventHandler(this.rbThick_CheckedChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rbThin);
            this.groupBox2.Controls.Add(this.rbThick);
            this.groupBox2.Location = new System.Drawing.Point(12, 216);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(200, 127);
            this.groupBox2.TabIndex = 5;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Crust Type";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.ChkGreenPaper);
            this.groupBox3.Controls.Add(this.ChkOlives);
            this.groupBox3.Controls.Add(this.ChkOnions);
            this.groupBox3.Controls.Add(this.ChkTomatoes);
            this.groupBox3.Controls.Add(this.ChkMushrooms);
            this.groupBox3.Controls.Add(this.ChkExtraChees);
            this.groupBox3.Location = new System.Drawing.Point(269, 61);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(305, 115);
            this.groupBox3.TabIndex = 6;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Toppings";
            // 
            // ChkExtraChees
            // 
            this.ChkExtraChees.AutoSize = true;
            this.ChkExtraChees.Location = new System.Drawing.Point(15, 19);
            this.ChkExtraChees.Name = "ChkExtraChees";
            this.ChkExtraChees.Size = new System.Drawing.Size(85, 17);
            this.ChkExtraChees.TabIndex = 0;
            this.ChkExtraChees.Tag = "5";
            this.ChkExtraChees.Text = "Extra Chees";
            this.ChkExtraChees.UseVisualStyleBackColor = true;
            this.ChkExtraChees.CheckedChanged += new System.EventHandler(this.ChkExtraChees_CheckedChanged);
            // 
            // ChkMushrooms
            // 
            this.ChkMushrooms.AutoSize = true;
            this.ChkMushrooms.Location = new System.Drawing.Point(15, 50);
            this.ChkMushrooms.Name = "ChkMushrooms";
            this.ChkMushrooms.Size = new System.Drawing.Size(80, 17);
            this.ChkMushrooms.TabIndex = 1;
            this.ChkMushrooms.Tag = "5";
            this.ChkMushrooms.Text = "Mushrooms";
            this.ChkMushrooms.UseVisualStyleBackColor = true;
            this.ChkMushrooms.CheckedChanged += new System.EventHandler(this.ChkMushrooms_CheckedChanged);
            // 
            // ChkTomatoes
            // 
            this.ChkTomatoes.AutoSize = true;
            this.ChkTomatoes.Location = new System.Drawing.Point(15, 81);
            this.ChkTomatoes.Name = "ChkTomatoes";
            this.ChkTomatoes.Size = new System.Drawing.Size(73, 17);
            this.ChkTomatoes.TabIndex = 2;
            this.ChkTomatoes.Tag = "5";
            this.ChkTomatoes.Text = "Tomatoes";
            this.ChkTomatoes.UseVisualStyleBackColor = true;
            this.ChkTomatoes.CheckedChanged += new System.EventHandler(this.ChkTomatoes_CheckedChanged);
            // 
            // ChkOnions
            // 
            this.ChkOnions.AutoSize = true;
            this.ChkOnions.Location = new System.Drawing.Point(146, 19);
            this.ChkOnions.Name = "ChkOnions";
            this.ChkOnions.Size = new System.Drawing.Size(59, 17);
            this.ChkOnions.TabIndex = 3;
            this.ChkOnions.Tag = "5";
            this.ChkOnions.Text = "Onions";
            this.ChkOnions.UseVisualStyleBackColor = true;
            this.ChkOnions.CheckedChanged += new System.EventHandler(this.ChkOnions_CheckedChanged);
            // 
            // ChkOlives
            // 
            this.ChkOlives.AutoSize = true;
            this.ChkOlives.Location = new System.Drawing.Point(146, 51);
            this.ChkOlives.Name = "ChkOlives";
            this.ChkOlives.Size = new System.Drawing.Size(55, 17);
            this.ChkOlives.TabIndex = 4;
            this.ChkOlives.Tag = "5";
            this.ChkOlives.Text = "Olives";
            this.ChkOlives.UseVisualStyleBackColor = true;
            this.ChkOlives.CheckedChanged += new System.EventHandler(this.ChkOlives_CheckedChanged);
            // 
            // ChkGreenPaper
            // 
            this.ChkGreenPaper.AutoSize = true;
            this.ChkGreenPaper.Location = new System.Drawing.Point(146, 84);
            this.ChkGreenPaper.Name = "ChkGreenPaper";
            this.ChkGreenPaper.Size = new System.Drawing.Size(86, 17);
            this.ChkGreenPaper.TabIndex = 5;
            this.ChkGreenPaper.Tag = "5";
            this.ChkGreenPaper.Text = "Green Paper";
            this.ChkGreenPaper.UseVisualStyleBackColor = true;
            this.ChkGreenPaper.CheckedChanged += new System.EventHandler(this.ChkGreenPaper_CheckedChanged);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.ChkBBQ);
            this.groupBox4.Controls.Add(this.ChkKetchup);
            this.groupBox4.Controls.Add(this.ChkMayo);
            this.groupBox4.Location = new System.Drawing.Point(269, 216);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(200, 127);
            this.groupBox4.TabIndex = 7;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Sauces";
            // 
            // ChkMayo
            // 
            this.ChkMayo.AutoSize = true;
            this.ChkMayo.Location = new System.Drawing.Point(31, 23);
            this.ChkMayo.Name = "ChkMayo";
            this.ChkMayo.Size = new System.Drawing.Size(83, 17);
            this.ChkMayo.TabIndex = 0;
            this.ChkMayo.Tag = "5";
            this.ChkMayo.Text = "Mayonnaise";
            this.ChkMayo.UseVisualStyleBackColor = true;
            this.ChkMayo.CheckedChanged += new System.EventHandler(this.ChkMayo_CheckedChanged);
            // 
            // ChkKetchup
            // 
            this.ChkKetchup.AutoSize = true;
            this.ChkKetchup.Location = new System.Drawing.Point(31, 58);
            this.ChkKetchup.Name = "ChkKetchup";
            this.ChkKetchup.Size = new System.Drawing.Size(65, 17);
            this.ChkKetchup.TabIndex = 1;
            this.ChkKetchup.Tag = "5";
            this.ChkKetchup.Text = "Ketchup";
            this.ChkKetchup.UseVisualStyleBackColor = true;
            this.ChkKetchup.CheckedChanged += new System.EventHandler(this.ChkKetchup_CheckedChanged);
            // 
            // ChkBBQ
            // 
            this.ChkBBQ.AutoSize = true;
            this.ChkBBQ.Location = new System.Drawing.Point(31, 93);
            this.ChkBBQ.Name = "ChkBBQ";
            this.ChkBBQ.Size = new System.Drawing.Size(78, 17);
            this.ChkBBQ.TabIndex = 2;
            this.ChkBBQ.Tag = "5";
            this.ChkBBQ.Text = "BBQ Sauce";
            this.ChkBBQ.UseVisualStyleBackColor = true;
            this.ChkBBQ.CheckedChanged += new System.EventHandler(this.ChkBBQ_CheckedChanged);
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.rbTakeOut);
            this.groupBox5.Controls.Add(this.rbEatIn);
            this.groupBox5.Location = new System.Drawing.Point(12, 379);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(200, 117);
            this.groupBox5.TabIndex = 3;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Where To Eat";
            // 
            // rbEatIn
            // 
            this.rbEatIn.AutoSize = true;
            this.rbEatIn.Location = new System.Drawing.Point(14, 34);
            this.rbEatIn.Name = "rbEatIn";
            this.rbEatIn.Size = new System.Drawing.Size(54, 17);
            this.rbEatIn.TabIndex = 0;
            this.rbEatIn.TabStop = true;
            this.rbEatIn.Text = "Eat In";
            this.rbEatIn.UseVisualStyleBackColor = true;
            this.rbEatIn.CheckedChanged += new System.EventHandler(this.rbEatIn_CheckedChanged);
            // 
            // rbTakeOut
            // 
            this.rbTakeOut.AutoSize = true;
            this.rbTakeOut.Location = new System.Drawing.Point(14, 75);
            this.rbTakeOut.Name = "rbTakeOut";
            this.rbTakeOut.Size = new System.Drawing.Size(69, 17);
            this.rbTakeOut.TabIndex = 1;
            this.rbTakeOut.TabStop = true;
            this.rbTakeOut.Text = "Take Out";
            this.rbTakeOut.UseVisualStyleBackColor = true;
            this.rbTakeOut.CheckedChanged += new System.EventHandler(this.rbTakeOut_CheckedChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.label2.Location = new System.Drawing.Point(669, 61);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(108, 16);
            this.label2.TabIndex = 8;
            this.label2.Text = "Order Summary";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label3.Location = new System.Drawing.Point(669, 110);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(42, 16);
            this.label3.TabIndex = 9;
            this.label3.Text = "Size :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(669, 160);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(73, 16);
            this.label4.TabIndex = 10;
            this.label4.Text = "Toppings :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(669, 351);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(86, 16);
            this.label5.TabIndex = 11;
            this.label5.Text = "Crust Type :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(669, 388);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(107, 16);
            this.label6.TabIndex = 12;
            this.label6.Text = "Where To Eat : ";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(669, 434);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(88, 16);
            this.label7.TabIndex = 13;
            this.label7.Text = "Total Price : ";
            // 
            // lbSize
            // 
            this.lbSize.AutoSize = true;
            this.lbSize.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSize.Location = new System.Drawing.Point(732, 110);
            this.lbSize.Name = "lbSize";
            this.lbSize.Size = new System.Drawing.Size(52, 16);
            this.lbSize.TabIndex = 14;
            this.lbSize.Text = "Meduim";
            // 
            // TxtToppings
            // 
            this.TxtToppings.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.TxtToppings.Location = new System.Drawing.Point(672, 179);
            this.TxtToppings.Multiline = true;
            this.TxtToppings.Name = "TxtToppings";
            this.TxtToppings.Size = new System.Drawing.Size(193, 56);
            this.TxtToppings.TabIndex = 15;
            this.TxtToppings.Tag = "";
            this.TxtToppings.Text = "No Toppings";
            // 
            // lbCrust
            // 
            this.lbCrust.AutoSize = true;
            this.lbCrust.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCrust.Location = new System.Drawing.Point(774, 351);
            this.lbCrust.Name = "lbCrust";
            this.lbCrust.Size = new System.Drawing.Size(71, 16);
            this.lbCrust.TabIndex = 16;
            this.lbCrust.Text = "Thick Crust";
            // 
            // lbWhereToEat
            // 
            this.lbWhereToEat.AutoSize = true;
            this.lbWhereToEat.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbWhereToEat.Location = new System.Drawing.Point(774, 388);
            this.lbWhereToEat.Name = "lbWhereToEat";
            this.lbWhereToEat.Size = new System.Drawing.Size(40, 16);
            this.lbWhereToEat.TabIndex = 17;
            this.lbWhereToEat.Text = "Eat In";
            // 
            // lbPrice
            // 
            this.lbPrice.AutoSize = true;
            this.lbPrice.Font = new System.Drawing.Font("Tahoma", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lbPrice.Location = new System.Drawing.Point(736, 465);
            this.lbPrice.Name = "lbPrice";
            this.lbPrice.Size = new System.Drawing.Size(68, 45);
            this.lbPrice.TabIndex = 18;
            this.lbPrice.Tag = "0";
            this.lbPrice.Text = "$0";
            // 
            // btnOrder
            // 
            this.btnOrder.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Lime;
            this.btnOrder.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Silver;
            this.btnOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOrder.Location = new System.Drawing.Point(284, 413);
            this.btnOrder.Name = "btnOrder";
            this.btnOrder.Size = new System.Drawing.Size(99, 58);
            this.btnOrder.TabIndex = 19;
            this.btnOrder.Text = "Order Pizza";
            this.btnOrder.UseVisualStyleBackColor = true;
            this.btnOrder.Click += new System.EventHandler(this.btnOrder_Click);
            // 
            // button2
            // 
            this.button2.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.button2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Silver;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Location = new System.Drawing.Point(415, 413);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(99, 58);
            this.button2.TabIndex = 20;
            this.button2.Text = "Reset Form";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(669, 275);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(62, 16);
            this.label9.TabIndex = 21;
            this.label9.Text = "Sauces :";
            // 
            // TxtSauces
            // 
            this.TxtSauces.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.TxtSauces.Location = new System.Drawing.Point(672, 294);
            this.TxtSauces.Multiline = true;
            this.TxtSauces.Name = "TxtSauces";
            this.TxtSauces.Size = new System.Drawing.Size(193, 37);
            this.TxtSauces.TabIndex = 22;
            this.TxtSauces.Text = "No Sauces";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Wheat;
            this.ClientSize = new System.Drawing.Size(877, 533);
            this.Controls.Add(this.TxtSauces);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.btnOrder);
            this.Controls.Add(this.lbPrice);
            this.Controls.Add(this.lbWhereToEat);
            this.Controls.Add(this.lbCrust);
            this.Controls.Add(this.TxtToppings);
            this.Controls.Add(this.lbSize);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rbLarg;
        private System.Windows.Forms.RadioButton radioButton3;
        private System.Windows.Forms.RadioButton rbMeduim;
        private System.Windows.Forms.RadioButton rbSmall;
        private System.Windows.Forms.RadioButton rbThin;
        private System.Windows.Forms.RadioButton rbThick;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.CheckBox ChkGreenPaper;
        private System.Windows.Forms.CheckBox ChkOlives;
        private System.Windows.Forms.CheckBox ChkOnions;
        private System.Windows.Forms.CheckBox ChkTomatoes;
        private System.Windows.Forms.CheckBox ChkMushrooms;
        private System.Windows.Forms.CheckBox ChkExtraChees;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.CheckBox ChkBBQ;
        private System.Windows.Forms.CheckBox ChkKetchup;
        private System.Windows.Forms.CheckBox ChkMayo;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.RadioButton rbTakeOut;
        private System.Windows.Forms.RadioButton rbEatIn;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lbSize;
        private System.Windows.Forms.TextBox TxtToppings;
        private System.Windows.Forms.Label lbCrust;
        private System.Windows.Forms.Label lbWhereToEat;
        private System.Windows.Forms.Label lbPrice;
        private System.Windows.Forms.Button btnOrder;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox TxtSauces;
    }
}

