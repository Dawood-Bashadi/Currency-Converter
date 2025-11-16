namespace CurrencyConverter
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.AmountBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.FromBox = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.ToBox = new System.Windows.Forms.ComboBox();
            this.Convertbtn = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.ResultVal = new System.Windows.Forms.Label();
            this.Massage = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.FromFlag = new System.Windows.Forms.PictureBox();
            this.ToFlag = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.FromFlag)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ToFlag)).BeginInit();
            this.SuspendLayout();
            // 
            // AmountBox
            // 
            this.AmountBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.AmountBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.AmountBox.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AmountBox.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.AmountBox.Location = new System.Drawing.Point(162, 238);
            this.AmountBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.AmountBox.Name = "AmountBox";
            this.AmountBox.Size = new System.Drawing.Size(149, 26);
            this.AmountBox.TabIndex = 0;
            this.AmountBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.AmountBox_KeyDown);
            this.AmountBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.AmountBox_KeyPress);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Bahnschrift SemiCondensed", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Teal;
            this.label1.Location = new System.Drawing.Point(44, 235);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(91, 29);
            this.label1.TabIndex = 1;
            this.label1.Text = "Amount:";
            // 
            // FromBox
            // 
            this.FromBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.FromBox.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FromBox.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.FromBox.FormattingEnabled = true;
            this.FromBox.Items.AddRange(new object[] {
            "SAR",
            "USD",
            "EUR"});
            this.FromBox.Location = new System.Drawing.Point(162, 135);
            this.FromBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.FromBox.Name = "FromBox";
            this.FromBox.Size = new System.Drawing.Size(148, 27);
            this.FromBox.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Bahnschrift SemiCondensed", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Teal;
            this.label2.Location = new System.Drawing.Point(45, 138);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 29);
            this.label2.TabIndex = 3;
            this.label2.Text = "From:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Bahnschrift SemiCondensed", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Teal;
            this.label3.Location = new System.Drawing.Point(45, 197);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(38, 29);
            this.label3.TabIndex = 5;
            this.label3.Text = "To:";
            // 
            // ToBox
            // 
            this.ToBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ToBox.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ToBox.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.ToBox.FormattingEnabled = true;
            this.ToBox.Items.AddRange(new object[] {
            "SAR",
            "USD",
            "EUR"});
            this.ToBox.Location = new System.Drawing.Point(162, 194);
            this.ToBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ToBox.Name = "ToBox";
            this.ToBox.Size = new System.Drawing.Size(148, 27);
            this.ToBox.TabIndex = 4;
            // 
            // Convertbtn
            // 
            this.Convertbtn.BackColor = System.Drawing.Color.Teal;
            this.Convertbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Convertbtn.Font = new System.Drawing.Font("Bahnschrift SemiCondensed", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Convertbtn.ForeColor = System.Drawing.Color.White;
            this.Convertbtn.Location = new System.Drawing.Point(94, 331);
            this.Convertbtn.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Convertbtn.Name = "Convertbtn";
            this.Convertbtn.Size = new System.Drawing.Size(218, 51);
            this.Convertbtn.TabIndex = 6;
            this.Convertbtn.Text = "Convert";
            this.Convertbtn.UseVisualStyleBackColor = false;
            this.Convertbtn.Click += new System.EventHandler(this.Convertbtn_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Bahnschrift SemiCondensed", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Teal;
            this.label4.Location = new System.Drawing.Point(50, 412);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(78, 29);
            this.label4.TabIndex = 7;
            this.label4.Text = "Result:";
            // 
            // ResultVal
            // 
            this.ResultVal.AutoSize = true;
            this.ResultVal.Font = new System.Drawing.Font("Bahnschrift SemiCondensed", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ResultVal.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.ResultVal.Location = new System.Drawing.Point(138, 412);
            this.ResultVal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.ResultVal.Name = "ResultVal";
            this.ResultVal.Size = new System.Drawing.Size(0, 29);
            this.ResultVal.TabIndex = 8;
            // 
            // Massage
            // 
            this.Massage.AutoSize = true;
            this.Massage.Font = new System.Drawing.Font("Bahnschrift Light", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Massage.ForeColor = System.Drawing.Color.Red;
            this.Massage.Location = new System.Drawing.Point(93, 294);
            this.Massage.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Massage.Name = "Massage";
            this.Massage.Size = new System.Drawing.Size(0, 24);
            this.Massage.TabIndex = 9;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Bahnschrift Light", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.DarkCyan;
            this.label5.Location = new System.Drawing.Point(4, 494);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(128, 42);
            this.label5.TabIndex = 10;
            this.label5.Text = "Developed by \r\nDawood Ahmed";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = global::CurrencyConverter.Properties.Resources.Icon;
            this.pictureBox1.Location = new System.Drawing.Point(135, 12);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(150, 108);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 11;
            this.pictureBox1.TabStop = false;
            // 
            // FromFlag
            // 
            this.FromFlag.Location = new System.Drawing.Point(211, 138);
            this.FromFlag.Name = "FromFlag";
            this.FromFlag.Size = new System.Drawing.Size(34, 26);
            this.FromFlag.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.FromFlag.TabIndex = 12;
            this.FromFlag.TabStop = false;
            // 
            // ToFlag
            // 
            this.ToFlag.Location = new System.Drawing.Point(211, 195);
            this.ToFlag.Name = "ToFlag";
            this.ToFlag.Size = new System.Drawing.Size(34, 26);
            this.ToFlag.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.ToFlag.TabIndex = 13;
            this.ToFlag.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImage = global::CurrencyConverter.Properties.Resources.Background;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(426, 548);
            this.Controls.Add(this.ToFlag);
            this.Controls.Add(this.FromFlag);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.Massage);
            this.Controls.Add(this.ResultVal);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.Convertbtn);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.ToBox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.FromBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.AmountBox);
            this.ForeColor = System.Drawing.Color.Teal;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.FromFlag)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ToFlag)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox AmountBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox FromBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox ToBox;
        private System.Windows.Forms.Button Convertbtn;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label ResultVal;
        private System.Windows.Forms.Label Massage;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox FromFlag;
        private System.Windows.Forms.PictureBox ToFlag;
    }
}

