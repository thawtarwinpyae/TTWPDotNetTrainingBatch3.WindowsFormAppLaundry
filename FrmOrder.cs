using LaundryServiceConsoleApp.Database.AppDbContext.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TTWPDotNetTrainingBatch3.WindowsFormAppLaundry
{
    public partial class FrmOrder : Form
    {
        private readonly AppDbContext db = new AppDbContext();
        private int editId = 0;
        public FrmOrder()
        {
            InitializeComponent();
        }

        private void FrmOrder_Load(object sender, EventArgs e)
        {
            BindData();
            BindServiceData();
            BindStatusData();
        }

        private void BindServiceData()
        {
            // Fetch active services
            var services = db.TblServices
                                  .Where(s => !s.DeleteFlag)
                                  .ToList();

            // Bind to ComboBox
            cboService.DataSource = services;
            cboService.DisplayMember = "ServiceName";  // what user sees
            cboService.ValueMember = "ServiceId";      // underlying value
        }

        private void BindStatusData()
        {
            var statusList = Enum.GetValues(typeof(OrderStatus))
                                     .Cast<OrderStatus>()
                                     .Select(s => new { Text = s.ToString(), Value = (int)s })
                                     .ToList();

            cboStatus.DataSource = statusList;
            cboStatus.DisplayMember = "Text";   // what user sees
            cboStatus.ValueMember = "Value";    // underlying int value
        }

        private void BindData()
        {

            var orderDetails = from od in db.TblOrderDetails
                               join o in db.TblOrders on od.OrderId equals o.OrderId
                               join c in db.TblCustomers on o.CustomerId equals c.CustomerId
                               join s in db.TblServices on od.ServiceId equals s.ServiceId
                               where !od.DeleteFlag && !c.DeleteFlag && !s.DeleteFlag   // ✅ exclude soft-deleted
                               orderby od.OrderDetailId descending
                               select new
                               {
                                   od.OrderId,
                                   CustomerName = c.CustomerName,
                                   ServiceName = s.ServiceName,
                                   od.Weight,
                                   o.OrderDate,
                                   o.Status
                               };

            dgvData.DataSource = orderDetails.ToList();
        }

        private void ClearControls()
        {
            txtCustomerId.Clear();
            txtWeight.Clear();
            cboService.Enabled = true;
            cboStatus.Enabled = true;
            txtCustomerId.Enabled = true;
            cboService.SelectedIndex = 0;
            cboStatus.SelectedIndex = 0;
            txtCustomerId.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (editId == 0)
            {
                Save();
            }
            else
            {
                Edit();

            }

            ClearControls();
            BindData();

        }

        private void Save()
        {
            int customerId = Convert.ToInt32(txtCustomerId.Text.Trim());
            DateTime orderDate = DateTime.Now;
            string status = cboStatus.Text;
            int serviceId = Convert.ToInt32(cboService.SelectedValue.ToString());
            int weight = Convert.ToInt32(txtWeight.Text.Trim());



            TblOrder order = new TblOrder()
            {
                CustomerId = customerId,
                OrderDate = orderDate,
                Status = status,
                CreatedDateTime = DateTime.Now
            };



            db.TblOrders.Add(order);
            int result = db.SaveChanges();

            string msg = result>0 ? "Order added!" : "No Order added!";
            MessageBox.Show(msg);

            var service = db.TblServices.FirstOrDefault(s => s.ServiceId == serviceId && !s.DeleteFlag);


            TblOrderDetail orderDetail = new TblOrderDetail()
            {
                OrderId = order.OrderId,
                ServiceId = serviceId,
                Weight = weight,
                SubTotal = weight * service.PricePerKg,
                DeleteFlag = false,
                CreatedDateTime = DateTime.Now
            };

            db.TblOrderDetails.Add(orderDetail);
            db.SaveChanges();

            ClearControls();
            BindData();
        }
        private void Edit()
        {
            //int customerId = Convert.ToInt32(txtCustomerId.Text.Trim());
            //DateTime orderDate = DateTime.Now;
            string status = cboStatus.Text;
            // int serviceId = Convert.ToInt32(cboService.SelectedValue.ToString());
            int weight = Convert.ToInt32(txtWeight.Text.Trim());



            var item = (from o in db.TblOrders
                        join od in db.TblOrderDetails on o.OrderId equals od.OrderId
                        join s in db.TblServices on od.ServiceId equals s.ServiceId
                        where o.OrderId == editId && !od.DeleteFlag && !s.DeleteFlag
                        select new { Order = o, Detail = od, Service = s })
                         .FirstOrDefault();

            item.Detail.Weight = weight;
            item.Order.Status = status;
            item.Order.ModifiedDateTime = DateTime.Now;
            item.Detail.ModifiedDateTime = DateTime.Now;

            int result = db.SaveChanges();
            string message = result > 0 ? "Updating Successful." : "Updating Failed.";
            MessageBox.Show(message);

            editId = 0;
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearControls();
        }
        private void dgvData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) return;

            if (e.ColumnIndex == 0) //Edit
            {
                cboService.ResetText();
                cboStatus.ResetText();

                string value = dgvData.Rows[e.RowIndex].Cells[2].Value.ToString();

                int id = Convert.ToInt32(value);


                var item = (from o in db.TblOrders
                            join od in db.TblOrderDetails on o.OrderId equals od.OrderId
                            join s in db.TblServices on od.ServiceId equals s.ServiceId
                            where o.OrderId == id && !od.DeleteFlag && !s.DeleteFlag
                            select new { Order = o, Detail = od, Service = s })
                         .ToList();

                var itemOrder = item.First().Order;
                txtCustomerId.Text = itemOrder.CustomerId.ToString();
                txtCustomerId.Enabled = false;

                var itemOrderDetail = item.First().Detail;
                txtWeight.Text = itemOrderDetail.Weight.ToString();

                cboStatus.SelectedText = itemOrder.Status.ToString();

                var itemService = item.First().Service;
                cboService.SelectedIndex = -1;
                cboService.SelectedText = itemService.ServiceName.ToString();
                cboService.Enabled = false;

                editId = itemOrder.OrderId;

            }
            else if (e.ColumnIndex == 1) //Delete
            {
                var result = MessageBox.Show("Are you sure want to delete?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.No) return;

                // Delete Flag = true
                string value = dgvData.Rows[e.RowIndex].Cells[2].Value.ToString();

                int id = Convert.ToInt32(value);


                var item = (from o in db.TblOrders
                            join od in db.TblOrderDetails on o.OrderId equals od.OrderId
                            join s in db.TblServices on od.ServiceId equals s.ServiceId
                            where o.OrderId == id && !od.DeleteFlag && !s.DeleteFlag
                            select new { Order = o, Detail = od, Service = s })
                         .FirstOrDefault();

                item.Detail.DeleteFlag = true;
                item.Order.Status = OrderStatus.Canceled.ToString();
                item.Order.ModifiedDateTime = DateTime.Now;
                item.Detail.ModifiedDateTime = DateTime.Now;

                int resultDelete = db.SaveChanges();
                string message = resultDelete > 0 ? "Deleting Successful." : "Deleting Failed.";
                MessageBox.Show(message);

                ClearControls();
                BindData();
            }
        }



    }
}

public enum OrderStatus
{
    Pending = 1,
    Processing = 2,
    Completed = 3,
    Canceled = 4
}