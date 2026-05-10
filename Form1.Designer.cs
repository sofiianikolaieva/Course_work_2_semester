
namespace SortFile_1
{
    partial class Form1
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
            this.buttonOpenInputFile = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.inputFileName = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.radioSortTpFlash = new System.Windows.Forms.RadioButton();
            this.radioSortTpRadix = new System.Windows.Forms.RadioButton();
            this.radioSortTpCounting = new System.Windows.Forms.RadioButton();
            this.radioSortTpBlock = new System.Windows.Forms.RadioButton();
            this.buttonSortProcess = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.radioSortTpDesc = new System.Windows.Forms.RadioButton();
            this.radioSortTpAsc = new System.Windows.Forms.RadioButton();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.buttonGenFile = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.radioGenTpRand = new System.Windows.Forms.RadioButton();
            this.radioGenTpDesc = new System.Windows.Forms.RadioButton();
            this.radioGenTpAsc = new System.Windows.Forms.RadioButton();
            this.genFileElemLen = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.genFileElemCount = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lableMessageBottom = new System.Windows.Forms.Label();
            this.buttonStopProcess = new System.Windows.Forms.Button();
            this.buttonReopenInputFile = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // buttonOpenInputFile
            // 
            this.buttonOpenInputFile.AutoSize = true;
            this.buttonOpenInputFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonOpenInputFile.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.buttonOpenInputFile.Location = new System.Drawing.Point(766, 81);
            this.buttonOpenInputFile.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.buttonOpenInputFile.Name = "buttonOpenInputFile";
            this.buttonOpenInputFile.Size = new System.Drawing.Size(248, 44);
            this.buttonOpenInputFile.TabIndex = 0;
            this.buttonOpenInputFile.Text = "Обрати файл";
            this.buttonOpenInputFile.UseVisualStyleBackColor = true;
            this.buttonOpenInputFile.Click += new System.EventHandler(this.buttonOpenInputFile_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(451, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(603, 38);
            this.label1.TabIndex = 3;
            this.label1.Text = "Програма для упорядкування масивів";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(50, 88);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(344, 29);
            this.label2.TabIndex = 4;
            this.label2.Text = "Файл з первинним масивом";
            // 
            // inputFileName
            // 
            this.inputFileName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.inputFileName.Location = new System.Drawing.Point(412, 84);
            this.inputFileName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.inputFileName.Name = "inputFileName";
            this.inputFileName.ReadOnly = true;
            this.inputFileName.Size = new System.Drawing.Size(335, 35);
            this.inputFileName.TabIndex = 5;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radioSortTpFlash);
            this.groupBox1.Controls.Add(this.radioSortTpRadix);
            this.groupBox1.Controls.Add(this.radioSortTpCounting);
            this.groupBox1.Controls.Add(this.radioSortTpBlock);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox1.Location = new System.Drawing.Point(55, 148);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox1.Size = new System.Drawing.Size(363, 281);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Метод сортування";
            // 
            // radioSortTpFlash
            // 
            this.radioSortTpFlash.AutoSize = true;
            this.radioSortTpFlash.Location = new System.Drawing.Point(21, 168);
            this.radioSortTpFlash.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.radioSortTpFlash.Name = "radioSortTpFlash";
            this.radioSortTpFlash.Size = new System.Drawing.Size(246, 33);
            this.radioSortTpFlash.TabIndex = 3;
            this.radioSortTpFlash.Text = "Флеш-сортування";
            this.radioSortTpFlash.UseVisualStyleBackColor = true;
            // 
            // radioSortTpRadix
            // 
            this.radioSortTpRadix.AutoSize = true;
            this.radioSortTpRadix.Location = new System.Drawing.Point(21, 124);
            this.radioSortTpRadix.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.radioSortTpRadix.Name = "radioSortTpRadix";
            this.radioSortTpRadix.Size = new System.Drawing.Size(320, 33);
            this.radioSortTpRadix.TabIndex = 2;
            this.radioSortTpRadix.Text = "Порозрядне сортування";
            this.radioSortTpRadix.UseVisualStyleBackColor = true;
            // 
            // radioSortTpCounting
            // 
            this.radioSortTpCounting.AutoSize = true;
            this.radioSortTpCounting.Location = new System.Drawing.Point(21, 80);
            this.radioSortTpCounting.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.radioSortTpCounting.Name = "radioSortTpCounting";
            this.radioSortTpCounting.Size = new System.Drawing.Size(325, 33);
            this.radioSortTpCounting.TabIndex = 1;
            this.radioSortTpCounting.Text = "Сортування підрахунком";
            this.radioSortTpCounting.UseVisualStyleBackColor = true;
            // 
            // radioSortTpBlock
            // 
            this.radioSortTpBlock.AutoSize = true;
            this.radioSortTpBlock.Checked = true;
            this.radioSortTpBlock.Location = new System.Drawing.Point(21, 36);
            this.radioSortTpBlock.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.radioSortTpBlock.Name = "radioSortTpBlock";
            this.radioSortTpBlock.Size = new System.Drawing.Size(264, 33);
            this.radioSortTpBlock.TabIndex = 0;
            this.radioSortTpBlock.TabStop = true;
            this.radioSortTpBlock.Text = "Блочне сортування";
            this.radioSortTpBlock.UseVisualStyleBackColor = true;
            // 
            // buttonSortProcess
            // 
            this.buttonSortProcess.Enabled = false;
            this.buttonSortProcess.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonSortProcess.Location = new System.Drawing.Point(55, 441);
            this.buttonSortProcess.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.buttonSortProcess.Name = "buttonSortProcess";
            this.buttonSortProcess.Size = new System.Drawing.Size(692, 79);
            this.buttonSortProcess.TabIndex = 7;
            this.buttonSortProcess.Text = "Провести упорядкування масиву";
            this.buttonSortProcess.UseVisualStyleBackColor = true;
            this.buttonSortProcess.Click += new System.EventHandler(this.buttonSortProcess_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.radioSortTpDesc);
            this.groupBox2.Controls.Add(this.radioSortTpAsc);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox2.Location = new System.Drawing.Point(458, 148);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox2.Size = new System.Drawing.Size(289, 281);
            this.groupBox2.TabIndex = 8;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Порядок сортування";
            // 
            // radioSortTpDesc
            // 
            this.radioSortTpDesc.AutoSize = true;
            this.radioSortTpDesc.Location = new System.Drawing.Point(25, 80);
            this.radioSortTpDesc.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.radioSortTpDesc.Name = "radioSortTpDesc";
            this.radioSortTpDesc.Size = new System.Drawing.Size(154, 33);
            this.radioSortTpDesc.TabIndex = 2;
            this.radioSortTpDesc.Text = "Спадання";
            this.radioSortTpDesc.UseVisualStyleBackColor = true;
            // 
            // radioSortTpAsc
            // 
            this.radioSortTpAsc.AutoSize = true;
            this.radioSortTpAsc.Checked = true;
            this.radioSortTpAsc.Location = new System.Drawing.Point(25, 36);
            this.radioSortTpAsc.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.radioSortTpAsc.Name = "radioSortTpAsc";
            this.radioSortTpAsc.Size = new System.Drawing.Size(162, 33);
            this.radioSortTpAsc.TabIndex = 1;
            this.radioSortTpAsc.TabStop = true;
            this.radioSortTpAsc.Text = "Зростання";
            this.radioSortTpAsc.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.buttonGenFile);
            this.groupBox3.Controls.Add(this.groupBox4);
            this.groupBox3.Controls.Add(this.genFileElemLen);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Controls.Add(this.genFileElemCount);
            this.groupBox3.Controls.Add(this.label3);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox3.Location = new System.Drawing.Point(1035, 72);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox3.Size = new System.Drawing.Size(433, 471);
            this.groupBox3.TabIndex = 9;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Генерація файлу з масивом";
            // 
            // buttonGenFile
            // 
            this.buttonGenFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonGenFile.Location = new System.Drawing.Point(17, 369);
            this.buttonGenFile.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.buttonGenFile.Name = "buttonGenFile";
            this.buttonGenFile.Size = new System.Drawing.Size(410, 79);
            this.buttonGenFile.TabIndex = 10;
            this.buttonGenFile.Text = "Генерувати файл з масивом";
            this.buttonGenFile.UseVisualStyleBackColor = true;
            this.buttonGenFile.Click += new System.EventHandler(this.buttonGenFile_Click);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.radioGenTpRand);
            this.groupBox4.Controls.Add(this.radioGenTpDesc);
            this.groupBox4.Controls.Add(this.radioGenTpAsc);
            this.groupBox4.Location = new System.Drawing.Point(17, 155);
            this.groupBox4.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox4.Size = new System.Drawing.Size(362, 201);
            this.groupBox4.TabIndex = 6;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Спосіб генерації";
            // 
            // radioGenTpRand
            // 
            this.radioGenTpRand.AutoSize = true;
            this.radioGenTpRand.Checked = true;
            this.radioGenTpRand.Location = new System.Drawing.Point(11, 126);
            this.radioGenTpRand.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.radioGenTpRand.Name = "radioGenTpRand";
            this.radioGenTpRand.Size = new System.Drawing.Size(180, 33);
            this.radioGenTpRand.TabIndex = 5;
            this.radioGenTpRand.TabStop = true;
            this.radioGenTpRand.Text = "Випадковий";
            this.radioGenTpRand.UseVisualStyleBackColor = true;
            // 
            // radioGenTpDesc
            // 
            this.radioGenTpDesc.AutoSize = true;
            this.radioGenTpDesc.Location = new System.Drawing.Point(11, 82);
            this.radioGenTpDesc.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.radioGenTpDesc.Name = "radioGenTpDesc";
            this.radioGenTpDesc.Size = new System.Drawing.Size(349, 33);
            this.radioGenTpDesc.TabIndex = 4;
            this.radioGenTpDesc.Text = "Зворотньо-упорядкований";
            this.radioGenTpDesc.UseVisualStyleBackColor = true;
            // 
            // radioGenTpAsc
            // 
            this.radioGenTpAsc.AutoSize = true;
            this.radioGenTpAsc.Location = new System.Drawing.Point(11, 39);
            this.radioGenTpAsc.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.radioGenTpAsc.Name = "radioGenTpAsc";
            this.radioGenTpAsc.Size = new System.Drawing.Size(223, 33);
            this.radioGenTpAsc.TabIndex = 3;
            this.radioGenTpAsc.Text = "Упорядкований";
            this.radioGenTpAsc.UseVisualStyleBackColor = true;
            // 
            // genFileElemLen
            // 
            this.genFileElemLen.Location = new System.Drawing.Point(249, 91);
            this.genFileElemLen.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.genFileElemLen.Name = "genFileElemLen";
            this.genFileElemLen.Size = new System.Drawing.Size(155, 35);
            this.genFileElemLen.TabIndex = 5;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(11, 98);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(238, 29);
            this.label5.TabIndex = 4;
            this.label5.Text = "Довжина елемента";
            // 
            // genFileElemCount
            // 
            this.genFileElemCount.Location = new System.Drawing.Point(249, 46);
            this.genFileElemCount.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.genFileElemCount.Name = "genFileElemCount";
            this.genFileElemCount.Size = new System.Drawing.Size(155, 35);
            this.genFileElemCount.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(11, 55);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(182, 29);
            this.label3.TabIndex = 0;
            this.label3.Text = "Розмір масиву";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Gray;
            this.panel1.Location = new System.Drawing.Point(55, 551);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1406, 244);
            this.panel1.TabIndex = 10;
            this.panel1.Visible = false;
            // 
            // lableMessageBottom
            // 
            this.lableMessageBottom.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lableMessageBottom.Location = new System.Drawing.Point(55, 826);
            this.lableMessageBottom.Name = "lableMessageBottom";
            this.lableMessageBottom.Size = new System.Drawing.Size(1406, 70);
            this.lableMessageBottom.TabIndex = 12;
            this.lableMessageBottom.Text = "lableMessageBottom";
            // 
            // buttonStopProcess
            // 
            this.buttonStopProcess.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonStopProcess.Location = new System.Drawing.Point(766, 441);
            this.buttonStopProcess.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.buttonStopProcess.Name = "buttonStopProcess";
            this.buttonStopProcess.Size = new System.Drawing.Size(248, 79);
            this.buttonStopProcess.TabIndex = 13;
            this.buttonStopProcess.Text = "Перервати процес";
            this.buttonStopProcess.UseVisualStyleBackColor = true;
            this.buttonStopProcess.Visible = false;
            this.buttonStopProcess.Click += new System.EventHandler(this.buttonStopProcess_Click);
            // 
            // buttonReopenInputFile
            // 
            this.buttonReopenInputFile.AutoSize = true;
            this.buttonReopenInputFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonReopenInputFile.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.buttonReopenInputFile.Location = new System.Drawing.Point(766, 148);
            this.buttonReopenInputFile.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.buttonReopenInputFile.Name = "buttonReopenInputFile";
            this.buttonReopenInputFile.Size = new System.Drawing.Size(248, 44);
            this.buttonReopenInputFile.TabIndex = 14;
            this.buttonReopenInputFile.Text = "Перечитати файл";
            this.buttonReopenInputFile.UseVisualStyleBackColor = true;
            this.buttonReopenInputFile.Visible = false;
            this.buttonReopenInputFile.Click += new System.EventHandler(this.buttonReopenInputFile_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1515, 930);
            this.Controls.Add(this.buttonReopenInputFile);
            this.Controls.Add(this.buttonStopProcess);
            this.Controls.Add(this.lableMessageBottom);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.buttonSortProcess);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.inputFileName);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonOpenInputFile);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Form1";
            this.Text = "Програма для сортування масивів";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonOpenInputFile;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        public System.Windows.Forms.TextBox inputFileName;
        private System.Windows.Forms.GroupBox groupBox1;
        public System.Windows.Forms.RadioButton radioSortTpRadix;
        public System.Windows.Forms.RadioButton radioSortTpCounting;
        public System.Windows.Forms.RadioButton radioSortTpBlock;
        public System.Windows.Forms.RadioButton radioSortTpFlash;
        private System.Windows.Forms.Button buttonSortProcess;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton radioSortTpAsc;
        private System.Windows.Forms.RadioButton radioSortTpDesc;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox genFileElemLen;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox genFileElemCount;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button buttonGenFile;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.RadioButton radioGenTpRand;
        private System.Windows.Forms.RadioButton radioGenTpDesc;
        private System.Windows.Forms.RadioButton radioGenTpAsc;
        public System.Windows.Forms.Panel panel1;
        public System.Windows.Forms.Label lableMessageBottom;
        private System.Windows.Forms.Button buttonStopProcess;
        private System.Windows.Forms.Button buttonReopenInputFile;
    }
}

