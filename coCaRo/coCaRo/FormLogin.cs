using System;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Windows.Forms;

namespace coCaRo
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
            // Ẩn các panel con lúc đầu
            pnlOffline.Visible = false;
            pnlLAN.Visible = false;
            pnlCreate.Visible = false;
            pnlJoin.Visible = false;
        }

        // --- XỬ LÝ NÚT CHỌN CHẾ ĐỘ ---
        private void btnOffline_Click(object sender, EventArgs e)
        {
            // 1. Hiện panel tương ứng
            pnlOffline.Visible = true;
            pnlLAN.Visible = false;

            // 2. ẨN 2 NÚT MENU ĐI 
            btnOffline.Visible = false;
            btnLAN.Visible = false;
        }

        private void btnLAN_Click(object sender, EventArgs e)
        {
            // 1. Hiện panel tương ứng
            pnlOffline.Visible = false;
            pnlLAN.Visible = true;
            pnlCreate.Visible = false;
            pnlJoin.Visible = false;

            // 2. ẨN 2 NÚT MENU ĐI
            btnOffline.Visible = false;
            btnLAN.Visible = false;
        }

        // --- XỬ LÝ CHẾ ĐỘ 1 MÁY (OFFLINE) ---
        private void btnStartOffline_Click(object sender, EventArgs e)
        {
            string p1 = string.IsNullOrEmpty(txbPlayer1.Text) ? "Player 1" : txbPlayer1.Text;
            string p2 = string.IsNullOrEmpty(txbPlayer2.Text) ? "Player 2" : txbPlayer2.Text;

            // Mở Form1 ở chế độ Offline
            Form1 frm = new Form1(false, null, p1, p2, false);
            this.Hide();
            frm.ShowDialog();
            this.Show();
        }

        // --- XỬ LÝ CHẾ ĐỘ 2 MÁY (LAN) ---

        // 1. Tạo phòng
        private void btnCreateRoom_Click(object sender, EventArgs e)
        {
            // Hiện panel tạo phòng
            pnlCreate.Visible = true;

            // Ẩn các panel không liên quan
            pnlJoin.Visible = false;

            // QUAN TRỌNG: Ẩn luôn cái menu cha (pnlLAN) đi để không bị Tab nhầm
            pnlLAN.Visible = false; 

            // Logic lấy IP giữ nguyên...
            string localIP = GetLocalIPv4();
            string roomID = localIP.Substring(localIP.LastIndexOf('.') + 1);
            lblRoomID.Text = "Mã phòng của bạn: " + roomID;
        }

        private void btnStartServer_Click(object sender, EventArgs e)
        {
            // Lấy tên từ ô nhập của Host, nếu rỗng thì đặt là "Chủ phòng"
            string hostName = string.IsNullOrEmpty(txbNameHost.Text) ? "Chủ phòng" : txbNameHost.Text;

            // Player 1 là Host (tên vừa nhập), Player 2 tạm để là "..."
            Form1 frm = new Form1(true, null, hostName, "Đang chờ...", true);

            this.Hide();
            frm.ShowDialog();
            this.Show();
        }

        // 2. Vào phòng
        private void btnJoinRoom_Click(object sender, EventArgs e)
        {
            pnlCreate.Visible = false;

            // Hiện panel vào phòng
            pnlJoin.Visible = true;

            // QUAN TRỌNG: Ẩn luôn cái menu cha (pnlLAN) đi
            pnlLAN.Visible = false; 
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            // 1. Reset trạng thái cũ
            lblError.Visible = false;

            if (string.IsNullOrEmpty(txbRoomID.Text))
            {
                MessageBox.Show("Vui lòng nhập ID phòng!");
                return;
            }

            try
            {
                string localIP = GetLocalIPv4();
                string prefixIP = localIP.Substring(0, localIP.LastIndexOf('.') + 1);
                string targetIP = prefixIP + txbRoomID.Text;
                string clientName = string.IsNullOrEmpty(txbNameClient.Text) ? "Khách" : txbNameClient.Text;

                // Tạo Form1
                Form1 frm = new Form1(true, targetIP, "Chủ phòng", clientName, false);

                this.Hide();

                // Mở Form1 và chờ nó đóng lại
                frm.ShowDialog();

                this.Show(); // Hiện lại FormLogin

                // Kiểm tra xem nãy Form1 có kết nối được không?
                if (frm.isConnected == false)
                {
                    // Nếu thất bại -> Hiện chữ màu đỏ
                    lblError.Visible = true;
                    lblError.Text = "ID phòng sai hoặc chưa tạo!";
                }
                else
                {
                    // Nếu thành công (Tức là người chơi đã chơi xong và thoát ra)
                    // Thì không cần hiện lỗi, chỉ cần hiện lại menu là đủ.
                    lblError.Visible = false;
                }
            }
            catch
            {
                // Lỗi định dạng ID
                lblError.Visible = true;
                lblError.Text = "ID phòng không hợp lệ!";
            }
        }

        // Hàm lấy IP (Copy từ SocketManager hoặc viết lại đơn giản)
        public string GetLocalIPv4()
        {
            string output = "";
            foreach (IPAddress ip in Dns.GetHostEntry(Dns.GetHostName()).AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    output = ip.ToString();
                    // Ưu tiên mạng Wifi/LAN thường bắt đầu bằng 192
                    if (output.StartsWith("192.")) return output;
                }
            }
            return output; // Fallback
        }

        private void btnBackOffline_Click(object sender, EventArgs e)
        {
            // 1. Ẩn cái panel hiện tại đi
            pnlOffline.Visible = false;

            // 2. QUAN TRỌNG: Lệnh này giúp 2 nút hiện lại này
            btnOffline.Visible = true;
            btnLAN.Visible = true;
        }

        private void btnBackLAN_Click(object sender, EventArgs e)
        {
            // 1. Ẩn cái panel hiện tại đi
            pnlLAN.Visible = false;
            // Ẩn luôn mấy cái con con cho chắc
            pnlCreate.Visible = false;
            pnlJoin.Visible = false;

            // 2. QUAN TRỌNG: Lệnh này giúp 2 nút hiện lại này
            btnOffline.Visible = true;
            btnLAN.Visible = true;
        }
        private void btnBackFromCreate_Click(object sender, EventArgs e)
        {
            // 1. Ẩn panel hiện tại
            pnlCreate.Visible = false;

            // 2. HIỆN LẠI MENU LAN (Để người dùng chọn lại Tạo hoặc Vào)
            pnlLAN.Visible = true; // <--- QUAN TRỌNG
        }

        // 2. Nút thoát ở giao diện VÀO PHÒNG
        private void btnBackFromJoin_Click(object sender, EventArgs e)
        {
            // 1. Ẩn panel hiện tại
            pnlJoin.Visible = false;

            // 2. HIỆN LẠI MENU LAN
            pnlLAN.Visible = true;

            txbRoomID.Text = "";
        }
    }
}