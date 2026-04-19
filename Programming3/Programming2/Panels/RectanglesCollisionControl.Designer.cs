namespace Programming2.Panels
{
    partial class RectanglesCollisionControl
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
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.groupBoxProperties = new System.Windows.Forms.GroupBox();
            this.label19 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.rectLengthTextBox = new System.Windows.Forms.TextBox();
            this.rectWidthTextBox = new System.Windows.Forms.TextBox();
            this.rectYTextBox = new System.Windows.Forms.TextBox();
            this.rectXTextBox = new System.Windows.Forms.TextBox();
            this.rectIdTextBox = new System.Windows.Forms.TextBox();
            this.rectangles2ListBox = new System.Windows.Forms.ListBox();
            this.buttonsPanel = new System.Windows.Forms.Panel();
            this.removeRectangleButton = new System.Windows.Forms.Button();
            this.addRectangleButton = new System.Windows.Forms.Button();
            this.label14 = new System.Windows.Forms.Label();
            this.canvasPanel = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.groupBoxProperties.SuspendLayout();
            this.buttonsPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.BackColor = System.Drawing.Color.White;
            this.splitContainer1.Panel1.Controls.Add(this.tableLayoutPanel1);
            this.splitContainer1.Panel1.Controls.Add(this.label14);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.canvasPanel);
            this.splitContainer1.Size = new System.Drawing.Size(1042, 569);
            this.splitContainer1.SplitterDistance = 378;
            this.splitContainer1.TabIndex = 1;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.groupBoxProperties, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.rectangles2ListBox, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.buttonsPanel, 0, 1);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(36, 39);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 63.77551F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 36.22449F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 273F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(308, 470);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // groupBoxProperties
            // 
            this.groupBoxProperties.Controls.Add(this.label19);
            this.groupBoxProperties.Controls.Add(this.label18);
            this.groupBoxProperties.Controls.Add(this.label17);
            this.groupBoxProperties.Controls.Add(this.label16);
            this.groupBoxProperties.Controls.Add(this.label15);
            this.groupBoxProperties.Controls.Add(this.rectLengthTextBox);
            this.groupBoxProperties.Controls.Add(this.rectWidthTextBox);
            this.groupBoxProperties.Controls.Add(this.rectYTextBox);
            this.groupBoxProperties.Controls.Add(this.rectXTextBox);
            this.groupBoxProperties.Controls.Add(this.rectIdTextBox);
            this.groupBoxProperties.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBoxProperties.Location = new System.Drawing.Point(3, 199);
            this.groupBoxProperties.Name = "groupBoxProperties";
            this.groupBoxProperties.Size = new System.Drawing.Size(302, 268);
            this.groupBoxProperties.TabIndex = 3;
            this.groupBoxProperties.TabStop = false;
            this.groupBoxProperties.Text = "Selected Rectangles";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(45, 205);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(41, 13);
            this.label19.TabIndex = 9;
            this.label19.Text = "Height:";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(48, 169);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(38, 13);
            this.label18.TabIndex = 8;
            this.label18.Text = "Width:";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(69, 125);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(17, 13);
            this.label17.TabIndex = 7;
            this.label17.Text = "Y:";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(65, 84);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(17, 13);
            this.label16.TabIndex = 6;
            this.label16.Text = "X:";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(64, 39);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(18, 13);
            this.label15.TabIndex = 5;
            this.label15.Text = "id:";
            // 
            // rectLengthTextBox
            // 
            this.rectLengthTextBox.Location = new System.Drawing.Point(112, 198);
            this.rectLengthTextBox.Name = "rectLengthTextBox";
            this.rectLengthTextBox.Size = new System.Drawing.Size(98, 20);
            this.rectLengthTextBox.TabIndex = 4;
            this.rectLengthTextBox.TextChanged += new System.EventHandler(this.lengthTextBox_TextChanged2);
            // 
            // rectWidthTextBox
            // 
            this.rectWidthTextBox.Location = new System.Drawing.Point(112, 162);
            this.rectWidthTextBox.Name = "rectWidthTextBox";
            this.rectWidthTextBox.Size = new System.Drawing.Size(98, 20);
            this.rectWidthTextBox.TabIndex = 3;
            this.rectWidthTextBox.TextChanged += new System.EventHandler(this.widthTextBox_TextChanged2);
            // 
            // rectYTextBox
            // 
            this.rectYTextBox.Location = new System.Drawing.Point(112, 118);
            this.rectYTextBox.Name = "rectYTextBox";
            this.rectYTextBox.Size = new System.Drawing.Size(98, 20);
            this.rectYTextBox.TabIndex = 2;
            this.rectYTextBox.TextChanged += new System.EventHandler(this.rectYTextBox_TextChanged);
            // 
            // rectXTextBox
            // 
            this.rectXTextBox.Location = new System.Drawing.Point(112, 77);
            this.rectXTextBox.Name = "rectXTextBox";
            this.rectXTextBox.Size = new System.Drawing.Size(98, 20);
            this.rectXTextBox.TabIndex = 1;
            this.rectXTextBox.TextChanged += new System.EventHandler(this.rectXTextBox_TextChanged);
            // 
            // rectIdTextBox
            // 
            this.rectIdTextBox.BackColor = System.Drawing.SystemColors.Control;
            this.rectIdTextBox.Location = new System.Drawing.Point(112, 32);
            this.rectIdTextBox.Name = "rectIdTextBox";
            this.rectIdTextBox.ReadOnly = true;
            this.rectIdTextBox.Size = new System.Drawing.Size(98, 20);
            this.rectIdTextBox.TabIndex = 0;
            // 
            // rectangles2ListBox
            // 
            this.rectangles2ListBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rectangles2ListBox.FormattingEnabled = true;
            this.rectangles2ListBox.Location = new System.Drawing.Point(3, 3);
            this.rectangles2ListBox.Name = "rectangles2ListBox";
            this.rectangles2ListBox.Size = new System.Drawing.Size(302, 119);
            this.rectangles2ListBox.TabIndex = 0;
            this.rectangles2ListBox.SelectedIndexChanged += new System.EventHandler(this.rectanglesListBox_SelectedIndexChanged2);
            // 
            // buttonsPanel
            // 
            this.buttonsPanel.Controls.Add(this.removeRectangleButton);
            this.buttonsPanel.Controls.Add(this.addRectangleButton);
            this.buttonsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonsPanel.Location = new System.Drawing.Point(3, 128);
            this.buttonsPanel.Name = "buttonsPanel";
            this.buttonsPanel.Size = new System.Drawing.Size(302, 65);
            this.buttonsPanel.TabIndex = 2;
            // 
            // removeRectangleButton
            // 
            this.removeRectangleButton.BackColor = System.Drawing.Color.WhiteSmoke;
            this.removeRectangleButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.removeRectangleButton.Location = new System.Drawing.Point(182, 22);
            this.removeRectangleButton.Name = "removeRectangleButton";
            this.removeRectangleButton.Size = new System.Drawing.Size(81, 26);
            this.removeRectangleButton.TabIndex = 3;
            this.removeRectangleButton.Text = "Remove";
            this.removeRectangleButton.UseVisualStyleBackColor = false;
            this.removeRectangleButton.Click += new System.EventHandler(this.removeRectangleButton_Click);
            // 
            // addRectangleButton
            // 
            this.addRectangleButton.BackColor = System.Drawing.Color.WhiteSmoke;
            this.addRectangleButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addRectangleButton.Location = new System.Drawing.Point(45, 22);
            this.addRectangleButton.Name = "addRectangleButton";
            this.addRectangleButton.Size = new System.Drawing.Size(76, 26);
            this.addRectangleButton.TabIndex = 3;
            this.addRectangleButton.Text = "Add";
            this.addRectangleButton.UseVisualStyleBackColor = false;
            this.addRectangleButton.Click += new System.EventHandler(this.addRectangleButton_Click);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(33, 23);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(61, 13);
            this.label14.TabIndex = 1;
            this.label14.Text = "Rectangles";
            // 
            // canvasPanel
            // 
            this.canvasPanel.BackColor = System.Drawing.Color.White;
            this.canvasPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.canvasPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.canvasPanel.Location = new System.Drawing.Point(0, 0);
            this.canvasPanel.Name = "canvasPanel";
            this.canvasPanel.Size = new System.Drawing.Size(660, 569);
            this.canvasPanel.TabIndex = 0;
            // 
            // RectanglesCollisionControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.splitContainer1);
            this.Name = "RectanglesCollisionControl";
            this.Size = new System.Drawing.Size(1042, 569);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.groupBoxProperties.ResumeLayout(false);
            this.groupBoxProperties.PerformLayout();
            this.buttonsPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox groupBoxProperties;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox rectLengthTextBox;
        private System.Windows.Forms.TextBox rectWidthTextBox;
        private System.Windows.Forms.TextBox rectYTextBox;
        private System.Windows.Forms.TextBox rectXTextBox;
        private System.Windows.Forms.TextBox rectIdTextBox;
        private System.Windows.Forms.ListBox rectangles2ListBox;
        private System.Windows.Forms.Panel buttonsPanel;
        private System.Windows.Forms.Button removeRectangleButton;
        private System.Windows.Forms.Button addRectangleButton;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Panel canvasPanel;
    }
}
