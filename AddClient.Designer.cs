namespace dobrynin_206_exam
{
    partial class AddClient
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.фИОКлиентаDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.стоимостьврубляхDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.idуслугиDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.idПользователяDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.наличиеклубнойкартыDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.наличиеабонементаDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.услугидляклиентовBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dobrynin_examDataSet1 = new dobrynin_206_exam.Dobrynin_examDataSet1();
            this.услуги_для_клиентовTableAdapter = new dobrynin_206_exam.Dobrynin_examDataSet1TableAdapters.Услуги_для_клиентовTableAdapter();
            this.BtnRed = new System.Windows.Forms.Button();
            this.BtnRefresh = new System.Windows.Forms.Button();
            this.BtnSave = new System.Windows.Forms.Button();
            this.BtnDel = new System.Windows.Forms.Button();
            this.BtnAdd = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.BtnExit = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.услугидляклиентовBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dobrynin_examDataSet1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.фИОКлиентаDataGridViewTextBoxColumn,
            this.стоимостьврубляхDataGridViewTextBoxColumn,
            this.idуслугиDataGridViewTextBoxColumn,
            this.idПользователяDataGridViewTextBoxColumn,
            this.наличиеклубнойкартыDataGridViewTextBoxColumn,
            this.наличиеабонементаDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.услугидляклиентовBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(89, 151);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(662, 150);
            this.dataGridView1.TabIndex = 0;
            // 
            // фИОКлиентаDataGridViewTextBoxColumn
            // 
            this.фИОКлиентаDataGridViewTextBoxColumn.DataPropertyName = "ФИО_Клиента";
            this.фИОКлиентаDataGridViewTextBoxColumn.HeaderText = "ФИО_Клиента";
            this.фИОКлиентаDataGridViewTextBoxColumn.Name = "фИОКлиентаDataGridViewTextBoxColumn";
            // 
            // стоимостьврубляхDataGridViewTextBoxColumn
            // 
            this.стоимостьврубляхDataGridViewTextBoxColumn.DataPropertyName = "Стоимость_в_рублях";
            this.стоимостьврубляхDataGridViewTextBoxColumn.HeaderText = "Стоимость_в_рублях";
            this.стоимостьврубляхDataGridViewTextBoxColumn.Name = "стоимостьврубляхDataGridViewTextBoxColumn";
            // 
            // idуслугиDataGridViewTextBoxColumn
            // 
            this.idуслугиDataGridViewTextBoxColumn.DataPropertyName = "id_услуги";
            this.idуслугиDataGridViewTextBoxColumn.HeaderText = "id_услуги";
            this.idуслугиDataGridViewTextBoxColumn.Name = "idуслугиDataGridViewTextBoxColumn";
            // 
            // idПользователяDataGridViewTextBoxColumn
            // 
            this.idПользователяDataGridViewTextBoxColumn.DataPropertyName = "id_Пользователя";
            this.idПользователяDataGridViewTextBoxColumn.HeaderText = "id_Пользователя";
            this.idПользователяDataGridViewTextBoxColumn.Name = "idПользователяDataGridViewTextBoxColumn";
            // 
            // наличиеклубнойкартыDataGridViewTextBoxColumn
            // 
            this.наличиеклубнойкартыDataGridViewTextBoxColumn.DataPropertyName = "Наличие_клубной_карты";
            this.наличиеклубнойкартыDataGridViewTextBoxColumn.HeaderText = "Наличие_клубной_карты";
            this.наличиеклубнойкартыDataGridViewTextBoxColumn.Name = "наличиеклубнойкартыDataGridViewTextBoxColumn";
            // 
            // наличиеабонементаDataGridViewTextBoxColumn
            // 
            this.наличиеабонементаDataGridViewTextBoxColumn.DataPropertyName = "Наличие_абонемента";
            this.наличиеабонементаDataGridViewTextBoxColumn.HeaderText = "Наличие_абонемента";
            this.наличиеабонементаDataGridViewTextBoxColumn.Name = "наличиеабонементаDataGridViewTextBoxColumn";
            // 
            // услугидляклиентовBindingSource
            // 
            this.услугидляклиентовBindingSource.DataMember = "Услуги_для_клиентов";
            this.услугидляклиентовBindingSource.DataSource = this.dobrynin_examDataSet1;
            // 
            // dobrynin_examDataSet1
            // 
            this.dobrynin_examDataSet1.DataSetName = "Dobrynin_examDataSet1";
            this.dobrynin_examDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // услуги_для_клиентовTableAdapter
            // 
            this.услуги_для_клиентовTableAdapter.ClearBeforeFill = true;
            // 
            // BtnRed
            // 
            this.BtnRed.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnRed.Location = new System.Drawing.Point(571, 359);
            this.BtnRed.Name = "BtnRed";
            this.BtnRed.Size = new System.Drawing.Size(75, 23);
            this.BtnRed.TabIndex = 10;
            this.BtnRed.Text = "Редактировать";
            this.BtnRed.UseVisualStyleBackColor = true;
            this.BtnRed.Click += new System.EventHandler(this.BtnRed_Click);
            // 
            // BtnRefresh
            // 
            this.BtnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnRefresh.Location = new System.Drawing.Point(453, 359);
            this.BtnRefresh.Name = "BtnRefresh";
            this.BtnRefresh.Size = new System.Drawing.Size(75, 23);
            this.BtnRefresh.TabIndex = 9;
            this.BtnRefresh.Text = "Обновить";
            this.BtnRefresh.UseVisualStyleBackColor = true;
            this.BtnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);
            // 
            // BtnSave
            // 
            this.BtnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnSave.Location = new System.Drawing.Point(340, 359);
            this.BtnSave.Name = "BtnSave";
            this.BtnSave.Size = new System.Drawing.Size(75, 23);
            this.BtnSave.TabIndex = 8;
            this.BtnSave.Text = "Сохранить";
            this.BtnSave.UseVisualStyleBackColor = true;
            this.BtnSave.Click += new System.EventHandler(this.BtnSave_Click);
            // 
            // BtnDel
            // 
            this.BtnDel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnDel.Location = new System.Drawing.Point(229, 359);
            this.BtnDel.Name = "BtnDel";
            this.BtnDel.Size = new System.Drawing.Size(75, 23);
            this.BtnDel.TabIndex = 7;
            this.BtnDel.Text = "Удалить";
            this.BtnDel.UseVisualStyleBackColor = true;
            this.BtnDel.Click += new System.EventHandler(this.BtnDel_Click);
            // 
            // BtnAdd
            // 
            this.BtnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnAdd.Location = new System.Drawing.Point(120, 359);
            this.BtnAdd.Name = "BtnAdd";
            this.BtnAdd.Size = new System.Drawing.Size(75, 23);
            this.BtnAdd.TabIndex = 6;
            this.BtnAdd.Text = "Добавить";
            this.BtnAdd.UseVisualStyleBackColor = true;
            this.BtnAdd.Click += new System.EventHandler(this.BtnAdd_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(255, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(295, 73);
            this.label2.TabIndex = 11;
            this.label2.Text = "Клиенты";
            // 
            // BtnExit
            // 
            this.BtnExit.Location = new System.Drawing.Point(676, 402);
            this.BtnExit.Name = "BtnExit";
            this.BtnExit.Size = new System.Drawing.Size(75, 23);
            this.BtnExit.TabIndex = 12;
            this.BtnExit.Text = "Назад";
            this.BtnExit.UseVisualStyleBackColor = true;
            this.BtnExit.Click += new System.EventHandler(this.BtnExit_Click);
            // 
            // AddClient
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.BtnExit);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.BtnRed);
            this.Controls.Add(this.BtnRefresh);
            this.Controls.Add(this.BtnSave);
            this.Controls.Add(this.BtnDel);
            this.Controls.Add(this.BtnAdd);
            this.Controls.Add(this.dataGridView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AddClient";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Клиенты";
            this.Load += new System.EventHandler(this.AddClient_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.услугидляклиентовBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dobrynin_examDataSet1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private Dobrynin_examDataSet1 dobrynin_examDataSet1;
        private System.Windows.Forms.BindingSource услугидляклиентовBindingSource;
        private Dobrynin_examDataSet1TableAdapters.Услуги_для_клиентовTableAdapter услуги_для_клиентовTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn фИОКлиентаDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn стоимостьврубляхDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn idуслугиDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn idПользователяDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn наличиеклубнойкартыDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn наличиеабонементаDataGridViewTextBoxColumn;
        private System.Windows.Forms.Button BtnRed;
        private System.Windows.Forms.Button BtnRefresh;
        private System.Windows.Forms.Button BtnSave;
        private System.Windows.Forms.Button BtnDel;
        private System.Windows.Forms.Button BtnAdd;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button BtnExit;
    }
}