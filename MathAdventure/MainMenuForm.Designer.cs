namespace MatematikMacerasi
{
    partial class MainMenuForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainMenuForm));
            this.btnDevamEt = new System.Windows.Forms.Button();
            this.btnYeniOyun = new System.Windows.Forms.Button();
            this.btnAyarlar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnDevamEt
            // 
            this.btnDevamEt.BackColor = System.Drawing.Color.Transparent;
            this.btnDevamEt.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnDevamEt.BackgroundImage")));
            this.btnDevamEt.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDevamEt.FlatAppearance.BorderSize = 0;
            this.btnDevamEt.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnDevamEt.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnDevamEt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDevamEt.Location = new System.Drawing.Point(188, 293);
            this.btnDevamEt.Name = "btnDevamEt";
            this.btnDevamEt.Size = new System.Drawing.Size(170, 54);
            this.btnDevamEt.TabIndex = 0;
            this.btnDevamEt.UseVisualStyleBackColor = false;
            this.btnDevamEt.Click += new System.EventHandler(this.btnDevamEt_Click);
            // 
            // btnYeniOyun
            // 
            this.btnYeniOyun.BackColor = System.Drawing.Color.Transparent;
            this.btnYeniOyun.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnYeniOyun.BackgroundImage")));
            this.btnYeniOyun.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnYeniOyun.FlatAppearance.BorderSize = 0;
            this.btnYeniOyun.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnYeniOyun.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnYeniOyun.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYeniOyun.Location = new System.Drawing.Point(189, 366);
            this.btnYeniOyun.Name = "btnYeniOyun";
            this.btnYeniOyun.Size = new System.Drawing.Size(184, 42);
            this.btnYeniOyun.TabIndex = 1;
            this.btnYeniOyun.UseVisualStyleBackColor = false;
            this.btnYeniOyun.Click += new System.EventHandler(this.btnYeniOyun_Click);
            // 
            // btnAyarlar
            // 
            this.btnAyarlar.BackColor = System.Drawing.Color.Transparent;
            this.btnAyarlar.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnAyarlar.BackgroundImage")));
            this.btnAyarlar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAyarlar.FlatAppearance.BorderSize = 0;
            this.btnAyarlar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnAyarlar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnAyarlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAyarlar.Location = new System.Drawing.Point(211, 441);
            this.btnAyarlar.Name = "btnAyarlar";
            this.btnAyarlar.Size = new System.Drawing.Size(149, 33);
            this.btnAyarlar.TabIndex = 2;
            this.btnAyarlar.UseVisualStyleBackColor = false;
            this.btnAyarlar.Click += new System.EventHandler(this.btnAyarlar_Click);
            // 
            // MainMenuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1270, 673);
            this.Controls.Add(this.btnAyarlar);
            this.Controls.Add(this.btnYeniOyun);
            this.Controls.Add(this.btnDevamEt);
            this.DoubleBuffered = true;
            this.Name = "MainMenuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Matematik Macerası";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnDevamEt;
        private System.Windows.Forms.Button btnYeniOyun;
        private System.Windows.Forms.Button btnAyarlar;
    }
}