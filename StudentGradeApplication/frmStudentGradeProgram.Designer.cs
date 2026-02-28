namespace StudentGradeApplication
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
            this.nameLabel = new System.Windows.Forms.Label();
            this.gradesLabel = new System.Windows.Forms.Label();
            this.nameBox = new System.Windows.Forms.TextBox();
            this.eBox = new System.Windows.Forms.TextBox();
            this.hBox = new System.Windows.Forms.TextBox();
            this.fBox = new System.Windows.Forms.TextBox();
            this.sBox = new System.Windows.Forms.TextBox();
            this.mBox = new System.Windows.Forms.TextBox();
            this.eLabel = new System.Windows.Forms.Label();
            this.hLabel = new System.Windows.Forms.Label();
            this.fLabel = new System.Windows.Forms.Label();
            this.sLabel = new System.Windows.Forms.Label();
            this.mLabel = new System.Windows.Forms.Label();
            this.aveButton = new System.Windows.Forms.Button();
            this.resultLabel = new System.Windows.Forms.Label();
            this.totalAveLabel = new System.Windows.Forms.Label();
            this.totalLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // nameLabel
            // 
            this.nameLabel.AutoSize = true;
            this.nameLabel.Font = new System.Drawing.Font("Mongolian Baiti", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nameLabel.ForeColor = System.Drawing.Color.SlateBlue;
            this.nameLabel.Location = new System.Drawing.Point(65, 86);
            this.nameLabel.Name = "nameLabel";
            this.nameLabel.Size = new System.Drawing.Size(64, 21);
            this.nameLabel.TabIndex = 0;
            this.nameLabel.Text = "Name:";
            // 
            // gradesLabel
            // 
            this.gradesLabel.AutoSize = true;
            this.gradesLabel.Font = new System.Drawing.Font("Mongolian Baiti", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gradesLabel.ForeColor = System.Drawing.Color.SlateBlue;
            this.gradesLabel.Location = new System.Drawing.Point(155, 129);
            this.gradesLabel.Name = "gradesLabel";
            this.gradesLabel.Size = new System.Drawing.Size(60, 19);
            this.gradesLabel.TabIndex = 1;
            this.gradesLabel.Text = "Grades";
            // 
            // nameBox
            // 
            this.nameBox.Location = new System.Drawing.Point(144, 80);
            this.nameBox.Name = "nameBox";
            this.nameBox.Size = new System.Drawing.Size(427, 26);
            this.nameBox.TabIndex = 2;
            // 
            // eBox
            // 
            this.eBox.Location = new System.Drawing.Point(144, 161);
            this.eBox.Name = "eBox";
            this.eBox.Size = new System.Drawing.Size(84, 26);
            this.eBox.TabIndex = 3;
            // 
            // hBox
            // 
            this.hBox.Location = new System.Drawing.Point(144, 364);
            this.hBox.Name = "hBox";
            this.hBox.Size = new System.Drawing.Size(84, 26);
            this.hBox.TabIndex = 4;
            // 
            // fBox
            // 
            this.fBox.Location = new System.Drawing.Point(144, 311);
            this.fBox.Name = "fBox";
            this.fBox.Size = new System.Drawing.Size(84, 26);
            this.fBox.TabIndex = 5;
            // 
            // sBox
            // 
            this.sBox.Location = new System.Drawing.Point(144, 260);
            this.sBox.Name = "sBox";
            this.sBox.Size = new System.Drawing.Size(84, 26);
            this.sBox.TabIndex = 6;
            // 
            // mBox
            // 
            this.mBox.Location = new System.Drawing.Point(144, 208);
            this.mBox.Name = "mBox";
            this.mBox.Size = new System.Drawing.Size(84, 26);
            this.mBox.TabIndex = 7;
            // 
            // eLabel
            // 
            this.eLabel.AutoSize = true;
            this.eLabel.Font = new System.Drawing.Font("Mongolian Baiti", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.eLabel.ForeColor = System.Drawing.Color.SlateBlue;
            this.eLabel.Location = new System.Drawing.Point(65, 167);
            this.eLabel.Name = "eLabel";
            this.eLabel.Size = new System.Drawing.Size(64, 19);
            this.eLabel.TabIndex = 8;
            this.eLabel.Text = "English";
            // 
            // hLabel
            // 
            this.hLabel.AutoSize = true;
            this.hLabel.Font = new System.Drawing.Font("Mongolian Baiti", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.hLabel.ForeColor = System.Drawing.Color.SlateBlue;
            this.hLabel.Location = new System.Drawing.Point(65, 370);
            this.hLabel.Name = "hLabel";
            this.hLabel.Size = new System.Drawing.Size(63, 19);
            this.hLabel.TabIndex = 9;
            this.hLabel.Text = "History";
            // 
            // fLabel
            // 
            this.fLabel.AutoSize = true;
            this.fLabel.Font = new System.Drawing.Font("Mongolian Baiti", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fLabel.ForeColor = System.Drawing.Color.SlateBlue;
            this.fLabel.Location = new System.Drawing.Point(65, 317);
            this.fLabel.Name = "fLabel";
            this.fLabel.Size = new System.Drawing.Size(66, 19);
            this.fLabel.TabIndex = 10;
            this.fLabel.Text = "Filipino";
            // 
            // sLabel
            // 
            this.sLabel.AutoSize = true;
            this.sLabel.Font = new System.Drawing.Font("Mongolian Baiti", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sLabel.ForeColor = System.Drawing.Color.SlateBlue;
            this.sLabel.Location = new System.Drawing.Point(65, 266);
            this.sLabel.Name = "sLabel";
            this.sLabel.Size = new System.Drawing.Size(65, 19);
            this.sLabel.TabIndex = 11;
            this.sLabel.Text = "Science";
            // 
            // mLabel
            // 
            this.mLabel.AutoSize = true;
            this.mLabel.Font = new System.Drawing.Font("Mongolian Baiti", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mLabel.ForeColor = System.Drawing.Color.SlateBlue;
            this.mLabel.Location = new System.Drawing.Point(65, 214);
            this.mLabel.Name = "mLabel";
            this.mLabel.Size = new System.Drawing.Size(47, 19);
            this.mLabel.TabIndex = 12;
            this.mLabel.Text = "Math";
            // 
            // aveButton
            // 
            this.aveButton.Font = new System.Drawing.Font("Mongolian Baiti", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.aveButton.ForeColor = System.Drawing.Color.SlateBlue;
            this.aveButton.Location = new System.Drawing.Point(69, 428);
            this.aveButton.Name = "aveButton";
            this.aveButton.Size = new System.Drawing.Size(159, 91);
            this.aveButton.TabIndex = 13;
            this.aveButton.Text = "Generate Average";
            this.aveButton.UseVisualStyleBackColor = true;
            this.aveButton.Click += new System.EventHandler(this.aveButton_Click);
            // 
            // resultLabel
            // 
            this.resultLabel.AutoSize = true;
            this.resultLabel.Font = new System.Drawing.Font("Mongolian Baiti", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.resultLabel.ForeColor = System.Drawing.Color.SlateBlue;
            this.resultLabel.Location = new System.Drawing.Point(337, 214);
            this.resultLabel.Name = "resultLabel";
            this.resultLabel.Size = new System.Drawing.Size(253, 19);
            this.resultLabel.TabIndex = 14;
            this.resultLabel.Text = "RESULT WILL APPEAR HERE";
            // 
            // totalAveLabel
            // 
            this.totalAveLabel.AutoSize = true;
            this.totalAveLabel.Location = new System.Drawing.Point(278, 266);
            this.totalAveLabel.Name = "totalAveLabel";
            this.totalAveLabel.Size = new System.Drawing.Size(0, 20);
            this.totalAveLabel.TabIndex = 15;
            // 
            // totalLabel
            // 
            this.totalLabel.AutoSize = true;
            this.totalLabel.Font = new System.Drawing.Font("Mongolian Baiti", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totalLabel.ForeColor = System.Drawing.Color.SlateBlue;
            this.totalLabel.Location = new System.Drawing.Point(284, 267);
            this.totalLabel.Name = "totalLabel";
            this.totalLabel.Size = new System.Drawing.Size(0, 19);
            this.totalLabel.TabIndex = 16;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(663, 618);
            this.Controls.Add(this.totalLabel);
            this.Controls.Add(this.totalAveLabel);
            this.Controls.Add(this.resultLabel);
            this.Controls.Add(this.aveButton);
            this.Controls.Add(this.mLabel);
            this.Controls.Add(this.sLabel);
            this.Controls.Add(this.fLabel);
            this.Controls.Add(this.hLabel);
            this.Controls.Add(this.eLabel);
            this.Controls.Add(this.mBox);
            this.Controls.Add(this.sBox);
            this.Controls.Add(this.fBox);
            this.Controls.Add(this.hBox);
            this.Controls.Add(this.eBox);
            this.Controls.Add(this.nameBox);
            this.Controls.Add(this.gradesLabel);
            this.Controls.Add(this.nameLabel);
            this.Name = "Form1";
            this.Text = "Student Grade Application";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.Label gradesLabel;
        private System.Windows.Forms.TextBox nameBox;
        private System.Windows.Forms.TextBox eBox;
        private System.Windows.Forms.TextBox hBox;
        private System.Windows.Forms.TextBox fBox;
        private System.Windows.Forms.TextBox sBox;
        private System.Windows.Forms.Label eLabel;
        private System.Windows.Forms.Label hLabel;
        private System.Windows.Forms.Label fLabel;
        private System.Windows.Forms.Label sLabel;
        private System.Windows.Forms.Label mLabel;
        private System.Windows.Forms.Button aveButton;
        private System.Windows.Forms.TextBox mBox;
        private System.Windows.Forms.Label resultLabel;
        private System.Windows.Forms.Label totalAveLabel;
        private System.Windows.Forms.Label totalLabel;
    }
}

