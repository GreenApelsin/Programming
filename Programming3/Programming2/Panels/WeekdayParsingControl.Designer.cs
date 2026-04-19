namespace Programming2.Panels
{
    partial class WeekdayParsingControl
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.tbParseResult = new System.Windows.Forms.TextBox();
            this.btnParse = new System.Windows.Forms.Button();
            this.tbParseInput = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.tbParseResult);
            this.groupBox3.Controls.Add(this.btnParse);
            this.groupBox3.Controls.Add(this.tbParseInput);
            this.groupBox3.Controls.Add(this.label12);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox3.Location = new System.Drawing.Point(0, 0);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(669, 349);
            this.groupBox3.TabIndex = 9;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Weekday Parsing";
            // 
            // tbParseResult
            // 
            this.tbParseResult.Location = new System.Drawing.Point(17, 100);
            this.tbParseResult.Name = "tbParseResult";
            this.tbParseResult.ReadOnly = true;
            this.tbParseResult.Size = new System.Drawing.Size(179, 20);
            this.tbParseResult.TabIndex = 3;
            this.tbParseResult.TabStop = false;
            // 
            // btnParse
            // 
            this.btnParse.Location = new System.Drawing.Point(201, 58);
            this.btnParse.Name = "btnParse";
            this.btnParse.Size = new System.Drawing.Size(83, 20);
            this.btnParse.TabIndex = 2;
            this.btnParse.Text = "Parse";
            this.btnParse.UseVisualStyleBackColor = true;
            this.btnParse.Click += new System.EventHandler(this.btnParse_Click);
            // 
            // tbParseInput
            // 
            this.tbParseInput.Location = new System.Drawing.Point(17, 58);
            this.tbParseInput.Name = "tbParseInput";
            this.tbParseInput.Size = new System.Drawing.Size(146, 20);
            this.tbParseInput.TabIndex = 1;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(14, 28);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(112, 13);
            this.label12.TabIndex = 0;
            this.label12.Text = "Type value for parsing";
            // 
            // WeekdayParsingControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.groupBox3);
            this.Name = "WeekdayParsingControl";
            this.Size = new System.Drawing.Size(669, 349);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox tbParseResult;
        private System.Windows.Forms.Button btnParse;
        private System.Windows.Forms.TextBox tbParseInput;
        private System.Windows.Forms.Label label12;
    }
}
