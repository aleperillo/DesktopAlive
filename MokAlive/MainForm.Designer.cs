namespace MokAlive
{
    partial class MainForm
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
        //private void InitializeComponent()
        //{
        //    this.btnToggle = new System.Windows.Forms.Button();
        //    this.SuspendLayout();
        //    // 
        //    // btnToggle
        //    // 
        //    this.btnToggle.Location = new System.Drawing.Point(97, 23);
        //    this.btnToggle.Name = "btnToggle";
        //    this.btnToggle.Size = new System.Drawing.Size(119, 58);
        //    this.btnToggle.TabIndex = 0;
        //    this.btnToggle.Text = "Start";
        //    this.btnToggle.UseVisualStyleBackColor = true;
        //    this.btnToggle.Click += new System.EventHandler(this.button1_Click);
        //    // 
        //    // MainForm
        //    // 
        //    this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
        //    this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        //    this.ClientSize = new System.Drawing.Size(309, 109);
        //    this.Controls.Add(this.btnToggle);
        //    this.Name = "MainForm";
        //    this.Text = "MainForm";
        //    this.Load += new System.EventHandler(this.MainForm_Load);
        //    this.ResumeLayout(false);

        //}

        #endregion

        private System.Windows.Forms.Button btnToggle;
        private System.Windows.Forms.Button StartStopButton;
        private System.Windows.Forms.NumericUpDown intervalUpDown;
    }
}