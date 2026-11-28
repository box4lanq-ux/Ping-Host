namespace PingHost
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.HostsList = new System.Windows.Forms.CheckedListBox();
            this.buttonClose = new System.Windows.Forms.Button();
            this.buttonStartPause = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.labelStatus = new System.Windows.Forms.Label();
            this.numericUpDownInterval = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.labelLast = new System.Windows.Forms.Label();
            this.labelNext = new System.Windows.Forms.Label();
            this.buttonForce = new System.Windows.Forms.Button();
            this.checkBoxHide = new System.Windows.Forms.CheckBox();
            this.notifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
            this.ShowMessWhenMinCheckBox = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownInterval)).BeginInit();
            this.SuspendLayout();
            // 
            // HostsList
            // 
            this.HostsList.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.HostsList.FormattingEnabled = true;
            this.HostsList.Location = new System.Drawing.Point(2, 31);
            this.HostsList.Name = "HostsList";
            this.HostsList.Size = new System.Drawing.Size(289, 124);
            this.HostsList.TabIndex = 0;
            // 
            // buttonClose
            // 
            this.buttonClose.Location = new System.Drawing.Point(209, 291);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(75, 23);
            this.buttonClose.TabIndex = 1;
            this.buttonClose.Text = "Close";
            this.buttonClose.UseVisualStyleBackColor = true;
            // 
            // buttonStartPause
            // 
            this.buttonStartPause.Location = new System.Drawing.Point(128, 291);
            this.buttonStartPause.Name = "buttonStartPause";
            this.buttonStartPause.Size = new System.Drawing.Size(75, 23);
            this.buttonStartPause.TabIndex = 2;
            this.buttonStartPause.Text = "Start";
            this.buttonStartPause.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 271);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(72, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Timer Status: ";
            // 
            // labelStatus
            // 
            this.labelStatus.AutoSize = true;
            this.labelStatus.Location = new System.Drawing.Point(84, 271);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(57, 13);
            this.labelStatus.TabIndex = 4;
            this.labelStatus.Text = "not started";
            // 
            // numericUpDownInterval
            // 
            this.numericUpDownInterval.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.numericUpDownInterval.Location = new System.Drawing.Point(9, 161);
            this.numericUpDownInterval.Name = "numericUpDownInterval";
            this.numericUpDownInterval.Size = new System.Drawing.Size(50, 20);
            this.numericUpDownInterval.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(65, 163);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "Interval, min";
            // 
            // labelLast
            // 
            this.labelLast.AutoSize = true;
            this.labelLast.Location = new System.Drawing.Point(6, 229);
            this.labelLast.Name = "labelLast";
            this.labelLast.Size = new System.Drawing.Size(53, 13);
            this.labelLast.TabIndex = 7;
            this.labelLast.Text = "Last ping:";
            // 
            // labelNext
            // 
            this.labelNext.AutoSize = true;
            this.labelNext.Location = new System.Drawing.Point(6, 250);
            this.labelNext.Name = "labelNext";
            this.labelNext.Size = new System.Drawing.Size(55, 13);
            this.labelNext.TabIndex = 8;
            this.labelNext.Text = "Next ping:";
            // 
            // buttonForce
            // 
            this.buttonForce.Location = new System.Drawing.Point(47, 291);
            this.buttonForce.Name = "buttonForce";
            this.buttonForce.Size = new System.Drawing.Size(75, 23);
            this.buttonForce.TabIndex = 9;
            this.buttonForce.Text = "Force ping";
            this.buttonForce.UseVisualStyleBackColor = true;
            // 
            // checkBoxHide
            // 
            this.checkBoxHide.AutoSize = true;
            this.checkBoxHide.Location = new System.Drawing.Point(2, 12);
            this.checkBoxHide.Name = "checkBoxHide";
            this.checkBoxHide.Size = new System.Drawing.Size(104, 17);
            this.checkBoxHide.TabIndex = 10;
            this.checkBoxHide.Text = "Hide if minimized";
            this.checkBoxHide.UseVisualStyleBackColor = true;
            // 
            // notifyIcon1
            // 
            this.notifyIcon1.Text = "notifyIcon1";
            this.notifyIcon1.Visible = true;
            // 
            // ShowMessWhenMinCheckBox
            // 
            this.ShowMessWhenMinCheckBox.AutoSize = true;
            this.ShowMessWhenMinCheckBox.Location = new System.Drawing.Point(9, 198);
            this.ShowMessWhenMinCheckBox.Name = "ShowMessWhenMinCheckBox";
            this.ShowMessWhenMinCheckBox.Size = new System.Drawing.Size(180, 17);
            this.ShowMessWhenMinCheckBox.TabIndex = 11;
            this.ShowMessWhenMinCheckBox.Text = "Show Message When Minimized";
            this.ShowMessWhenMinCheckBox.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(292, 326);
            this.Controls.Add(this.ShowMessWhenMinCheckBox);
            this.Controls.Add(this.checkBoxHide);
            this.Controls.Add(this.buttonForce);
            this.Controls.Add(this.labelNext);
            this.Controls.Add(this.labelLast);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.numericUpDownInterval);
            this.Controls.Add(this.labelStatus);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonStartPause);
            this.Controls.Add(this.buttonClose);
            this.Controls.Add(this.HostsList);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownInterval)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckedListBox HostsList;
        private System.Windows.Forms.Button buttonClose;
        private System.Windows.Forms.Button buttonStartPause;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelStatus;
        private System.Windows.Forms.NumericUpDown numericUpDownInterval;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label labelLast;
        private System.Windows.Forms.Label labelNext;
        private System.Windows.Forms.Button buttonForce;
        private System.Windows.Forms.CheckBox checkBoxHide;
        private System.Windows.Forms.NotifyIcon notifyIcon1;
        private System.Windows.Forms.CheckBox ShowMessWhenMinCheckBox;
    }
}

