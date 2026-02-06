
namespace pract11_2_v2_Savitsin
{
    partial class Form1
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
            this.txtName = new System.Windows.Forms.TextBox();
            this.numTrain = new System.Windows.Forms.NumericUpDown();
            this.timeTrain = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.btnSortNum = new System.Windows.Forms.Button();
            this.btnSortName = new System.Windows.Forms.Button();
            this.listTrains = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.numTrain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.listTrains)).BeginInit();
            this.SuspendLayout();
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(85, 59);
            this.txtName.Name = "txtName";
            this.txtName.PlaceholderText = "Введите название пункта назначения";
            this.txtName.Size = new System.Drawing.Size(225, 23);
            this.txtName.TabIndex = 0;
            // 
            // numTrain
            // 
            this.numTrain.Location = new System.Drawing.Point(85, 130);
            this.numTrain.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numTrain.Name = "numTrain";
            this.numTrain.Size = new System.Drawing.Size(120, 23);
            this.numTrain.TabIndex = 1;
            this.numTrain.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // timeTrain
            // 
            this.timeTrain.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.timeTrain.Location = new System.Drawing.Point(85, 195);
            this.timeTrain.Name = "timeTrain";
            this.timeTrain.Size = new System.Drawing.Size(200, 23);
            this.timeTrain.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(85, 112);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(129, 15);
            this.label1.TabIndex = 3;
            this.label1.Text = "Введите номер поезда";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(85, 177);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(161, 15);
            this.label2.TabIndex = 4;
            this.label2.Text = "Введите время отправления";
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(85, 256);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(75, 23);
            this.btnAdd.TabIndex = 5;
            this.btnAdd.Text = "Добавить";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(478, 59);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Поиск по номеру";
            this.txtSearch.Size = new System.Drawing.Size(122, 23);
            this.txtSearch.TabIndex = 6;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(478, 104);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(108, 23);
            this.btnSearch.TabIndex = 7;
            this.btnSearch.Text = "Найти поезд";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtResult
            // 
            this.txtResult.Location = new System.Drawing.Point(478, 151);
            this.txtResult.Multiline = true;
            this.txtResult.Name = "txtResult";
            this.txtResult.PlaceholderText = "Результат поиска";
            this.txtResult.Size = new System.Drawing.Size(221, 23);
            this.txtResult.TabIndex = 8;
            // 
            // btnSortNum
            // 
            this.btnSortNum.Location = new System.Drawing.Point(322, 434);
            this.btnSortNum.Name = "btnSortNum";
            this.btnSortNum.Size = new System.Drawing.Size(168, 23);
            this.btnSortNum.TabIndex = 10;
            this.btnSortNum.Text = "Сортировать по номеру";
            this.btnSortNum.UseVisualStyleBackColor = true;
            this.btnSortNum.Click += new System.EventHandler(this.btnSortNum_Click);
            // 
            // btnSortName
            // 
            this.btnSortName.Location = new System.Drawing.Point(312, 478);
            this.btnSortName.Name = "btnSortName";
            this.btnSortName.Size = new System.Drawing.Size(194, 23);
            this.btnSortName.TabIndex = 11;
            this.btnSortName.Text = "Сортировать по названию";
            this.btnSortName.UseVisualStyleBackColor = true;
            this.btnSortName.Click += new System.EventHandler(this.btnSortName_Click);
            // 
            // listTrains
            // 
            this.listTrains.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.listTrains.Location = new System.Drawing.Point(245, 267);
            this.listTrains.Name = "listTrains";
            this.listTrains.RowTemplate.Height = 25;
            this.listTrains.Size = new System.Drawing.Size(365, 150);
            this.listTrains.TabIndex = 12;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(990, 624);
            this.Controls.Add(this.listTrains);
            this.Controls.Add(this.btnSortName);
            this.Controls.Add(this.btnSortNum);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.timeTrain);
            this.Controls.Add(this.numTrain);
            this.Controls.Add(this.txtName);
            this.Name = "Form1";
            this.Text = "Train";
            ((System.ComponentModel.ISupportInitialize)(this.numTrain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.listTrains)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.NumericUpDown numTrain;
        private System.Windows.Forms.DateTimePicker timeTrain;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.Button btnSortNum;
        private System.Windows.Forms.Button btnSortName;
        private System.Windows.Forms.DataGridView listTrains;
    }
}

