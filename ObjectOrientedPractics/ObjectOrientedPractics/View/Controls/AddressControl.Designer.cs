namespace ObjectOrientedPractics.View.Controls
{
    partial class AddressControl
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
            this.components = new System.ComponentModel.Container();
            this.DeliveryAddressLabel = new System.Windows.Forms.Label();
            this.PostIndexLabel = new System.Windows.Forms.Label();
            this.CountryLabel = new System.Windows.Forms.Label();
            this.CityLabel = new System.Windows.Forms.Label();
            this.StreetLabel = new System.Windows.Forms.Label();
            this.BuildingLabel = new System.Windows.Forms.Label();
            this.ApartmentLabel = new System.Windows.Forms.Label();
            this.PostIndexTextBox = new System.Windows.Forms.TextBox();
            this.CountryTextBox = new System.Windows.Forms.TextBox();
            this.CityTextBox = new System.Windows.Forms.TextBox();
            this.StreetTextBox = new System.Windows.Forms.TextBox();
            this.BuildingTextBox = new System.Windows.Forms.TextBox();
            this.ApartmentTextBox = new System.Windows.Forms.TextBox();
            this.AddressToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.AddressTableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
            this.AddressTableLayoutPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // DeliveryAddressLabel
            // 
            this.DeliveryAddressLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.DeliveryAddressLabel.AutoSize = true;
            this.AddressTableLayoutPanel.SetColumnSpan(this.DeliveryAddressLabel, 4);
            this.DeliveryAddressLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.DeliveryAddressLabel.Location = new System.Drawing.Point(3, 3);
            this.DeliveryAddressLabel.Margin = new System.Windows.Forms.Padding(3);
            this.DeliveryAddressLabel.Name = "DeliveryAddressLabel";
            this.DeliveryAddressLabel.Size = new System.Drawing.Size(98, 13);
            this.DeliveryAddressLabel.TabIndex = 0;
            this.DeliveryAddressLabel.Text = "DeliveryAddress";
            // 
            // PostIndexLabel
            // 
            this.PostIndexLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.PostIndexLabel.AutoSize = true;
            this.PostIndexLabel.Location = new System.Drawing.Point(3, 25);
            this.PostIndexLabel.Margin = new System.Windows.Forms.Padding(3);
            this.PostIndexLabel.Name = "PostIndexLabel";
            this.PostIndexLabel.Size = new System.Drawing.Size(60, 13);
            this.PostIndexLabel.TabIndex = 1;
            this.PostIndexLabel.Text = "Post Index:";
            // 
            // CountryLabel
            // 
            this.CountryLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.CountryLabel.AutoSize = true;
            this.CountryLabel.Location = new System.Drawing.Point(3, 51);
            this.CountryLabel.Margin = new System.Windows.Forms.Padding(3);
            this.CountryLabel.Name = "CountryLabel";
            this.CountryLabel.Size = new System.Drawing.Size(46, 13);
            this.CountryLabel.TabIndex = 2;
            this.CountryLabel.Text = "Country:";
            // 
            // CityLabel
            // 
            this.CityLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.CityLabel.AutoSize = true;
            this.CityLabel.Location = new System.Drawing.Point(452, 51);
            this.CityLabel.Margin = new System.Windows.Forms.Padding(3);
            this.CityLabel.Name = "CityLabel";
            this.CityLabel.Size = new System.Drawing.Size(27, 13);
            this.CityLabel.TabIndex = 3;
            this.CityLabel.Text = "City:";
            // 
            // StreetLabel
            // 
            this.StreetLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.StreetLabel.AutoSize = true;
            this.StreetLabel.Location = new System.Drawing.Point(3, 77);
            this.StreetLabel.Margin = new System.Windows.Forms.Padding(3);
            this.StreetLabel.Name = "StreetLabel";
            this.StreetLabel.Size = new System.Drawing.Size(38, 13);
            this.StreetLabel.TabIndex = 4;
            this.StreetLabel.Text = "Street:";
            // 
            // BuildingLabel
            // 
            this.BuildingLabel.AutoSize = true;
            this.BuildingLabel.Location = new System.Drawing.Point(3, 100);
            this.BuildingLabel.Margin = new System.Windows.Forms.Padding(3);
            this.BuildingLabel.Name = "BuildingLabel";
            this.BuildingLabel.Size = new System.Drawing.Size(47, 13);
            this.BuildingLabel.TabIndex = 5;
            this.BuildingLabel.Text = "Building:";
            // 
            // ApartmentLabel
            // 
            this.ApartmentLabel.AutoSize = true;
            this.ApartmentLabel.Location = new System.Drawing.Point(452, 100);
            this.ApartmentLabel.Margin = new System.Windows.Forms.Padding(3);
            this.ApartmentLabel.Name = "ApartmentLabel";
            this.ApartmentLabel.Size = new System.Drawing.Size(58, 13);
            this.ApartmentLabel.TabIndex = 6;
            this.ApartmentLabel.Text = "Apartment:";
            // 
            // PostIndexTextBox
            // 
            this.PostIndexTextBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.PostIndexTextBox.Location = new System.Drawing.Point(69, 22);
            this.PostIndexTextBox.Name = "PostIndexTextBox";
            this.PostIndexTextBox.Size = new System.Drawing.Size(173, 20);
            this.PostIndexTextBox.TabIndex = 7;
            // 
            // CountryTextBox
            // 
            this.CountryTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.CountryTextBox.Location = new System.Drawing.Point(69, 48);
            this.CountryTextBox.Name = "CountryTextBox";
            this.CountryTextBox.Size = new System.Drawing.Size(377, 20);
            this.CountryTextBox.TabIndex = 8;
            // 
            // CityTextBox
            // 
            this.CityTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.CityTextBox.Location = new System.Drawing.Point(516, 48);
            this.CityTextBox.Name = "CityTextBox";
            this.CityTextBox.Size = new System.Drawing.Size(377, 20);
            this.CityTextBox.TabIndex = 9;
            // 
            // StreetTextBox
            // 
            this.StreetTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.AddressTableLayoutPanel.SetColumnSpan(this.StreetTextBox, 3);
            this.StreetTextBox.Location = new System.Drawing.Point(69, 74);
            this.StreetTextBox.Name = "StreetTextBox";
            this.StreetTextBox.Size = new System.Drawing.Size(824, 20);
            this.StreetTextBox.TabIndex = 10;
            // 
            // BuildingTextBox
            // 
            this.BuildingTextBox.Location = new System.Drawing.Point(69, 100);
            this.BuildingTextBox.Name = "BuildingTextBox";
            this.BuildingTextBox.Size = new System.Drawing.Size(173, 20);
            this.BuildingTextBox.TabIndex = 11;
            // 
            // ApartmentTextBox
            // 
            this.ApartmentTextBox.Location = new System.Drawing.Point(516, 100);
            this.ApartmentTextBox.Name = "ApartmentTextBox";
            this.ApartmentTextBox.Size = new System.Drawing.Size(108, 20);
            this.ApartmentTextBox.TabIndex = 12;
            // 
            // AddressToolTip
            // 
            this.AddressToolTip.AutoPopDelay = 5000;
            this.AddressToolTip.InitialDelay = 500;
            this.AddressToolTip.ReshowDelay = 100;
            this.AddressToolTip.ShowAlways = true;
            // 
            // AddressTableLayoutPanel
            // 
            this.AddressTableLayoutPanel.ColumnCount = 4;
            this.AddressTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.AddressTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.AddressTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.AddressTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.AddressTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.AddressTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.AddressTableLayoutPanel.Controls.Add(this.DeliveryAddressLabel, 0, 0);
            this.AddressTableLayoutPanel.Controls.Add(this.PostIndexLabel, 0, 1);
            this.AddressTableLayoutPanel.Controls.Add(this.CityLabel, 2, 2);
            this.AddressTableLayoutPanel.Controls.Add(this.StreetLabel, 0, 3);
            this.AddressTableLayoutPanel.Controls.Add(this.BuildingLabel, 0, 4);
            this.AddressTableLayoutPanel.Controls.Add(this.ApartmentLabel, 2, 4);
            this.AddressTableLayoutPanel.Controls.Add(this.PostIndexTextBox, 1, 1);
            this.AddressTableLayoutPanel.Controls.Add(this.CityTextBox, 3, 2);
            this.AddressTableLayoutPanel.Controls.Add(this.StreetTextBox, 1, 3);
            this.AddressTableLayoutPanel.Controls.Add(this.BuildingTextBox, 1, 4);
            this.AddressTableLayoutPanel.Controls.Add(this.ApartmentTextBox, 3, 4);
            this.AddressTableLayoutPanel.Controls.Add(this.CountryTextBox, 1, 2);
            this.AddressTableLayoutPanel.Controls.Add(this.CountryLabel, 0, 2);
            this.AddressTableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AddressTableLayoutPanel.Location = new System.Drawing.Point(0, 0);
            this.AddressTableLayoutPanel.Name = "AddressTableLayoutPanel";
            this.AddressTableLayoutPanel.RowCount = 5;
            this.AddressTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.AddressTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.AddressTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.AddressTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.AddressTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.AddressTableLayoutPanel.Size = new System.Drawing.Size(896, 465);
            this.AddressTableLayoutPanel.TabIndex = 13;
            // 
            // AddressControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.AddressTableLayoutPanel);
            this.Name = "AddressControl";
            this.Size = new System.Drawing.Size(896, 465);
            this.AddressTableLayoutPanel.ResumeLayout(false);
            this.AddressTableLayoutPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label DeliveryAddressLabel;
        private System.Windows.Forms.Label PostIndexLabel;
        private System.Windows.Forms.Label CountryLabel;
        private System.Windows.Forms.Label CityLabel;
        private System.Windows.Forms.Label StreetLabel;
        private System.Windows.Forms.Label BuildingLabel;
        private System.Windows.Forms.Label ApartmentLabel;
        private System.Windows.Forms.TextBox PostIndexTextBox;
        private System.Windows.Forms.TextBox CountryTextBox;
        private System.Windows.Forms.TextBox CityTextBox;
        private System.Windows.Forms.TextBox StreetTextBox;
        private System.Windows.Forms.TextBox BuildingTextBox;
        private System.Windows.Forms.TextBox ApartmentTextBox;
        private System.Windows.Forms.ToolTip AddressToolTip;
        private System.Windows.Forms.TableLayoutPanel AddressTableLayoutPanel;
    }
}
