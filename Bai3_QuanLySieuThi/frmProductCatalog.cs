using System;
using System.Drawing;
using System.Windows.Forms;

namespace Bai3_QuanLySieuThi
{
    public class frmProductCatalog : Form
    {
        private TextBox txtId;
        private TextBox txtName;
        private TextBox txtPrice;
        private ComboBox cboCategory;
        private NumericUpDown numQuantity;
        private DataGridView dgvProducts;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Product selectedProduct;

        public frmProductCatalog()
        {
            InitializeProductForm();
            LoadProducts();
        }

        private void InitializeProductForm()
        {
            Text = "Quản lý sản phẩm";
            Size = new Size(1000, 620);
            MinimumSize = new Size(850, 500);
            StartPosition = FormStartPosition.CenterParent;

            GroupBox grpInput = new GroupBox();
            grpInput.Text = "Thông tin sản phẩm";
            grpInput.SetBounds(15, 15, 950, 190);
            Controls.Add(grpInput);

            AddLabel(grpInput, "Mã sản phẩm:", 20, 32);
            txtId = AddTextBox(grpInput, 125, 28, 180);
            AddLabel(grpInput, "Tên sản phẩm:", 350, 32);
            txtName = AddTextBox(grpInput, 465, 28, 250);

            AddLabel(grpInput, "Danh mục:", 20, 78);
            cboCategory = new ComboBox();
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.Items.AddRange(new object[] {
                "Máy tính", "Máy in", "Thiết bị ngoại vi", "Thiết bị văn phòng", "Khác"
            });
            cboCategory.SetBounds(125, 74, 180, 28);
            grpInput.Controls.Add(cboCategory);

            AddLabel(grpInput, "Đơn giá:", 350, 78);
            txtPrice = AddTextBox(grpInput, 465, 74, 180);

            AddLabel(grpInput, "Số lượng:", 20, 124);
            numQuantity = new NumericUpDown();
            numQuantity.Minimum = 0;
            numQuantity.Maximum = 1000000;
            numQuantity.SetBounds(125, 120, 180, 28);
            grpInput.Controls.Add(numQuantity);

            btnAdd = AddButton(grpInput, "Thêm", 350, 120);
            btnUpdate = AddButton(grpInput, "Cập nhật", 445, 120);
            btnDelete = AddButton(grpInput, "Xóa", 555, 120);
            btnClear = AddButton(grpInput, "Làm mới", 650, 120);

            GroupBox grpList = new GroupBox();
            grpList.Text = "Danh sách sản phẩm";
            grpList.SetBounds(15, 215, 950, 350);
            Controls.Add(grpList);

            dgvProducts = new DataGridView();
            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.ReadOnly = true;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.MultiSelect = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.RowHeadersVisible = false;
            grpList.Controls.Add(dgvProducts);

            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            dgvProducts.SelectionChanged += dgvProducts_SelectionChanged;
        }

        private void LoadProducts()
        {
            dgvProducts.DataSource = ProductRepository.Products;
            if (dgvProducts.Columns["Price"] != null)
                dgvProducts.Columns["Price"].DefaultCellStyle.Format = "N0";
        }

        private void AddLabel(Control parent, string text, int x, int y)
        {
            Label label = new Label();
            label.Text = text;
            label.AutoSize = true;
            label.Location = new Point(x, y + 5);
            parent.Controls.Add(label);
        }

        private TextBox AddTextBox(Control parent, int x, int y, int width)
        {
            TextBox box = new TextBox();
            box.SetBounds(x, y, width, 25);
            parent.Controls.Add(box);
            return box;
        }

        private Button AddButton(Control parent, string text, int x, int y)
        {
            Button button = new Button();
            button.Text = text;
            button.SetBounds(x, y, 85, 30);
            parent.Controls.Add(button);
            return button;
        }

        private bool ValidateInput()
        {
            decimal price;
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Vui lòng nhập mã sản phẩm.");
                txtId.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên sản phẩm.");
                txtName.Focus();
                return false;
            }
            if (cboCategory.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn danh mục.");
                cboCategory.Focus();
                return false;
            }
            if (!decimal.TryParse(txtPrice.Text.Trim(), out price) || price <= 0)
            {
                MessageBox.Show("Đơn giá phải lớn hơn 0.");
                txtPrice.Focus();
                return false;
            }
            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            foreach (Product p in ProductRepository.Products)
            {
                if (string.Equals(p.ProductId, txtId.Text.Trim(),
                    StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Mã sản phẩm đã tồn tại.");
                    return;
                }
            }

            ProductRepository.Products.Add(new Product(
                txtId.Text.Trim(), txtName.Text.Trim(), cboCategory.Text,
                decimal.Parse(txtPrice.Text.Trim()), (int)numQuantity.Value));

            ClearForm();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedProduct == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần cập nhật.");
                return;
            }
            if (!ValidateInput()) return;

            selectedProduct.ProductName = txtName.Text.Trim();
            selectedProduct.Category = cboCategory.Text;
            selectedProduct.Price = decimal.Parse(txtPrice.Text.Trim());
            selectedProduct.Quantity = (int)numQuantity.Value;
            dgvProducts.Refresh();
            ClearForm();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedProduct == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa sản phẩm này?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                ProductRepository.Products.Remove(selectedProduct);
                ClearForm();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            txtId.Clear();
            txtName.Clear();
            txtPrice.Clear();
            cboCategory.SelectedIndex = -1;
            numQuantity.Value = 0;
            selectedProduct = null;
            dgvProducts.ClearSelection();
            txtId.Focus();
        }

        private void dgvProducts_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null ||
                dgvProducts.CurrentRow.DataBoundItem == null)
                return;

            selectedProduct = dgvProducts.CurrentRow.DataBoundItem as Product;
            if (selectedProduct == null) return;

            txtId.Text = selectedProduct.ProductId;
            txtName.Text = selectedProduct.ProductName;
            cboCategory.Text = selectedProduct.Category;
            txtPrice.Text = selectedProduct.Price.ToString();
            numQuantity.Value = Math.Max(numQuantity.Minimum,
                Math.Min(numQuantity.Maximum, selectedProduct.Quantity));
        }
    }
}
