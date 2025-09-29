namespace TPThreadPriority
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
            this.UpdateStatusLabel = new System.Windows.Forms.Label();
            this.RunThread = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // UpdateStatusLabel
            // 
            this.UpdateStatusLabel.AutoSize = true;
            this.UpdateStatusLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UpdateStatusLabel.Location = new System.Drawing.Point(173, 134);
            this.UpdateStatusLabel.Name = "UpdateStatusLabel";
            this.UpdateStatusLabel.Size = new System.Drawing.Size(247, 39);
            this.UpdateStatusLabel.TabIndex = 0;
            this.UpdateStatusLabel.Text = "-Thread Start-";
            // 
            // RunThread
            // 
            this.RunThread.ForeColor = System.Drawing.Color.Black;
            this.RunThread.Location = new System.Drawing.Point(225, 229);
            this.RunThread.Name = "RunThread";
            this.RunThread.Size = new System.Drawing.Size(140, 44);
            this.RunThread.TabIndex = 1;
            this.RunThread.Text = "Run";
            this.RunThread.UseVisualStyleBackColor = true;
            this.RunThread.Click += new System.EventHandler(this.RunThread_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkRed;
            this.ClientSize = new System.Drawing.Size(616, 450);
            this.Controls.Add(this.RunThread);
            this.Controls.Add(this.UpdateStatusLabel);
            this.Name = "Form1";
            this.Text = "FrmTrackthread";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label UpdateStatusLabel;
        private System.Windows.Forms.Button RunThread;
    }
}

