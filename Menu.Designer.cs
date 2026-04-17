namespace dobrynin_206_exam
{
    partial class Menu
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.BtnFitnes = new System.Windows.Forms.Button();
            this.BtnKosmetic = new System.Windows.Forms.Button();
            this.BtnExit = new System.Windows.Forms.Button();
            this.BtnAddclient = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(19, 104);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "label1";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(9, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(547, 73);
            this.label2.TabIndex = 1;
            this.label2.Text = "Меню с услугами";
            // 
            // BtnFitnes
            // 
            this.BtnFitnes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnFitnes.Location = new System.Drawing.Point(111, 164);
            this.BtnFitnes.Name = "BtnFitnes";
            this.BtnFitnes.Size = new System.Drawing.Size(178, 58);
            this.BtnFitnes.TabIndex = 2;
            this.BtnFitnes.Text = "Фитнес";
            this.BtnFitnes.UseVisualStyleBackColor = true;
            this.BtnFitnes.Click += new System.EventHandler(this.BtnFitnes_Click);
            // 
            // BtnKosmetic
            // 
            this.BtnKosmetic.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnKosmetic.Location = new System.Drawing.Point(319, 164);
            this.BtnKosmetic.Name = "BtnKosmetic";
            this.BtnKosmetic.Size = new System.Drawing.Size(178, 58);
            this.BtnKosmetic.TabIndex = 3;
            this.BtnKosmetic.Text = "Косметические";
            this.BtnKosmetic.UseVisualStyleBackColor = true;
            this.BtnKosmetic.Click += new System.EventHandler(this.BtnKosmetic_Click);
            // 
            // BtnExit
            // 
            this.BtnExit.Location = new System.Drawing.Point(495, 243);
            this.BtnExit.Name = "BtnExit";
            this.BtnExit.Size = new System.Drawing.Size(75, 23);
            this.BtnExit.TabIndex = 5;
            this.BtnExit.Text = "Назад";
            this.BtnExit.UseVisualStyleBackColor = true;
            this.BtnExit.Click += new System.EventHandler(this.BtnExit_Click);
            // 
            // BtnAddclient
            // 
            this.BtnAddclient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnAddclient.Location = new System.Drawing.Point(201, 241);
            this.BtnAddclient.Name = "BtnAddclient";
            this.BtnAddclient.Size = new System.Drawing.Size(178, 25);
            this.BtnAddclient.TabIndex = 6;
            this.BtnAddclient.Text = "Добавить клиента";
            this.BtnAddclient.UseVisualStyleBackColor = true;
            this.BtnAddclient.Click += new System.EventHandler(this.BtnAddclient_Click);
            // 
            // Menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(582, 278);
            this.Controls.Add(this.BtnAddclient);
            this.Controls.Add(this.BtnExit);
            this.Controls.Add(this.BtnKosmetic);
            this.Controls.Add(this.BtnFitnes);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Menu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Меню";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button BtnFitnes;
        private System.Windows.Forms.Button BtnKosmetic;
        private System.Windows.Forms.Button BtnExit;
        private System.Windows.Forms.Button BtnAddclient;
    }
}