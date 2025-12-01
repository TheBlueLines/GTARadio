
namespace GTARadio
{
    partial class Main
    {
        private System.ComponentModel.IContainer components = null;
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            this.TitleBar = new System.Windows.Forms.Panel();
            this.Minimize = new System.Windows.Forms.Panel();
            this.Exit = new System.Windows.Forms.Panel();
            this.radio1 = new System.Windows.Forms.Label();
            this.radio2 = new System.Windows.Forms.Label();
            this.radio3 = new System.Windows.Forms.Label();
            this.stop = new System.Windows.Forms.Label();
            this.play = new System.Windows.Forms.Label();
            this.radio4 = new System.Windows.Forms.Label();
            this.TitleBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // TitleBar
            // 
            this.TitleBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.TitleBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.TitleBar.Controls.Add(this.Minimize);
            this.TitleBar.Controls.Add(this.Exit);
            this.TitleBar.Location = new System.Drawing.Point(0, 0);
            this.TitleBar.Name = "TitleBar";
            this.TitleBar.Size = new System.Drawing.Size(420, 30);
            this.TitleBar.TabIndex = 2;
            this.TitleBar.MouseDown += new System.Windows.Forms.MouseEventHandler(this.TitleBar_MouseDown);
            this.TitleBar.MouseMove += new System.Windows.Forms.MouseEventHandler(this.TitleBar_MouseMove);
            this.TitleBar.MouseUp += new System.Windows.Forms.MouseEventHandler(this.TitleBar_MouseUp);
            // 
            // Minimize
            // 
            this.Minimize.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Minimize.BackColor = System.Drawing.Color.DimGray;
            this.Minimize.Location = new System.Drawing.Point(370, 5);
            this.Minimize.Name = "Minimize";
            this.Minimize.Size = new System.Drawing.Size(20, 20);
            this.Minimize.TabIndex = 6;
            this.Minimize.Click += new System.EventHandler(this.Minimize_Click);
            this.Minimize.MouseEnter += new System.EventHandler(this.Minimize_MouseEnter);
            this.Minimize.MouseLeave += new System.EventHandler(this.Minimize_MouseLeave);
            // 
            // Exit
            // 
            this.Exit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Exit.BackColor = System.Drawing.Color.DimGray;
            this.Exit.Location = new System.Drawing.Point(395, 5);
            this.Exit.Name = "Exit";
            this.Exit.Size = new System.Drawing.Size(20, 20);
            this.Exit.TabIndex = 3;
            this.Exit.Click += new System.EventHandler(this.Exit_Click);
            this.Exit.MouseEnter += new System.EventHandler(this.Exit_MouseEnter);
            this.Exit.MouseLeave += new System.EventHandler(this.Exit_MouseLeave);
            // 
            // radio1
            // 
            this.radio1.BackColor = System.Drawing.Color.DarkGray;
            this.radio1.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.radio1.ForeColor = System.Drawing.Color.DimGray;
            this.radio1.Location = new System.Drawing.Point(10, 40);
            this.radio1.Name = "radio1";
            this.radio1.Size = new System.Drawing.Size(400, 50);
            this.radio1.TabIndex = 3;
            this.radio1.Text = "Non Stop Pop FM";
            this.radio1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.radio1.Click += new System.EventHandler(this.radio1_Click);
            this.radio1.MouseEnter += new System.EventHandler(this.radio1_MouseEnter);
            this.radio1.MouseLeave += new System.EventHandler(this.radio1_MouseLeave);
            // 
            // radio2
            // 
            this.radio2.BackColor = System.Drawing.Color.DarkGray;
            this.radio2.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.radio2.ForeColor = System.Drawing.Color.DimGray;
            this.radio2.Location = new System.Drawing.Point(10, 100);
            this.radio2.Name = "radio2";
            this.radio2.Size = new System.Drawing.Size(400, 50);
            this.radio2.TabIndex = 4;
            this.radio2.Text = "iFruit Radio";
            this.radio2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.radio2.Click += new System.EventHandler(this.radio2_Click);
            this.radio2.MouseEnter += new System.EventHandler(this.radio2_MouseEnter);
            this.radio2.MouseLeave += new System.EventHandler(this.radio2_MouseLeave);
            // 
            // radio3
            // 
            this.radio3.BackColor = System.Drawing.Color.DarkGray;
            this.radio3.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.radio3.ForeColor = System.Drawing.Color.DimGray;
            this.radio3.Location = new System.Drawing.Point(10, 160);
            this.radio3.Name = "radio3";
            this.radio3.Size = new System.Drawing.Size(400, 50);
            this.radio3.TabIndex = 5;
            this.radio3.Text = "Radio Los Santos";
            this.radio3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.radio3.Click += new System.EventHandler(this.radio3_Click);
            this.radio3.MouseEnter += new System.EventHandler(this.radio3_MouseEnter);
            this.radio3.MouseLeave += new System.EventHandler(this.radio3_MouseLeave);
            // 
            // stop
            // 
            this.stop.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.stop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.stop.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.stop.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.stop.Location = new System.Drawing.Point(10, 280);
            this.stop.Name = "stop";
            this.stop.Size = new System.Drawing.Size(195, 50);
            this.stop.TabIndex = 6;
            this.stop.Text = "STOP";
            this.stop.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.stop.Click += new System.EventHandler(this.stop_Click);
            this.stop.MouseEnter += new System.EventHandler(this.stop_MouseEnter);
            this.stop.MouseLeave += new System.EventHandler(this.stop_MouseLeave);
            // 
            // play
            // 
            this.play.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.play.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.play.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.play.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.play.Location = new System.Drawing.Point(215, 280);
            this.play.Name = "play";
            this.play.Size = new System.Drawing.Size(195, 50);
            this.play.TabIndex = 7;
            this.play.Text = "PLAY";
            this.play.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.play.Click += new System.EventHandler(this.play_Click);
            this.play.MouseEnter += new System.EventHandler(this.play_MouseEnter);
            this.play.MouseLeave += new System.EventHandler(this.play_MouseLeave);
            // 
            // radio4
            // 
            this.radio4.BackColor = System.Drawing.Color.DarkGray;
            this.radio4.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.radio4.ForeColor = System.Drawing.Color.DimGray;
            this.radio4.Location = new System.Drawing.Point(10, 220);
            this.radio4.Name = "radio4";
            this.radio4.Size = new System.Drawing.Size(400, 50);
            this.radio4.TabIndex = 8;
            this.radio4.Text = "Soulwax FM";
            this.radio4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.radio4.Click += new System.EventHandler(this.radio4_Click);
            this.radio4.MouseEnter += new System.EventHandler(this.radio4_MouseEnter);
            this.radio4.MouseLeave += new System.EventHandler(this.radio4_MouseLeave);
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DimGray;
            this.ClientSize = new System.Drawing.Size(420, 340);
            this.Controls.Add(this.radio4);
            this.Controls.Add(this.play);
            this.Controls.Add(this.stop);
            this.Controls.Add(this.radio3);
            this.Controls.Add(this.radio2);
            this.Controls.Add(this.radio1);
            this.Controls.Add(this.TitleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Main";
            this.Text = "Main";
            this.TitleBar.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel TitleBar;
        private System.Windows.Forms.Panel Exit;
        private System.Windows.Forms.Label radio1;
        private System.Windows.Forms.Label radio2;
        private System.Windows.Forms.Label radio3;
        private System.Windows.Forms.Panel Minimize;
        private System.Windows.Forms.Label stop;
        private System.Windows.Forms.Label play;
        private System.Windows.Forms.Label radio4;
    }
}

