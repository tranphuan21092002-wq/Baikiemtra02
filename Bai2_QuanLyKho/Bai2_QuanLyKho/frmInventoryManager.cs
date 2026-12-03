using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai2_QuanLyKho
{
    public partial class frmInventoryManager : Form
    {

        private void tsbOpen_Click(object sender, EventArgs e)
        {
            OpenDataFile();
        }

        private void tsbSave_Click(object sender, EventArgs e)
        {
            SaveReport();
        }

        private void tsbImport_Click(object sender, EventArgs e)
        {
            ImportCSV();
        }

        private void tsbExport_Click(object sender, EventArgs e)
        {
            ExportCSV();
        }

        private void tsbAdd_Click(object sender, EventArgs e)
        {
            btnAdd_Click(sender, e);
        }

        private void tsbDelete_Click(object sender, EventArgs e)
        {
            btnDelete_Click(sender, e);
        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmInventoryManager_FormClosing(
            object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát chương trình không?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void UpdateStatus()
        {
            int totalQuantity = 0;
            decimal totalValue = 0;

            foreach (Product product in productList)
            {
                totalQuantity += product.Quantity;
                totalValue += product.Price * product.Quantity;
            }

            lblTotalQuantity.Text = "Tổng số lượng: " + totalQuantity;
            lblTotalValue.Text = "Tổng giá trị kho: " + totalValue.ToString("N0") + " VNĐ";
        }

        private void timerClock_Tick(object sender, EventArgs e)
        {
            lblClock.Text = "Thời gian: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        private void mnuSaveReport_Click(object sender, EventArgs e)
        {
            SaveReport();
        }

        private void SaveReport()
        {
            SaveFileDialog dialog = new SaveFileDialog();

            dialog.Title = "Lưu báo cáo tổng hợp";
            dialog.Filter = "Text Files (*.txt)|*.txt";
            dialog.FileName = "BaoCaoKho.txt";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    int totalQuantity = 0;
                    decimal totalValue = 0;

                    using (StreamWriter writer = new StreamWriter(
                        dialog.FileName, false, System.Text.Encoding.UTF8))
                    {
                        writer.WriteLine("BAO CAO TONG HOP KHO HANG");
                        writer.WriteLine("Thoi gian: " + DateTime.Now);
                        writer.WriteLine("----------------------------------");

                        writer.WriteLine("Tong so san pham: " + productList.Count);

                        foreach (Product product in productList)
                        {
                            totalQuantity += product.Quantity;
                            totalValue += product.Price * product.Quantity;
                        }

                        writer.WriteLine("Tong so luong: " + totalQuantity);
                        writer.WriteLine("Tong gia tri kho: " + totalValue.ToString("N0") + " VND");

                        writer.WriteLine();
                        writer.WriteLine("CHI TIET SAN PHAM");
                        writer.WriteLine("----------------------------------");

                        foreach (Product product in productList)
                        {
                            writer.WriteLine("Ma SP: " + product.ProductId);
                            writer.WriteLine("Ten SP: " + product.ProductName);
                            writer.WriteLine("Danh muc: " + product.Category);
                            writer.WriteLine("Don gia: " + product.Price.ToString("N0"));
                            writer.WriteLine("So luong: " + product.Quantity);
                            writer.WriteLine("Duong dan anh: " + product.ImagePath);
                            writer.WriteLine("----------------------------------");
                        }
                    }

                    MessageBox.Show(
                        "Lưu báo cáo thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi lưu báo cáo: " + ex.Message);
                }
            }
        }

        private void mnuOpenFile_Click(object sender, EventArgs e)
        {
            OpenDataFile();
        }
        private void OpenDataFile()
        {
            OpenFileDialog dialog = new OpenFileDialog();

            dialog.Title = "Mở file dữ liệu";
            dialog.Filter = "CSV Files (*.csv)|*.csv|Text Files (*.txt)|*.txt|All Files (*.*)|*.*";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    System.Diagnostics.Process.Start(dialog.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể mở file: " + ex.Message);
                }
            }
        }

        private void ImportCSV()
        {
            OpenFileDialog dialog = new OpenFileDialog();

            dialog.Title = "Chọn file CSV cần nhập";
            dialog.Filter = "CSV Files (*.csv)|*.csv";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string[] lines = File.ReadAllLines(
                        dialog.FileName,
                        System.Text.Encoding.UTF8
                    );

                    if (lines.Length <= 1)
                    {
                        MessageBox.Show("File CSV không có dữ liệu!");
                        return;
                    }

                    productList.Clear();

                    for (int i = 1; i < lines.Length; i++)
                    {
                        string[] data = lines[i].Split(',');

                        if (data.Length < 6)
                            continue;

                        decimal price;
                        int quantity;

                        if (!decimal.TryParse(
                            data[3],
                            NumberStyles.Any,
                            CultureInfo.InvariantCulture,
                            out price))
                            continue;

                        if (!int.TryParse(data[4], out quantity))
                            continue;

                        Product product = new Product(
                            data[0],
                            data[1],
                            data[2],
                            price,
                            quantity,
                            data[5]
                        );

                        productList.Add(product);
                    }

                    UpdateStatus();

                    MessageBox.Show(
                        "Nhập dữ liệu CSV thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi đọc file: " + ex.Message);
                }
            }
        }

        private void mnuExportCSV_Click(object sender, EventArgs e)
        {
            ExportCSV();
        }

        private void ExportCSV()
        {
            SaveFileDialog dialog = new SaveFileDialog();

            dialog.Title = "Xuất danh sách sản phẩm";
            dialog.Filter = "CSV Files (*.csv)|*.csv";
            dialog.FileName = "DanhSachSanPham.csv";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter writer = new StreamWriter(
                    dialog.FileName, false, System.Text.Encoding.UTF8))
                {
                    writer.WriteLine("ProductId,ProductName,Category,Price,Quantity,ImagePath");

                    foreach (Product product in productList)
                    {
                        string line =
                            product.ProductId + "," +
                            product.ProductName + "," +
                            product.Category + "," +
                            product.Price.ToString(CultureInfo.InvariantCulture) + "," +
                            product.Quantity + "," +
                            product.ImagePath;

                        writer.WriteLine(line);
                    }
                }

                MessageBox.Show(
                    "Xuất file CSV thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void ClearForm()
        {
            txtProductId.Clear();
            txtProductName.Clear();
            txtPrice.Clear();

            cboCategory.SelectedIndex = -1;
            numQuantity.Value = 0;

            selectedProduct = null;
            selectedImagePath = "";

            if (picProductImage.Image != null)
            {
                Image oldImage = picProductImage.Image;
                picProductImage.Image = null;
                oldImage.Dispose();
            }

            errorProvider1.Clear();
            dgvProducts.ClearSelection();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedProduct == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa sản phẩm này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                productList.Remove(selectedProduct);

                selectedProduct = null;

                UpdateStatus();

                MessageBox.Show("Xóa sản phẩm thành công!");
            }
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedProduct == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần sửa!");
                return;
            }

            if (!ValidateInput())
                return;

            decimal price = decimal.Parse(txtPrice.Text.Trim());

            selectedProduct.ProductName = txtProductName.Text.Trim();
            selectedProduct.Category = cboCategory.Text;
            selectedProduct.Price = price;
            selectedProduct.Quantity = (int)numQuantity.Value;
            selectedProduct.ImagePath = selectedImagePath;

            bindingSource.ResetCurrentItem();

            UpdateStatus();

            MessageBox.Show("Cập nhật sản phẩm thành công!");
        }
        private void dgvProducts_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null)
                return;

            if (dgvProducts.CurrentRow.DataBoundItem == null)
                return;

            selectedProduct = dgvProducts.CurrentRow.DataBoundItem as Product;

            if (selectedProduct == null)
                return;

            txtProductId.Text = selectedProduct.ProductId;
            txtProductName.Text = selectedProduct.ProductName;
            cboCategory.Text = selectedProduct.Category;
            txtPrice.Text = selectedProduct.Price.ToString();
            numQuantity.Value = selectedProduct.Quantity;

            selectedImagePath = selectedProduct.ImagePath;

            if (!string.IsNullOrEmpty(selectedImagePath) &&
                File.Exists(selectedImagePath))
            {
                using (Image oldImage = picProductImage.Image)
                {
                    picProductImage.Image = null;
                }

                picProductImage.Image = Image.FromFile(selectedImagePath);
            }
            else
            {
                picProductImage.Image = null;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            foreach (Product product in productList)
            {
                if (product.ProductId.Equals(txtProductId.Text.Trim(),
                    StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Mã sản phẩm đã tồn tại!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtProductId.Focus();
                    return;
                }
            }

            decimal price = decimal.Parse(txtPrice.Text.Trim());

            Product newProduct = new Product(
                txtProductId.Text.Trim(),
                txtProductName.Text.Trim(),
                cboCategory.Text,
                price,
                (int)numQuantity.Value,
                selectedImagePath
            );

            productList.Add(newProduct);

            UpdateStatus();

            MessageBox.Show("Thêm sản phẩm thành công!",
                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        private bool ValidateInput()
        {
            errorProvider1.Clear();

            if (string.IsNullOrWhiteSpace(txtProductId.Text))
            {
                errorProvider1.SetError(txtProductId, "Vui lòng nhập mã sản phẩm!");
                txtProductId.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                errorProvider1.SetError(txtProductName, "Vui lòng nhập tên sản phẩm!");
                txtProductName.Focus();
                return false;
            }

            if (cboCategory.SelectedIndex == -1)
            {
                errorProvider1.SetError(cboCategory, "Vui lòng chọn danh mục!");
                cboCategory.Focus();
                return false;
            }

            decimal price;
            if (!decimal.TryParse(txtPrice.Text.Trim(), out price) || price <= 0)
            {
                errorProvider1.SetError(txtPrice, "Giá sản phẩm phải lớn hơn 0!");
                txtPrice.Focus();
                return false;
            }

            return true;
        }
        private void LoadSampleData()
        {
            productList.Add(new Product(
                "SP001", "Laptop Dell",
                "Máy tính", 15000000, 10, ""));

            productList.Add(new Product(
                "SP002", "Máy in HP",
                "Máy in", 4500000, 5, ""));

            productList.Add(new Product(
                "SP003", "Chuột Logitech",
                "Thiết bị ngoại vi", 350000, 20, ""));
        }

        private void LoadCategories()
        {
            cboCategory.Items.Clear();

            cboCategory.Items.Add("Máy tính");
            cboCategory.Items.Add("Thiết bị mạng");
            cboCategory.Items.Add("Máy in");
            cboCategory.Items.Add("Thiết bị ngoại vi");
            cboCategory.Items.Add("Thiết bị văn phòng");
            cboCategory.Items.Add("Khác");

            cboCategory.SelectedIndex = -1;
        }


        private void ConfigureDataGridView()
        {
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.Columns.Clear();

            dgvProducts.ReadOnly = true;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;

            dgvProducts.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvProducts.MultiSelect = false;

            dgvProducts.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvProducts.RowHeadersVisible = false;

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn()
            {
                HeaderText = "Mã sản phẩm",
                DataPropertyName = "ProductId",
                FillWeight = 15
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn()
            {
                HeaderText = "Tên sản phẩm",
                DataPropertyName = "ProductName",
                FillWeight = 25
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn()
            {
                HeaderText = "Danh mục",
                DataPropertyName = "Category",
                FillWeight = 20
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn()
            {
                HeaderText = "Đơn giá",
                DataPropertyName = "Price",
                FillWeight = 20,
                DefaultCellStyle = new DataGridViewCellStyle()
                {
                    Format = "N0"
                }
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn()
            {
                HeaderText = "Số lượng",
                DataPropertyName = "Quantity",
                FillWeight = 10
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn()
            {
                HeaderText = "Ảnh",
                DataPropertyName = "ImagePath",
                FillWeight = 20
            });

            bindingSource.DataSource = productList;
            dgvProducts.DataSource = bindingSource;
        }


        private BindingList<Product> productList =
            new BindingList<Product>();

        private BindingSource bindingSource =
            new BindingSource();

        private Product selectedProduct = null;

        private string selectedImagePath = "";

        public frmInventoryManager()
        {
            InitializeComponent();

            ConfigureDataGridView();
            LoadCategories();
            LoadSampleData();
            UpdateStatus();

            errorProvider1.ContainerControl = this;
            btnChooseImage.Click += btnChooseImage_Click;
            btnAdd.Click += btnAdd_Click;

            dgvProducts.SelectionChanged += dgvProducts_SelectionChanged;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;

            btnClear.Click += btnClear_Click;
            mnuExportCSV.Click += mnuExportCSV_Click;
            mnuImportCSV.Click += mnuImportCSV_Click;

            mnuOpenFile.Click += mnuOpenFile_Click;
            mnuSaveReport.Click += mnuSaveReport_Click;

            timerClock.Tick += timerClock_Tick;
            timerClock.Start();

            mnuExit.Click += mnuExit_Click;
            this.FormClosing += frmInventoryManager_FormClosing;

            tsbOpen.Click += tsbOpen_Click;
            tsbSave.Click += tsbSave_Click;
            tsbImport.Click += tsbImport_Click;
            tsbExport.Click += tsbExport_Click;
            tsbAdd.Click += tsbAdd_Click;
            tsbDelete.Click += tsbDelete_Click;
        }

        private void openFileToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void exportCSVToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void mnuImportCSV_Click(object sender, EventArgs e)
        {
            ImportCSV();
        }
        private void btnChooseImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();

            dialog.Title = "Chọn ảnh sản phẩm";
            dialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            dialog.Multiselect = false;

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                selectedImagePath = dialog.FileName;

                picProductImage.Image = Image.FromFile(selectedImagePath);
                picProductImage.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

    }
}
