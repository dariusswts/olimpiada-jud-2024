namespace COSMOS
{
    partial class AlegeOptiunea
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AlegeOptiunea));
            this.picSistemSolar = new System.Windows.Forms.PictureBox();
            this.picSpaceWar = new System.Windows.Forms.PictureBox();
            this.rbMiscare = new System.Windows.Forms.RadioButton();
            this.rbSpaceWar = new System.Windows.Forms.RadioButton();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnIesire = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picSistemSolar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSpaceWar)).BeginInit();
            this.SuspendLayout();
            // 
            // picSistemSolar
            // 
            this.picSistemSolar.Image = ((System.Drawing.Image)(resources.GetObject("picSistemSolar.Image")));
            this.picSistemSolar.Location = new System.Drawing.Point(26, 27);
            this.picSistemSolar.Name = "picSistemSolar";
            this.picSistemSolar.Size = new System.Drawing.Size(450, 300);
            this.picSistemSolar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picSistemSolar.TabIndex = 0;
            this.picSistemSolar.TabStop = false;
            // 
            // picSpaceWar
            // 
            this.picSpaceWar.Image = ((System.Drawing.Image)(resources.GetObject("picSpaceWar.Image")));
            this.picSpaceWar.Location = new System.Drawing.Point(492, 27);
            this.picSpaceWar.Name = "picSpaceWar";
            this.picSpaceWar.Size = new System.Drawing.Size(450, 300);
            this.picSpaceWar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picSpaceWar.TabIndex = 1;
            this.picSpaceWar.TabStop = false;
            // 
            // rbMiscare
            // 
            this.rbMiscare.AutoSize = true;
            this.rbMiscare.Location = new System.Drawing.Point(131, 372);
            this.rbMiscare.Name = "rbMiscare";
            this.rbMiscare.Size = new System.Drawing.Size(190, 17);
            this.rbMiscare.TabIndex = 2;
            this.rbMiscare.TabStop = true;
            this.rbMiscare.Text = "Mișcarea de revoluție a Pământului";
            this.rbMiscare.UseVisualStyleBackColor = true;
            // 
            // rbSpaceWar
            // 
            this.rbSpaceWar.AutoSize = true;
            this.rbSpaceWar.Location = new System.Drawing.Point(682, 372);
            this.rbSpaceWar.Name = "rbSpaceWar";
            this.rbSpaceWar.Size = new System.Drawing.Size(105, 17);
            this.rbSpaceWar.TabIndex = 3;
            this.rbSpaceWar.TabStop = true;
            this.rbSpaceWar.Text = "\tJoc - Space War";
            this.rbSpaceWar.UseVisualStyleBackColor = true;
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(59, 452);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(75, 23);
            this.btnStart.TabIndex = 4;
            this.btnStart.Text = "START";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnIesire
            // 
            this.btnIesire.Location = new System.Drawing.Point(867, 452);
            this.btnIesire.Name = "btnIesire";
            this.btnIesire.Size = new System.Drawing.Size(75, 23);
            this.btnIesire.TabIndex = 5;
            this.btnIesire.Text = "IESIRE";
            this.btnIesire.UseVisualStyleBackColor = true;
            this.btnIesire.Click += new System.EventHandler(this.btnIesire_Click);
            // 
            // AlegeOptiunea
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 511);
            this.Controls.Add(this.btnIesire);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.rbSpaceWar);
            this.Controls.Add(this.rbMiscare);
            this.Controls.Add(this.picSpaceWar);
            this.Controls.Add(this.picSistemSolar);
            this.Name = "AlegeOptiunea";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Alege Optiunea";
            ((System.ComponentModel.ISupportInitialize)(this.picSistemSolar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSpaceWar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picSistemSolar;
        private System.Windows.Forms.PictureBox picSpaceWar;
        private System.Windows.Forms.RadioButton rbMiscare;
        private System.Windows.Forms.RadioButton rbSpaceWar;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnIesire;
    }
}