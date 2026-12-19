using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Enums;
using ObjectOrientedPractics.Services;
using ObjectOrientedPractics.View.Tabs;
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

            ItemsTabControl.ItemsChanged += ItemsTab_ItemsChanged;
            CustomersTabControl.CustomersChanged += CustomersTab_CustomersChanged;
            CartsTabControl.OrderCreated += CartsTabControl_OrderCreated;
        }

        /// <summary>
        /// Обрабатывает изменение списка товаров на вкладке ItemsTab.
        /// Обновляет данные на других вкладках.
        /// </summary>
        private void ItemsTab_ItemsChanged(object sender, EventArgs e)
        {
            CartsTabControl.RefreshData();
            ordersTab1.RefreshData();
        }

        /// <summary>
        /// Обрабатывает изменение списка покупателей на вкладке CustomersTab.
        /// Обновляет данные на других вкладках.
        /// </summary>
        private void CustomersTab_CustomersChanged(object sender, EventArgs e)
        {
            CartsTabControl.RefreshData();
            ordersTab1.RefreshData();
        }

        /// <summary>
        /// Обрабатывает создание нового заказа на вкладке CartsTab.
        /// Обновляет таблицу заказов.
        /// </summary>
        private void CartsTabControl_OrderCreated(object sender, EventArgs e)
        {
            ordersTab1.RefreshData();
        }
    }
}
