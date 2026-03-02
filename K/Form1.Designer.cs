namespace K
{
    partial class Form1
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

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.raket = new System.Windows.Forms.PictureBox();
            this.top = new System.Windows.Forms.PictureBox();
            this.gameTimer = new System.Windows.Forms.Timer(this.components);
            this.lblSkor = new System.Windows.Forms.Label();
            this.lblMesaj = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.raket)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.top)).BeginInit();
            this.SuspendLayout();
            // 
            // raket
            // 
            this.raket.BackColor = System.Drawing.Color.LightGray;
            this.raket.Location = new System.Drawing.Point(330, 400);
            this.raket.Name = "raket";
            this.raket.Size = new System.Drawing.Size(120, 15);
            this.raket.TabIndex = 0;
            this.raket.TabStop = false;
            // 
            // top
            // 
            this.top.BackColor = System.Drawing.Color.WhiteSmoke;
            this.top.Location = new System.Drawing.Point(380, 370);
            this.top.Name = "top";
            this.top.Size = new System.Drawing.Size(16, 16);
            this.top.TabIndex = 1;
            this.top.TabStop = false;
            // 
            // gameTimer
            // 
            this.gameTimer.Interval = 16;
            this.gameTimer.Tick += new System.EventHandler(this.OyunDongusu);
            // 
            // lblSkor
            // 
            this.lblSkor.AutoSize = true;
            this.lblSkor.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold);
            this.lblSkor.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblSkor.Location = new System.Drawing.Point(12, 9);
            this.lblSkor.Name = "lblSkor";
            this.lblSkor.Size = new System.Drawing.Size(86, 30);
            this.lblSkor.TabIndex = 2;
            this.lblSkor.Text = "Skor: 0";
            // 
            // lblMesaj
            // 
            this.lblMesaj.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblMesaj.ForeColor = System.Drawing.Color.White;
            this.lblMesaj.Location = new System.Drawing.Point(12, 180);
            this.lblMesaj.Name = "lblMesaj";
            this.lblMesaj.Size = new System.Drawing.Size(760, 120);
            this.lblMesaj.TabIndex = 3;
            this.lblMesaj.Text = "BAŞLAMAK İÇİN \'BOŞLUK\' TUŞUNA BASIN";
            this.lblMesaj.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(30)))), ((int)(((byte)(34)))));
            this.ClientSize = new System.Drawing.Size(784, 461);
            this.Controls.Add(this.lblMesaj);
            this.Controls.Add(this.lblSkor);
            this.Controls.Add(this.top);
            this.Controls.Add(this.raket);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tuğla Kırma - İleri Seviye";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyUp);
            ((System.ComponentModel.ISupportInitialize)(this.raket)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.top)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.PictureBox raket;
        private System.Windows.Forms.PictureBox top;
        private System.Windows.Forms.Timer gameTimer;
        private System.Windows.Forms.Label lblSkor;
        private System.Windows.Forms.Label lblMesaj;
    }
}