namespace WinFormsWelcomeApp
{
    partial class SecondForm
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
            buttonRedColor = new Button();
            buttonBlueColor = new Button();
            SuspendLayout();
            // 
            // buttonRedColor
            // 
            buttonRedColor.Font = new Font("Segoe UI", 14F);
            buttonRedColor.Location = new Point(175, 92);
            buttonRedColor.Name = "buttonRedColor";
            buttonRedColor.Size = new Size(151, 70);
            buttonRedColor.TabIndex = 0;
            buttonRedColor.Text = "Red Color";
            buttonRedColor.UseVisualStyleBackColor = true;
            buttonRedColor.Click += buttonRedColor_Click;
            // 
            // buttonBlueColor
            // 
            buttonBlueColor.Font = new Font("Segoe UI", 14F);
            buttonBlueColor.Location = new Point(175, 192);
            buttonBlueColor.Name = "buttonBlueColor";
            buttonBlueColor.Size = new Size(151, 70);
            buttonBlueColor.TabIndex = 0;
            buttonBlueColor.Text = "Blue Color";
            buttonBlueColor.UseVisualStyleBackColor = true;
            buttonBlueColor.Click += buttonBlueColor_Click;
            // 
            // SecondForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(500, 316);
            Controls.Add(buttonBlueColor);
            Controls.Add(buttonRedColor);
            Name = "SecondForm";
            Text = "SecondForm";
            ResumeLayout(false);
        }

        #endregion

        private Button buttonRedColor;
        private Button buttonBlueColor;
    }
}