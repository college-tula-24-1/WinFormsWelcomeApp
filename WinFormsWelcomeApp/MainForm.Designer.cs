namespace WinFormsWelcomeApp
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            buttonGoToSecond = new Button();
            SuspendLayout();
            // 
            // buttonGoToSecond
            // 
            buttonGoToSecond.BackColor = SystemColors.ControlLight;
            buttonGoToSecond.Font = new Font("Segoe UI", 14F);
            buttonGoToSecond.Location = new Point(213, 241);
            buttonGoToSecond.Name = "buttonGoToSecond";
            buttonGoToSecond.Size = new Size(174, 79);
            buttonGoToSecond.TabIndex = 0;
            buttonGoToSecond.Text = "Go To Second";
            buttonGoToSecond.UseVisualStyleBackColor = false;
            buttonGoToSecond.Click += buttonGoToSecond_Click;
            buttonGoToSecond.MouseEnter += buttonGoToSecond_MouseEnter;
            buttonGoToSecond.MouseLeave += buttonGoToSecond_MouseLeave;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(602, 389);
            Controls.Add(buttonGoToSecond);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "MainForm";
            Text = "Main Form Application";
            Load += MainForm_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button buttonGoToSecond;
    }
}
