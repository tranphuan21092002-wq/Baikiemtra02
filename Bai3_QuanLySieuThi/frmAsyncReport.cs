using System;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai3_QuanLySieuThi
{
    public class frmAsyncReport : Form
    {
        private Button btnLoadReport;
        private Button btnStartSync;
        private Button btnStopSync;
        private Label lblReport;
        private Label lblSync;
        private TextBox txtLog;

        private CancellationTokenSource syncCts;
        private Task syncTask;

        public frmAsyncReport()
        {
            InitializeReportForm();
        }

        private void InitializeReportForm()
        {
            Text = "Báo cáo thống kê và đồng bộ";
            Size = new Size(900, 600);
            MinimumSize = new Size(750, 450);

            Label title = new Label();
            title.Text = "BÁO CÁO THỐNG KÊ DOANH THU VÀ ĐỒNG BỘ";
            title.Font = new Font("Arial", 15, FontStyle.Bold);
            title.AutoSize = true;
            title.Location = new Point(20, 20);
            Controls.Add(title);

            btnLoadReport = CreateButton("Tải Báo Cáo Doanh Thu", 20, 70, 210);
            btnStartSync = CreateButton("Bắt đầu đồng bộ", 245, 70, 160);
            btnStopSync = CreateButton("Dừng đồng bộ", 420, 70, 140);
            btnStopSync.Enabled = false;

            lblReport = new Label();
            lblReport.Text = "Báo cáo: Chưa tải dữ liệu";
            lblReport.AutoSize = true;
            lblReport.Location = new Point(20, 130);

            lblSync = new Label();
            lblSync.Text = "Đồng bộ: Chưa khởi động";
            lblSync.AutoSize = true;
            lblSync.Location = new Point(20, 165);

            txtLog = new TextBox();
            txtLog.Multiline = true;
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.SetBounds(20, 205, 820, 320);

            Controls.Add(lblReport);
            Controls.Add(lblSync);
            Controls.Add(txtLog);

            btnLoadReport.Click += btnLoadReport_Click;
            btnStartSync.Click += btnStartSync_Click;
            btnStopSync.Click += btnStopSync_Click;
            FormClosing += frmAsyncReport_FormClosing;
        }

        private Button CreateButton(string text, int x, int y, int width)
        {
            Button button = new Button();
            button.Text = text;
            button.SetBounds(x, y, width, 35);
            Controls.Add(button);
            return button;
        }

        // Scenario B: async/await + Task.Run, không khóa UI Thread.
        private async void btnLoadReport_Click(object sender, EventArgs e)
        {
            frmMain main = MdiParent as frmMain;
            btnLoadReport.Enabled = false;

            if (main != null)
                main.SetBusy(true, "Đang tải báo cáo...");

            lblReport.Text = "Đang xử lý dữ liệu...";
            txtLog.AppendText("Bắt đầu tải báo cáo: " +
                DateTime.Now.ToString("HH:mm:ss") + Environment.NewLine);

            try
            {
                long result = await Task.Run(async delegate
                {
                    await Task.Delay(4000);

                    long total = 0;
                    for (int i = 1; i <= 3000000; i++)
                        total += i % 97;

                    return total;
                });

                lblReport.Text = "Tải báo cáo thành công. Kết quả xử lý: " +
                    result.ToString("N0");

                txtLog.AppendText("Đã hoàn thành báo cáo: " +
                    DateTime.Now.ToString("HH:mm:ss") + Environment.NewLine);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải báo cáo: " + ex.Message);
            }
            finally
            {
                if (main != null && !main.IsDisposed)
                    main.SetBusy(false, "Sẵn sàng");

                btnLoadReport.Enabled = true;
            }
        }

        // Scenario C: tác vụ chạy nền, cập nhật Control bằng Invoke.
        private void btnStartSync_Click(object sender, EventArgs e)
        {
            if (syncCts != null)
                return;

            syncCts = new CancellationTokenSource();
            CancellationToken token = syncCts.Token;

            btnStartSync.Enabled = false;
            btnStopSync.Enabled = true;
            lblSync.Text = "Đồng bộ: Đang chạy...";

            syncTask = Task.Run(async delegate
            {
                int count = 0;
                while (true)
                {
                    await Task.Delay(2000, token);
                    token.ThrowIfCancellationRequested();

                    count++;
                    string message = "Đã đồng bộ lần " + count +
                        " lúc " + DateTime.Now.ToString("HH:mm:ss");

                    UpdateUIThreadSafe(message);
                }
            }, token);

            syncTask.ContinueWith(t =>
            {
                // Task kết thúc do hủy là hoạt động bình thường.
                if (t.IsFaulted && t.Exception != null)
                    System.Diagnostics.Debug.WriteLine(t.Exception);
            }, TaskScheduler.Default);
        }

        private void UpdateUIThreadSafe(string message)
        {
            if (IsDisposed || Disposing)
                return;

            if (InvokeRequired)
            {
                try
                {
                    BeginInvoke(new Action<string>(UpdateUIThreadSafe), message);
                }
                catch (ObjectDisposedException)
                {
                    // Form đã bị hủy.
                }
                catch (InvalidOperationException)
                {
                    // Form đang đóng, bỏ qua cập nhật.
                }
            }
            else
            {
                lblSync.Text = message;
                txtLog.AppendText(message + Environment.NewLine);
            }
        }

        private async void btnStopSync_Click(object sender, EventArgs e)
        {
            await StopSyncAsync();
        }

        private async Task StopSyncAsync()
        {
            if (syncCts == null)
                return;

            CancellationTokenSource oldCts = syncCts;
            Task oldTask = syncTask;

            syncCts = null;
            syncTask = null;
            oldCts.Cancel();

            try
            {
                if (oldTask != null)
                    await oldTask;
            }
            catch (OperationCanceledException)
            {
                // Đã dừng đồng bộ theo yêu cầu.
            }
            finally
            {
                oldCts.Dispose();
            }

            if (!IsDisposed)
            {
                btnStartSync.Enabled = true;
                btnStopSync.Enabled = false;
                lblSync.Text = "Đồng bộ: Đã dừng";
                txtLog.AppendText("Đã dừng tiến trình đồng bộ." +
                    Environment.NewLine);
            }
        }

        private void frmAsyncReport_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (syncCts != null)
            {
                syncCts.Cancel();
                // Không Dispose tại đây vì tác vụ nền vẫn có thể đang dùng token.
            }
        }
    }
}
