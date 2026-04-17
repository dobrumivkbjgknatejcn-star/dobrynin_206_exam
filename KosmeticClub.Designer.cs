namespace dobrynin_206_exam
{
    partial class KosmeticClub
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
            this.наименованиеуслугиDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.стоимостьврубляхDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.времяпроведенияDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.idDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.косметическиеуслугиBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dobrynin_examDataSet2 = new dobrynin_206_exam.Dobrynin_examDataSet2();
            this.косметические_услугиTableAdapter = new dobrynin_206_exam.Dobrynin_examDataSet2TableAdapters.Косметические_услугиTableAdapter();
            this.label2 = new System.Windows.Forms.Label();
            this.BtnExit = new System.Windows.Forms.Button();
            this.BtnRed = new System.Windows.Forms.Button();
            this.BtnRefresh = new System.Windows.Forms.Button();
            this.BtnSave = new System.Windows.Forms.Button();
            this.BtnDel = new System.Windows.Forms.Button();
            this.BtnAdd = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.косметическиеуслугиBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dobrynin_examDataSet2)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.наименованиеуслугиDataGridViewTextBoxColumn,
            this.стоимостьврубляхDataGridViewTextBoxColumn,
            this.времяпроведенияDataGridViewTextBoxColumn,
            this.idDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.косметическиеуслугиBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(223, 140);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(347, 150);
            this.dataGridView1.TabIndex = 0;
            // 
            // наименованиеуслугиDataGridViewTextBoxColumn
            // 
            this.наименованиеуслугиDataGridViewTextBoxColumn.DataPropertyName = "Наименование_услуги";
            this.наименованиеуслугиDataGridViewTextBoxColumn.HeaderText = "Наименование_услуги";
            this.наименованиеуслугиDataGridViewTextBoxColumn.Name = "наименованиеуслугиDataGridViewTextBoxColumn";
            // 
            // стоимостьврубляхDataGridViewTextBoxColumn
            // 
            this.стоимостьврубляхDataGridViewTextBoxColumn.DataPropertyName = "Стоимость_в_рублях";
            this.стоимостьврубляхDataGridViewTextBoxColumn.HeaderText = "Стоимость_в_рублях";
            this.стоимостьврубляхDataGridViewTextBoxColumn.Name = "стоимостьврубляхDataGridViewTextBoxColumn";
            // 
            // времяпроведенияDataGridViewTextBoxColumn
            // 
            this.времяпроведенияDataGridViewTextBoxColumn.DataPropertyName = "Время_проведения";
            this.времяпроведенияDataGridViewTextBoxColumn.HeaderText = "Время_проведения";
            this.времяпроведенияDataGridViewTextBoxColumn.Name = "времяпроведенияDataGridViewTextBoxColumn";
            // 
            // idDataGridViewTextBoxColumn
            // 
            this.idDataGridViewTextBoxColumn.DataPropertyName = "Id";
            this.idDataGridViewTextBoxColumn.HeaderText = "Id";
            this.idDataGridViewTextBoxColumn.Name = "idDataGridViewTextBoxColumn";
            this.idDataGridViewTextBoxColumn.ReadOnly = true;
            this.idDataGridViewTextBoxColumn.Visible = false;
            // 
            // косметическиеуслугиBindingSource
            // 
            this.косметическиеуслугиBindingSource.DataMember = "Косметические_услуги";
            this.косметическиеуслугиBindingSource.DataSource = this.dobrynin_examDataSet2;
            // 
            // dobrynin_examDataSet2
            // 
            this.dobrynin_examDataSet2.DataSetName = "Dobrynin_examDataSet2";
            this.dobrynin_examDataSet2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // косметические_услугиTableAdapter
            // 
            this.косметические_услугиTableAdapter.ClearBeforeFill = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(54, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(707, 73);
            this.label2.TabIndex = 12;
            this.label2.Text = "Косметические услуги";
            // 
            // BtnExit
            // 
            this.BtnExit.Location = new System.Drawing.Point(681, 382);
            this.BtnExit.Name = "BtnExit";
            this.BtnExit.Size = new System.Drawing.Size(75, 23);
            this.BtnExit.TabIndex = 18;
            this.BtnExit.Text = "Назад";
            this.BtnExit.UseVisualStyleBackColor = true;
            // 
            // BtnRed
            // 
            this.BtnRed.Location = new System.Drawing.Point(576, 339);
            this.BtnRed.Name = "BtnRed";
            this.BtnRed.Size = new System.Drawing.Size(75, 23);
            this.BtnRed.TabIndex = 17;
            this.BtnRed.Text = "Редактировать";
            this.BtnRed.UseVisualStyleBackColor = true;
            this.BtnRed.Click += new System.EventHandler(this.BtnRed_Click);
            // 
            // BtnRefresh
            // 
            this.BtnRefresh.Location = new System.Drawing.Point(458, 339);
            this.BtnRefresh.Name = "BtnRefresh";
            this.BtnRefresh.Size = new System.Drawing.Size(75, 23);
            this.BtnRefresh.TabIndex = 16;
            this.BtnRefresh.Text = "Обновить";
            this.BtnRefresh.UseVisualStyleBackColor = true;
            this.BtnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);
            // 
            // BtnSave
            // 
            this.BtnSave.Location = new System.Drawing.Point(345, 339);
            this.BtnSave.Name = "BtnSave";
            this.BtnSave.Size = new System.Drawing.Size(75, 23);
            this.BtnSave.TabIndex = 15;
            this.BtnSave.Text = "Сохранить";
            this.BtnSave.UseVisualStyleBackColor = true;
            this.BtnSave.Click += new System.EventHandler(this.BtnSave_Click);
            // 
            // BtnDel
            // 
            this.BtnDel.Location = new System.Drawing.Point(234, 339);
            this.BtnDel.Name = "BtnDel";
            this.BtnDel.Size = new System.Drawing.Size(75, 23);
            this.BtnDel.TabIndex = 14;
            this.BtnDel.Text = "Удалить";
            this.BtnDel.UseVisualStyleBackColor = true;
            this.BtnDel.Click += new System.EventHandler(this.BtnDel_Click);
            // 
            // BtnAdd
            // 
            this.BtnAdd.Location = new System.Drawing.Point(125, 339);
            this.BtnAdd.Name = "BtnAdd";
            this.BtnAdd.Size = new System.Drawing.Size(75, 23);
            this.BtnAdd.TabIndex = 13;
            this.BtnAdd.Text = "Добавить";
            this.BtnAdd.UseVisualStyleBackColor = true;
            this.BtnAdd.Click += new System.EventHandler(this.BtnAdd_Click);
            // 
            // KosmeticClub
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.BtnExit);
            this.Controls.Add(this.BtnRed);
            this.Controls.Add(this.BtnRefresh);
            this.Controls.Add(this.BtnSave);
            this.Controls.Add(this.BtnDel);
            this.Controls.Add(this.BtnAdd);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dataGridView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "KosmeticClub";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Косметические услуги";
            this.Load += new System.EventHandler(this.KosmeticClub_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.косметическиеуслугиBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dobrynin_examDataSet2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private Dobrynin_examDataSet2 dobrynin_examDataSet2;
        private System.Windows.Forms.BindingSource косметическиеуслугиBindingSource;
        private Dobrynin_examDataSet2TableAdapters.Косметические_услугиTableAdapter косметические_услугиTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn наименованиеуслугиDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn стоимостьврубляхDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn времяпроведенияDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button BtnExit;
        private System.Windows.Forms.Button BtnRed;
        private System.Windows.Forms.Button BtnRefresh;
        private System.Windows.Forms.Button BtnSave;
        private System.Windows.Forms.Button BtnDel;
        private System.Windows.Forms.Button BtnAdd;
    }
}