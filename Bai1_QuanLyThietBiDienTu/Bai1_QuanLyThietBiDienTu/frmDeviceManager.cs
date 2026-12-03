using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai1_QuanLyThietBiDienTu
{
    public partial class frmDeviceManager : Form
    {

        private BindingList<Device> deviceList =
            new BindingList<Device>();

        private BindingSource bindingSource =
            new BindingSource();

        private Device selectedDevice = null;


        private void ConfigureDataGridView()
        {
            dgvDevices.AutoGenerateColumns = false;

            dgvDevices.Columns.Clear();

            dgvDevices.AllowUserToAddRows = false;
            dgvDevices.AllowUserToDeleteRows = false;
            dgvDevices.ReadOnly = true;

            dgvDevices.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvDevices.MultiSelect = false;

            dgvDevices.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvDevices.RowHeadersVisible = false;

            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colDeviceId",
                HeaderText = "Mã thiết bị",
                DataPropertyName = "DeviceId",
                FillWeight = 15
            });

            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colDeviceName",
                HeaderText = "Tên thiết bị",
                DataPropertyName = "DeviceName",
                FillWeight = 30
            });

            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colCategory",
                HeaderText = "Loại thiết bị",
                DataPropertyName = "Category",
                FillWeight = 20
            });

            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colPrice",
                HeaderText = "Đơn giá",
                DataPropertyName = "Price",
                FillWeight = 20,
                DefaultCellStyle = new DataGridViewCellStyle()
                {
                    Format = "N0"
                }
            });

            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colQuantity",
                HeaderText = "Số lượng",
                DataPropertyName = "Quantity",
                FillWeight = 15
            });

            bindingSource.DataSource = deviceList;

            dgvDevices.DataSource = bindingSource;
        }


        private void LoadCategories()
        {
            cboCategory.Items.Clear();

            cboCategory.Items.Add("Máy tính");
            cboCategory.Items.Add("Thiết bị mạng");
            cboCategory.Items.Add("Máy in");
            cboCategory.Items.Add("Thiết bị ngoại vi");
            cboCategory.Items.Add("Thiết bị khác");

            cboCategory.SelectedIndex = -1;
        }

        private void LoadSampleData()
        {
            deviceList.Add(new Device(
                "TB001", "Laptop Dell", "Máy tính",
                15000000, 10));

            deviceList.Add(new Device(
                "TB002", "Máy in HP", "Máy in",
                4500000, 5));

            deviceList.Add(new Device(
                "TB003", "Chuột Logitech",
                "Thiết bị ngoại vi", 350000, 20));
        }



        public frmDeviceManager()
        {
            InitializeComponent();

            errorProvider1.ContainerControl = this;

            ConfigureDataGridView();
            LoadCategories();
            LoadSampleData();

            dgvDevices.SelectionChanged +=
                dgvDevices_SelectionChanged;

            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
        }


        private void dgvDevices_SelectionChanged(
            object sender, EventArgs e)
        {
            if (dgvDevices.CurrentRow == null)
                return;

            selectedDevice =
                dgvDevices.CurrentRow.DataBoundItem as Device;

            if (selectedDevice == null)
                return;

            txtDeviceId.Text = selectedDevice.DeviceId;
            txtDeviceName.Text = selectedDevice.DeviceName;

            cboCategory.SelectedItem =
                selectedDevice.Category;

            txtPrice.Text =
                selectedDevice.Price.ToString("0");

            numQuantity.Value =
                selectedDevice.Quantity;

            errorProvider1.Clear();
        }


        private string GenerateDeviceId()
        {
            int maxId = 0;

            foreach (Device device in deviceList)
            {
                if (device.DeviceId.StartsWith("TB"))
                {
                    int number;

                    if (int.TryParse(
                        device.DeviceId.Substring(2),
                        out number))
                    {
                        if (number > maxId)
                            maxId = number;
                    }
                }
            }

            return "TB" + (maxId + 1).ToString("D3");
        }


        private void ClearForm()
        {
            selectedDevice = null;

            dgvDevices.ClearSelection();

            txtDeviceId.Text = GenerateDeviceId();
            txtDeviceName.Clear();

            cboCategory.SelectedIndex = -1;

            txtPrice.Clear();
            numQuantity.Value = 0;

            errorProvider1.Clear();

            txtDeviceName.Focus();
        }


        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }


        private bool ValidateInput()
        {
            bool isValid = true;

            errorProvider1.Clear();

            // Kiểm tra tên thiết bị
            if (string.IsNullOrWhiteSpace(txtDeviceName.Text))
            {
                errorProvider1.SetError(
                    txtDeviceName,
                    "Tên thiết bị không được để trống!");

                isValid = false;
            }

            // Kiểm tra loại thiết bị
            if (cboCategory.SelectedIndex == -1)
            {
                errorProvider1.SetError(
                    cboCategory,
                    "Vui lòng chọn loại thiết bị!");

                isValid = false;
            }

            // Kiểm tra đơn giá
            decimal price;

            if (string.IsNullOrWhiteSpace(txtPrice.Text) ||
                !decimal.TryParse(txtPrice.Text, out price))
            {
                errorProvider1.SetError(
                    txtPrice,
                    "Đơn giá phải là một số hợp lệ!");

                isValid = false;
            }
            else if (price < 0)
            {
                errorProvider1.SetError(
                    txtPrice,
                    "Đơn giá không được nhỏ hơn 0!");

                isValid = false;
            }

            return isValid;
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            decimal price;
            decimal.TryParse(txtPrice.Text, out price);

            Device newDevice = new Device();

            newDevice.DeviceId = GenerateDeviceId();
            newDevice.DeviceName = txtDeviceName.Text.Trim();
            newDevice.Category = cboCategory.SelectedItem.ToString();
            newDevice.Price = price;
            newDevice.Quantity = (int)numQuantity.Value;

            deviceList.Add(newDevice);

            bindingSource.ResetBindings(false);

            MessageBox.Show(
                "Thêm thiết bị thành công!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            ClearForm();
        }


        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedDevice == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn thiết bị cần cập nhật!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (!ValidateInput())
                return;

            decimal price;
            decimal.TryParse(txtPrice.Text, out price);

            selectedDevice.DeviceName = txtDeviceName.Text.Trim();
            selectedDevice.Category = cboCategory.SelectedItem.ToString();
            selectedDevice.Price = price;
            selectedDevice.Quantity = (int)numQuantity.Value;

            bindingSource.ResetCurrentItem();

            MessageBox.Show(
                "Cập nhật thiết bị thành công!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            ClearForm();
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedDevice == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn thiết bị cần xóa!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa thiết bị này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                deviceList.Remove(selectedDevice);

                bindingSource.ResetBindings(false);

                MessageBox.Show(
                    "Xóa thiết bị thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ClearForm();
            }
        }


        private void txtDeviceName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}


