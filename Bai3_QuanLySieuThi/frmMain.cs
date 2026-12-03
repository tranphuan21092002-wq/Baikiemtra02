using System;
using System.Windows.Forms;

namespace Bai3_QuanLySieuThi
{
    public class frmMain : Form
    {
        private MenuStrip menuStrip;
        private ToolStrip toolStrip;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblUser;
        private ToolStripStatusLabel lblStatus;
        private ToolStripProgressBar progressBar;

        public frmMain()
        {
            InitializeMainForm();
        }

        private void InitializeMainForm()
        {
            Text = "HỆ THỐNG MDI QUẢN LÝ SIÊU THỊ";
            WindowState = FormWindowState.Maximized;
            IsMdiContainer = true;
            StartPosition = FormStartPosition.CenterScreen;

            menuStrip = new MenuStrip();

            ToolStripMenuItem mnuSystem = new ToolStripMenuItem("Hệ thống");
            ToolStripMenuItem mnuLogout = new ToolStripMenuItem("Đăng xuất");
            ToolStripMenuItem mnuExit = new ToolStripMenuItem("Thoát");
            mnuSystem.DropDownItems.AddRange(new ToolStripItem[] { mnuLogout, mnuExit });

            ToolStripMenuItem mnuCategory = new ToolStripMenuItem("Danh mục");
            ToolStripMenuItem mnuProducts = new ToolStripMenuItem("Quản lý sản phẩm");
            ToolStripMenuItem mnuImportExport = new ToolStripMenuItem("Quản lý nhập xuất");
            mnuCategory.DropDownItems.AddRange(new ToolStripItem[] { mnuProducts, mnuImportExport });

            ToolStripMenuItem mnuReport = new ToolStripMenuItem("Báo cáo");
            ToolStripMenuItem mnuRevenue = new ToolStripMenuItem("Thống kê doanh thu");
            mnuReport.DropDownItems.Add(mnuRevenue);

            ToolStripMenuItem mnuWindow = new ToolStripMenuItem("Cửa sổ");
            ToolStripMenuItem mnuCascade = new ToolStripMenuItem("Cascade");
            ToolStripMenuItem mnuHorizontal = new ToolStripMenuItem("Tile Horizontal");
            ToolStripMenuItem mnuVertical = new ToolStripMenuItem("Tile Vertical");
            mnuWindow.DropDownItems.AddRange(new ToolStripItem[] {
                mnuCascade, mnuHorizontal, mnuVertical
            });

            menuStrip.Items.AddRange(new ToolStripItem[] {
                mnuSystem, mnuCategory, mnuReport, mnuWindow
            });
            MainMenuStrip = menuStrip;
            Controls.Add(menuStrip);

            toolStrip = new ToolStrip();
            ToolStripButton btnProducts = new ToolStripButton("Sản phẩm");
            ToolStripButton btnReport = new ToolStripButton("Báo cáo");
            btnProducts.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnReport.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStrip.Items.AddRange(new ToolStripItem[] { btnProducts, btnReport });
            toolStrip.Dock = DockStyle.Top;
            Controls.Add(toolStrip);

            statusStrip = new StatusStrip();
            lblUser = new ToolStripStatusLabel("Người dùng: Admin");
            lblStatus = new ToolStripStatusLabel("Trạng thái: Sẵn sàng");
            progressBar = new ToolStripProgressBar();
            progressBar.Visible = false;
            progressBar.Style = ProgressBarStyle.Marquee;
            progressBar.MarqueeAnimationSpeed = 30;
            progressBar.Width = 160;
            statusStrip.Items.Add(lblUser);
            statusStrip.Items.Add(new ToolStripStatusLabel(" | "));
            statusStrip.Items.Add(lblStatus);
            statusStrip.Items.Add(progressBar);
            Controls.Add(statusStrip);

            mnuProducts.Click += delegate { OpenChild<frmProductCatalog>(); };
            mnuImportExport.Click += delegate { OpenChild<frmProductCatalog>(); };
            btnProducts.Click += delegate { OpenChild<frmProductCatalog>(); };
            mnuRevenue.Click += delegate { OpenChild<frmAsyncReport>(); };
            btnReport.Click += delegate { OpenChild<frmAsyncReport>(); };

            mnuCascade.Click += delegate { LayoutMdi(MdiLayout.Cascade); };
            mnuHorizontal.Click += delegate { LayoutMdi(MdiLayout.TileHorizontal); };
            mnuVertical.Click += delegate { LayoutMdi(MdiLayout.TileVertical); };

            mnuExit.Click += delegate { Close(); };
            mnuLogout.Click += delegate
            {
                MessageBox.Show("Chức năng đăng xuất được mô phỏng trong bài thực hành.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
        }

        private void OpenChild<T>() where T : Form, new()
        {
            foreach (Form child in MdiChildren)
            {
                if (child is T)
                {
                    child.Activate();
                    if (child.WindowState == FormWindowState.Minimized)
                        child.WindowState = FormWindowState.Normal;
                    return;
                }
            }

            T form = new T();
            form.MdiParent = this;
            form.Show();
        }

        public void SetBusy(bool busy, string message)
        {
            if (IsDisposed) return;
            lblStatus.Text = "Trạng thái: " + message;
            progressBar.Visible = busy;
        }
    }
}
