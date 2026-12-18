using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Enums;
using ObjectOrientedPractics.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ObjectOrientedPractics
{
    public partial class MainForm : Form
    {
        /// <summary>
        /// Объект класса Store.
        /// </summary>
        private Store _store = new Store();

        public MainForm()
        {
            InitializeComponent();
            ItemsTabControl.Items = _store.Items;
            CustomersTabControl.Customers = _store.Customers;
            CartsTabControl.Items = _store.Items;
            CartsTabControl.Customers = _store.Customers;
            ordersTab1.Customers = _store.Customers;
        }


        /// <summary>
        /// Обновляет данные у страницы корзины.
        /// </summary>
        private void MainTabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (MainTabControl.SelectedTab == tabPage3)
            {
                CartsTabControl.RefreshData();
            }
            if (MainTabControl.SelectedTab == tabPage4)
            {
                ordersTab1.RefreshData();
            }
        }
    }
}
