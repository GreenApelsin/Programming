namespace ObjectOrientedPractics
{
    partial class MainForm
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

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.CustomersTab = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.ItemsTabControl = new ObjectOrientedPractics.View.Tabs.ItemsTab();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.CustomersTabControl = new ObjectOrientedPractics.View.Tabs.CustomersTab();
            this.CustomersTab.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.SuspendLayout();
            // 
            // CustomersTab
            // 
            this.CustomersTab.Controls.Add(this.tabPage1);
            this.CustomersTab.Controls.Add(this.tabPage2);
            this.CustomersTab.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CustomersTab.Location = new System.Drawing.Point(0, 0);
            this.CustomersTab.Name = "CustomersTab";
            this.CustomersTab.SelectedIndex = 0;
            this.CustomersTab.Size = new System.Drawing.Size(1028, 657);
            this.CustomersTab.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.ItemsTabControl);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1020, 631);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Items";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // ItemsTabControl
            // 
            this.ItemsTabControl.BackColor = System.Drawing.SystemColors.Window;
            this.ItemsTabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ItemsTabControl.Location = new System.Drawing.Point(3, 3);
            this.ItemsTabControl.MinimumSize = new System.Drawing.Size(800, 500);
            this.ItemsTabControl.Name = "ItemsTabControl";
            this.ItemsTabControl.Size = new System.Drawing.Size(1014, 625);
            this.ItemsTabControl.TabIndex = 0;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.CustomersTabControl);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Size = new System.Drawing.Size(1020, 631);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Customers";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // CustomersTabControl
            // 
            this.CustomersTabControl.BackColor = System.Drawing.SystemColors.Window;
            this.CustomersTabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CustomersTabControl.Location = new System.Drawing.Point(0, 0);
            this.CustomersTabControl.Name = "CustomersTabControl";
            this.CustomersTabControl.Size = new System.Drawing.Size(1020, 631);
            this.CustomersTabControl.TabIndex = 0;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1028, 657);
            this.Controls.Add(this.CustomersTab);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainForm";
            this.Text = "Object Oriented Practics";
            this.CustomersTab.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl CustomersTab;
        private System.Windows.Forms.TabPage tabPage1;
        private View.Tabs.ItemsTab ItemsTabControl;
        private System.Windows.Forms.TabPage tabPage2;
        private View.Tabs.CustomersTab CustomersTabControl;
    }
}

