namespace ObjectOrientedPractics.View.Tabs
{
    partial class CartsTab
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
            this.MainTableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
            this.ItemsTableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
            this.CartsLabel = new System.Windows.Forms.Label();
            this.ItemsListBox = new System.Windows.Forms.ListBox();
            this.AddToCartButton = new System.Windows.Forms.Button();
            this.CartTableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
            this.CustomerLabel = new System.Windows.Forms.Label();
            this.CartLabel = new System.Windows.Forms.Label();
            this.CartListBox = new System.Windows.Forms.ListBox();
            this.CustomerComboBox = new System.Windows.Forms.ComboBox();
            this.AmountLabel = new System.Windows.Forms.Label();
            this.AmountValueLabel = new System.Windows.Forms.Label();
            this.ButtonsTableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
            this.RemoveItemButton = new System.Windows.Forms.Button();
            this.ClearCartButton = new System.Windows.Forms.Button();
            this.CreateOrderButton = new System.Windows.Forms.Button();
            this.DiscountsCheckedListBox = new System.Windows.Forms.CheckedListBox();
            this.DiscountsLabel = new System.Windows.Forms.Label();
            this.DiscountAmountTitleLabel = new System.Windows.Forms.Label();
            this.DiscountAmountLabel = new System.Windows.Forms.Label();
            this.TotalTitleLabel = new System.Windows.Forms.Label();
            this.TotalLabel = new System.Windows.Forms.Label();
            this.MainTableLayoutPanel.SuspendLayout();
            this.ItemsTableLayoutPanel.SuspendLayout();
            this.CartTableLayoutPanel.SuspendLayout();
            this.ButtonsTableLayoutPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // MainTableLayoutPanel
            // 
            this.MainTableLayoutPanel.ColumnCount = 2;
            this.MainTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.MainTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.MainTableLayoutPanel.Controls.Add(this.ItemsTableLayoutPanel, 0, 0);
            this.MainTableLayoutPanel.Controls.Add(this.CartTableLayoutPanel, 1, 0);
            this.MainTableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MainTableLayoutPanel.Location = new System.Drawing.Point(0, 0);
            this.MainTableLayoutPanel.Name = "MainTableLayoutPanel";
            this.MainTableLayoutPanel.RowCount = 1;
            this.MainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.MainTableLayoutPanel.Size = new System.Drawing.Size(1157, 628);
            this.MainTableLayoutPanel.TabIndex = 0;
            // 
            // ItemsTableLayoutPanel
            // 
            this.ItemsTableLayoutPanel.ColumnCount = 1;
            this.ItemsTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.ItemsTableLayoutPanel.Controls.Add(this.CartsLabel, 0, 0);
            this.ItemsTableLayoutPanel.Controls.Add(this.ItemsListBox, 0, 1);
            this.ItemsTableLayoutPanel.Controls.Add(this.AddToCartButton, 0, 2);
            this.ItemsTableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ItemsTableLayoutPanel.Location = new System.Drawing.Point(3, 3);
            this.ItemsTableLayoutPanel.Name = "ItemsTableLayoutPanel";
            this.ItemsTableLayoutPanel.RowCount = 3;
            this.ItemsTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.ItemsTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.ItemsTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.ItemsTableLayoutPanel.Size = new System.Drawing.Size(456, 622);
            this.ItemsTableLayoutPanel.TabIndex = 0;
            // 
            // CartsLabel
            // 
            this.CartsLabel.AutoSize = true;
            this.CartsLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.CartsLabel.Location = new System.Drawing.Point(3, 0);
            this.CartsLabel.Name = "CartsLabel";
            this.CartsLabel.Size = new System.Drawing.Size(44, 16);
            this.CartsLabel.TabIndex = 0;
            this.CartsLabel.Text = "Items";
            // 
            // ItemsListBox
            // 
            this.ItemsListBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ItemsListBox.FormattingEnabled = true;
            this.ItemsListBox.Location = new System.Drawing.Point(3, 19);
            this.ItemsListBox.Name = "ItemsListBox";
            this.ItemsListBox.Size = new System.Drawing.Size(450, 552);
            this.ItemsListBox.TabIndex = 1;
            // 
            // AddToCartButton
            // 
            this.AddToCartButton.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.AddToCartButton.Location = new System.Drawing.Point(3, 577);
            this.AddToCartButton.Name = "AddToCartButton";
            this.AddToCartButton.Size = new System.Drawing.Size(136, 42);
            this.AddToCartButton.TabIndex = 1;
            this.AddToCartButton.Text = "Add To Cart";
            this.AddToCartButton.UseVisualStyleBackColor = true;
            this.AddToCartButton.Click += new System.EventHandler(this.AddToCartButton_Click);
            // 
            // CartTableLayoutPanel
            // 
            this.CartTableLayoutPanel.ColumnCount = 2;
            this.CartTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.CartTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.CartTableLayoutPanel.Controls.Add(this.CustomerLabel, 0, 0);
            this.CartTableLayoutPanel.Controls.Add(this.CartLabel, 0, 1);
            this.CartTableLayoutPanel.Controls.Add(this.CartListBox, 1, 1);
            this.CartTableLayoutPanel.Controls.Add(this.CustomerComboBox, 1, 0);
            this.CartTableLayoutPanel.Controls.Add(this.AmountLabel, 0, 3);
            this.CartTableLayoutPanel.Controls.Add(this.AmountValueLabel, 1, 3);
            this.CartTableLayoutPanel.Controls.Add(this.ButtonsTableLayoutPanel, 1, 4);
            this.CartTableLayoutPanel.Controls.Add(this.DiscountsCheckedListBox, 1, 7);
            this.CartTableLayoutPanel.Controls.Add(this.DiscountsLabel, 1, 6);
            this.CartTableLayoutPanel.Controls.Add(this.DiscountAmountTitleLabel, 1, 8);
            this.CartTableLayoutPanel.Controls.Add(this.DiscountAmountLabel, 1, 9);
            this.CartTableLayoutPanel.Controls.Add(this.TotalTitleLabel, 1, 10);
            this.CartTableLayoutPanel.Controls.Add(this.TotalLabel, 1, 11);
            this.CartTableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CartTableLayoutPanel.Location = new System.Drawing.Point(465, 3);
            this.CartTableLayoutPanel.Name = "CartTableLayoutPanel";
            this.CartTableLayoutPanel.RowCount = 12;
            this.CartTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.CartTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.CartTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 36.93755F));
            this.CartTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.CartTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.CartTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 63.06244F));
            this.CartTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 18F));
            this.CartTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 89F));
            this.CartTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.CartTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 83F));
            this.CartTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.CartTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 129F));
            this.CartTableLayoutPanel.Size = new System.Drawing.Size(689, 622);
            this.CartTableLayoutPanel.TabIndex = 1;
            // 
            // CustomerLabel
            // 
            this.CustomerLabel.AutoSize = true;
            this.CustomerLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.CustomerLabel.Location = new System.Drawing.Point(3, 0);
            this.CustomerLabel.Name = "CustomerLabel";
            this.CustomerLabel.Size = new System.Drawing.Size(63, 13);
            this.CustomerLabel.TabIndex = 0;
            this.CustomerLabel.Text = "Customer:";
            // 
            // CartLabel
            // 
            this.CartLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.CartLabel.AutoSize = true;
            this.CartTableLayoutPanel.SetColumnSpan(this.CartLabel, 2);
            this.CartLabel.Location = new System.Drawing.Point(3, 27);
            this.CartLabel.Name = "CartLabel";
            this.CartLabel.Size = new System.Drawing.Size(29, 13);
            this.CartLabel.TabIndex = 2;
            this.CartLabel.Text = "Cart:";
            // 
            // CartListBox
            // 
            this.CartTableLayoutPanel.SetColumnSpan(this.CartListBox, 2);
            this.CartListBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CartListBox.FormattingEnabled = true;
            this.CartListBox.Location = new System.Drawing.Point(3, 43);
            this.CartListBox.Name = "CartListBox";
            this.CartListBox.Size = new System.Drawing.Size(683, 58);
            this.CartListBox.TabIndex = 3;
            // 
            // CustomerComboBox
            // 
            this.CustomerComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.CustomerComboBox.FormattingEnabled = true;
            this.CustomerComboBox.Location = new System.Drawing.Point(72, 3);
            this.CustomerComboBox.Name = "CustomerComboBox";
            this.CustomerComboBox.Size = new System.Drawing.Size(614, 21);
            this.CustomerComboBox.TabIndex = 4;
            this.CustomerComboBox.SelectedIndexChanged += new System.EventHandler(this.CustomerComboBox_SelectedIndexChanged);
            // 
            // AmountLabel
            // 
            this.AmountLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.AmountLabel.AutoSize = true;
            this.CartTableLayoutPanel.SetColumnSpan(this.AmountLabel, 2);
            this.AmountLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.AmountLabel.Location = new System.Drawing.Point(624, 104);
            this.AmountLabel.Name = "AmountLabel";
            this.AmountLabel.Size = new System.Drawing.Size(62, 16);
            this.AmountLabel.TabIndex = 5;
            this.AmountLabel.Text = "Amount:";
            // 
            // AmountValueLabel
            // 
            this.AmountValueLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.AmountValueLabel.AutoSize = true;
            this.CartTableLayoutPanel.SetColumnSpan(this.AmountValueLabel, 2);
            this.AmountValueLabel.Location = new System.Drawing.Point(651, 120);
            this.AmountValueLabel.Name = "AmountValueLabel";
            this.AmountValueLabel.Size = new System.Drawing.Size(35, 13);
            this.AmountValueLabel.TabIndex = 6;
            this.AmountValueLabel.Text = "label1";
            // 
            // ButtonsTableLayoutPanel
            // 
            this.ButtonsTableLayoutPanel.AutoSize = true;
            this.ButtonsTableLayoutPanel.ColumnCount = 4;
            this.CartTableLayoutPanel.SetColumnSpan(this.ButtonsTableLayoutPanel, 2);
            this.ButtonsTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.ButtonsTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.ButtonsTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.ButtonsTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.ButtonsTableLayoutPanel.Controls.Add(this.RemoveItemButton, 2, 0);
            this.ButtonsTableLayoutPanel.Controls.Add(this.ClearCartButton, 3, 0);
            this.ButtonsTableLayoutPanel.Controls.Add(this.CreateOrderButton, 0, 0);
            this.ButtonsTableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ButtonsTableLayoutPanel.Location = new System.Drawing.Point(3, 136);
            this.ButtonsTableLayoutPanel.Name = "ButtonsTableLayoutPanel";
            this.ButtonsTableLayoutPanel.RowCount = 1;
            this.ButtonsTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.ButtonsTableLayoutPanel.Size = new System.Drawing.Size(683, 104);
            this.ButtonsTableLayoutPanel.TabIndex = 7;
            // 
            // RemoveItemButton
            // 
            this.RemoveItemButton.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.RemoveItemButton.Location = new System.Drawing.Point(529, 3);
            this.RemoveItemButton.Name = "RemoveItemButton";
            this.RemoveItemButton.Size = new System.Drawing.Size(80, 33);
            this.RemoveItemButton.TabIndex = 1;
            this.RemoveItemButton.Text = "Remove item";
            this.RemoveItemButton.UseVisualStyleBackColor = true;
            this.RemoveItemButton.Click += new System.EventHandler(this.RemoveItemButton_Click);
            // 
            // ClearCartButton
            // 
            this.ClearCartButton.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.ClearCartButton.Location = new System.Drawing.Point(615, 3);
            this.ClearCartButton.Name = "ClearCartButton";
            this.ClearCartButton.Size = new System.Drawing.Size(65, 33);
            this.ClearCartButton.TabIndex = 2;
            this.ClearCartButton.Text = "Clear cart";
            this.ClearCartButton.UseVisualStyleBackColor = true;
            this.ClearCartButton.Click += new System.EventHandler(this.ClearCartButton_Click);
            // 
            // CreateOrderButton
            // 
            this.CreateOrderButton.Location = new System.Drawing.Point(3, 3);
            this.CreateOrderButton.Name = "CreateOrderButton";
            this.CreateOrderButton.Size = new System.Drawing.Size(80, 33);
            this.CreateOrderButton.TabIndex = 0;
            this.CreateOrderButton.Text = "Create order";
            this.CreateOrderButton.UseVisualStyleBackColor = true;
            this.CreateOrderButton.Click += new System.EventHandler(this.CreateOrderButton_Click);
            // 
            // DiscountsCheckedListBox
            // 
            this.DiscountsCheckedListBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.DiscountsCheckedListBox.CheckOnClick = true;
            this.DiscountsCheckedListBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DiscountsCheckedListBox.FormattingEnabled = true;
            this.DiscountsCheckedListBox.Location = new System.Drawing.Point(72, 264);
            this.DiscountsCheckedListBox.Name = "DiscountsCheckedListBox";
            this.DiscountsCheckedListBox.Size = new System.Drawing.Size(614, 83);
            this.DiscountsCheckedListBox.TabIndex = 8;
            this.DiscountsCheckedListBox.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.DiscountsCheckedListBox_ItemCheck);
            // 
            // DiscountsLabel
            // 
            this.DiscountsLabel.AutoSize = true;
            this.DiscountsLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.DiscountsLabel.Location = new System.Drawing.Point(72, 243);
            this.DiscountsLabel.Name = "DiscountsLabel";
            this.DiscountsLabel.Size = new System.Drawing.Size(67, 13);
            this.DiscountsLabel.TabIndex = 9;
            this.DiscountsLabel.Text = "Discounts:";
            // 
            // DiscountAmountTitleLabel
            // 
            this.DiscountAmountTitleLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.DiscountAmountTitleLabel.AutoSize = true;
            this.DiscountAmountTitleLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.DiscountAmountTitleLabel.Location = new System.Drawing.Point(579, 350);
            this.DiscountAmountTitleLabel.Name = "DiscountAmountTitleLabel";
            this.DiscountAmountTitleLabel.Size = new System.Drawing.Size(107, 13);
            this.DiscountAmountTitleLabel.TabIndex = 10;
            this.DiscountAmountTitleLabel.Text = "Discount Amount:";
            // 
            // DiscountAmountLabel
            // 
            this.DiscountAmountLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.DiscountAmountLabel.AutoSize = true;
            this.DiscountAmountLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.DiscountAmountLabel.Location = new System.Drawing.Point(636, 382);
            this.DiscountAmountLabel.Name = "DiscountAmountLabel";
            this.DiscountAmountLabel.Size = new System.Drawing.Size(50, 16);
            this.DiscountAmountLabel.TabIndex = 11;
            this.DiscountAmountLabel.Text = "label1";
            // 
            // TotalTitleLabel
            // 
            this.TotalTitleLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.TotalTitleLabel.AutoSize = true;
            this.TotalTitleLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.TotalTitleLabel.Location = new System.Drawing.Point(635, 465);
            this.TotalTitleLabel.Name = "TotalTitleLabel";
            this.TotalTitleLabel.Size = new System.Drawing.Size(51, 13);
            this.TotalTitleLabel.TabIndex = 12;
            this.TotalTitleLabel.Text = "TOTAL:";
            // 
            // TotalLabel
            // 
            this.TotalLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.TotalLabel.AutoSize = true;
            this.TotalLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.TotalLabel.Location = new System.Drawing.Point(636, 492);
            this.TotalLabel.Name = "TotalLabel";
            this.TotalLabel.Size = new System.Drawing.Size(50, 16);
            this.TotalLabel.TabIndex = 13;
            this.TotalLabel.Text = "label2";
            // 
            // CartsTab
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.MainTableLayoutPanel);
            this.Name = "CartsTab";
            this.Size = new System.Drawing.Size(1157, 628);
            this.MainTableLayoutPanel.ResumeLayout(false);
            this.ItemsTableLayoutPanel.ResumeLayout(false);
            this.ItemsTableLayoutPanel.PerformLayout();
            this.CartTableLayoutPanel.ResumeLayout(false);
            this.CartTableLayoutPanel.PerformLayout();
            this.ButtonsTableLayoutPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel MainTableLayoutPanel;
        private System.Windows.Forms.TableLayoutPanel ItemsTableLayoutPanel;
        private System.Windows.Forms.Label CartsLabel;
        private System.Windows.Forms.ListBox ItemsListBox;
        private System.Windows.Forms.Button AddToCartButton;
        private System.Windows.Forms.TableLayoutPanel CartTableLayoutPanel;
        private System.Windows.Forms.Label CustomerLabel;
        private System.Windows.Forms.Label CartLabel;
        private System.Windows.Forms.ListBox CartListBox;
        private System.Windows.Forms.ComboBox CustomerComboBox;
        private System.Windows.Forms.Label AmountLabel;
        private System.Windows.Forms.Label AmountValueLabel;
        private System.Windows.Forms.TableLayoutPanel ButtonsTableLayoutPanel;
        private System.Windows.Forms.Button CreateOrderButton;
        private System.Windows.Forms.Button RemoveItemButton;
        private System.Windows.Forms.Button ClearCartButton;
        private System.Windows.Forms.CheckedListBox DiscountsCheckedListBox;
        private System.Windows.Forms.Label DiscountsLabel;
        private System.Windows.Forms.Label DiscountAmountTitleLabel;
        private System.Windows.Forms.Label DiscountAmountLabel;
        private System.Windows.Forms.Label TotalTitleLabel;
        private System.Windows.Forms.Label TotalLabel;
    }
}
