using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace coCaRo
{
    public partial class Form1 : Form
    {
        private Form waitForm;
        public bool isConnected = false;
        public bool isGameOver = false;
        bool isListening = true;
        bool isLANMode = false;   
        private List<Player> player;
        private int currentPlayer;
        private List<List<Button>> matrix;
        SocketManager socket;


        private event EventHandler<buttonClickEvent> playerMarked;
        public event EventHandler<buttonClickEvent> PlayerMarked
        {
            add
            {
                playerMarked += value;
            }
            remove
            {
                playerMarked -= value;
            }
        }

        private event EventHandler endedGame;
        public event EventHandler EndedGame
        {
            add
            {
                endedGame += value;
            }
            remove
            {
                endedGame -= value;
            }
        }

        private Stack<PlayInfo> playTimeLine;

        public Stack<PlayInfo> PlayTimeLine { get => playTimeLine; set => playTimeLine = value; }

        private bool _isServer;
        private string _targetIP;

        public Form1(bool isLAN, string ip, string name1, string name2, bool isServer)
        {
            InitializeComponent();

            // Lưu lại thông tin nhận được
            this._targetIP = ip;
            this._isServer = isServer;
            this.isLANMode = isLAN; // Cập nhật biến isLANMode có sẵn của bạn

            // Cài đặt tên người chơi nhận từ FormLogin
            // Lưu ý: Đảm bảo đường dẫn ảnh (Image.FromFile) là chính xác trên máy bạn
            this.player = new List<Player>()
    {
        new Player(name1, Image.FromFile(Application.StartupPath + "\\Resources\\Xcaroxanh.png")),
        new Player(name2, Image.FromFile(Application.StartupPath + "\\Resources\\Ocarodo.png"))
    };

            // Cài đặt Socket
            socket = new SocketManager();

            // Cài đặt thanh thời gian (Code cũ của bạn)
            prcbCoolDown.Step = Cons.COOL_DOWN_STEP;
            prcbCoolDown.Maximum = Cons.COOL_DOWN_TIME;
            prcbCoolDown.Value = 0;
            tmCoolDown.Interval = Cons.COOL_DOWN_INTERVAL;

            // Đăng ký sự kiện
            this.EndedGame += Form1_EndedGame;
            this.PlayerMarked += Form1_PlayerMarked;

            // Bắt đầu game
            NewGame();
        }

        // --- THÊM 2 HÀM XỬ LÝ SỰ KIỆN Ở ĐÂY ---

        // 1. Xử lý khi kết thúc game
        private void Form1_EndedGame(object sender, EventArgs e)
        {
            EndGame();

        }

        // 2. Xử lý khi người chơi vừa đánh xong 1 nước
        // Trong Form1.cs
        private void Form1_PlayerMarked(object sender, buttonClickEvent e)
        {
            // Dừng timer để reset thời gian đã
            tmCoolDown.Stop();
            prcbCoolDown.Value = 0;

            if (isLANMode)
            {
                // === TRƯỜNG HỢP CHƠI ONLINE (LAN) ===
                // Đánh xong thì KHÓA bàn cờ và DỪNG timer để chờ đối thủ
                pnlChessBoard.Enabled = false;
                socket.Send(new SocketData((int)SocketCommand.SEND_POINT, "", e.ClickedPoint));
            }
            else
            {
                // === TRƯỜNG HỢP CHƠI OFFLINE (1 MÁY) ===
                // Đánh xong thì MỞ bàn cờ và CHẠY timer ngay cho người kia đánh
                pnlChessBoard.Enabled = true;
                tmCoolDown.Start();
            }

            // Sau khi đánh xong 1 nước thì tạm khóa Undo
            undoToolStripMenuItem.Enabled = false;
        }

        void EndingGame()
        {
            tmCoolDown.Stop(); // khi game kết thúc thì cũng phải tắt thanh timecooldown
            pnlChessBoard.Enabled = false; // không cho ng chơi đánh
            undoToolStripMenuItem.Enabled = false; // đóng Undo
            //MessageBox.Show("Kết thúc");
        }
        void EndGame()
        {
            isGameOver = true;
            // 1. Dừng mọi thứ quan trọng NGAY ĐẦU HÀM
            tmCoolDown.Stop();             // Dừng đồng hồ ngay lập tức
            pnlChessBoard.Enabled = false; // Khóa bàn cờ ngay lập tức
            undoToolStripMenuItem.Enabled = false;

            // 2. Xác định tên người thắng
            // (Lúc này currentPlayer chính là người vừa đánh thắng)
            string winnerName = player[currentPlayer].Name;

            // 3. Bây giờ mới thong thả hiện thông báo
            // Dù thông báo này có treo bao lâu thì bên kia cũng đã nhận được lệnh END_GAME
            // và đồng hồ cũng đã dừng rồi.
            if (isLANMode)
            {
                MessageBox.Show("Chúc mừng! " + winnerName + " (Bạn) đã chiến thắng!");
            }
            else
            {
                MessageBox.Show(winnerName + " đã chiến thắng!");
            }
            if (isLANMode && !isConnected)
            {
                MessageBox.Show("Đối thủ đã thoát phòng trong lúc bạn xem kết quả!");
                this.Close(); // Đóng form ngay
            }
        }

        void NewGame()
        {
            tmCoolDown.Stop(); // phải stop trước khi vẽ tránh việc gần kết thúc rồi newgame nó sẽ hiện bảng kết thúc
            DrawChessBoard();
            undoToolStripMenuItem.Enabled = false; // mở Undo
            prcbCoolDown.Value = 0;
            isGameOver = false;
        }

        void Quit()
        {
            this.Close();
        }

        void Undo()
        {
            undo();
            prcbCoolDown.Value = 0;
        }
        // Hàm vẽ Bàn cờ 
        void DrawChessBoard ()
        {
            // Lưu timeline lại khi mỗi lần renew ván, tức chỉ lưu của mỗi trận riêng
            this.PlayTimeLine = new Stack<PlayInfo>();

            // Xóa toàn bộ các nút cũ trên bàn cờ đi trước khi vẽ mới
            pnlChessBoard.Controls.Clear();

            // để trong Draw hợp lí hơn trong Form1 vì kh newgame nó sẽ luôn về mark của player1(X)
            currentPlayer = 0;
            changePlayer();

            pnlChessBoard.Enabled = true;
            matrix = new List<List<Button>>();
            //Tạo 1 button đầu để sử dụng cho các btn còn lại 
            // mỗi lần xuống dòng tạo lại 1 oldButton đầu
            Button oldButton = new Button()
            {
                Width = 0,
                Location = new Point(0, 0)
            };
            for (int i = 0; i < Cons.CHESS_BOARD_HEIGTH; i++)
            {
                matrix.Add(new List<Button>());
                for (int j = 0; j < Cons.CHESS_BOARD_WIDTH; j++)
                {
                    Button btn = new Button()
                    {
                        Width = Cons.CHESS_WIDTH,
                        Height = Cons.CHESS_HEIGHT,
                        Location = new Point(oldButton.Location.X + oldButton.Width, oldButton.Location.Y),
                        // set định dạng cho background btn 
                        BackgroundImageLayout = ImageLayout.Stretch,
                        Tag = i.ToString()
                    };
                    btn.Click += Btn_Click;

                    pnlChessBoard.Controls.Add(btn);

                    matrix[i].Add(btn);

                    // Lưu lại oldButton gần nhất để tính cho btn sau
                    oldButton = btn;
                }
                //set tọa độ ô btn đầu mới và chỉnh tọa độ để nằm dưới ô btn đầu ở hàng trên
                oldButton.Location = new Point(0, oldButton.Location.Y + Cons.CHESS_HEIGHT);
                oldButton.Width = 0;
                oldButton.Height = 0;
            }
          
        }

        private void Btn_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            // 1. Kiểm tra hợp lệ
            // Thêm điều kiện pnlChessBoard.Enabled == false để chặn click khi chưa đến lượt (hoặc khi đã đánh xong)
            if (btn.BackgroundImage != null || pnlChessBoard.Enabled == false) return;

            // 2. Đánh dấu lên bàn cờ
            Mark(btn);

            // Đánh xong phát là phải dừng đồng hồ ngay
            tmCoolDown.Stop();
            prcbCoolDown.Value = 0; // Reset về 0 cho đẹp

            // Khóa bàn cờ lại để chờ đối thủ đánh (tránh lỡ tay click tiếp)
            pnlChessBoard.Enabled = false;
            // ----------------------------------------

            // 3. Lưu lịch sử
            PlayTimeLine.Push(new PlayInfo(getChessPoint(btn), currentPlayer));

            // 4. Gửi sự kiện đánh dấu (Để Socket bên Form1 gửi tọa độ đi cho đối thủ)
            if (playerMarked != null)
            {
                playerMarked(this, new buttonClickEvent(getChessPoint(btn)));
            }

            // 5. KIỂM TRA THẮNG THUA NGAY LẬP TỨC
            if (isEndGame(btn))
            {
                if (isLANMode)
                {
                    // Gửi lệnh END_GAME trước khi hiện thông báo
                    socket.Send(new SocketData((int)SocketCommand.END_GAME, "", new Point()));
                }

                endGame();
                return; // Thắng rồi thì return luôn
            }

            // 6. NẾU CHƯA THẮNG -> ĐỔI LƯỢT (Logic)
            currentPlayer = currentPlayer == 1 ? 0 : 1;
            changePlayer();

            // 7. Xử lý Undo
            if (isLANMode)
            {
                undoToolStripMenuItem.Enabled = PlayTimeLine.Count > 2;
            }
            else
            {
                undoToolStripMenuItem.Enabled = false;
            }
        }

        public void otherPlayerMark(Point point)
        {

            Button btn = matrix[point.Y][point.X];

            // kiểm tra nếu đã có player đánh rồi thì bỏ qua
            if (btn.BackgroundImage != null) return;

            pnlChessBoard.Enabled = true;

            Mark(btn);

            PlayTimeLine.Push(new PlayInfo(getChessPoint(btn), currentPlayer));

            currentPlayer = currentPlayer == 1 ? 0 : 1;

            changePlayer();
        }

        public bool undo()
        {
            if (PlayTimeLine.Count < 2)
            {
                return false;
            }

            bool isUndo1 = UndoAStep();
            bool isUndo2 = UndoAStep();

            if (PlayTimeLine.Count > 0) // thêm check trước khi Peek
            {
                PlayInfo oldPoint = PlayTimeLine.Peek();
                currentPlayer = oldPoint.CurrentPlayer == 1 ? 0 : 1;
            }
            else
            {
                currentPlayer = 0; // reset về player 1 nếu stack rỗng
            }
            return isUndo1 && isUndo2;
        }

        private bool UndoAStep()
        {
            if (PlayTimeLine.Count <= 0)
            {
                return false;
            }

            PlayInfo oldPoint = PlayTimeLine.Pop();

            Button btn = matrix[oldPoint.Point.Y][oldPoint.Point.X];

            btn.BackgroundImage = null;


            if (PlayTimeLine.Count <= 0)
            {
                currentPlayer = 0;
            }
            else
            {
                oldPoint = PlayTimeLine.Peek();
                currentPlayer = oldPoint.CurrentPlayer == 1 ? 0 : 1;
            }

            changePlayer();

            return true;
        }

        public void endGame()
        {
            if (endedGame != null) 
            {
                endedGame(this, new EventArgs());
            }

        }
        private bool isEndGame(Button btn)
        {
            return isEndHorizontal(btn) || isEndVertical(btn) || isEndPrimary(btn) || isEndSub(btn);
        }

        private Point getChessPoint(Button btn)
        {
            int vertical = Convert.ToInt32(btn.Tag);
            int horizontal = matrix[vertical].IndexOf(btn);
            return new Point(horizontal, vertical);
        }

        private bool isEndHorizontal(Button btn)
        {
            Point point = getChessPoint(btn);
            int count = 0;

            // Đếm sang trái
            for (int i = point.X; i >= 0; i--)
            {
                if (matrix[point.Y][i].BackgroundImage == btn.BackgroundImage) count++;
                else break;
            }

            // Đếm sang phải
            for (int i = point.X + 1; i < Cons.CHESS_BOARD_WIDTH; i++)
            {
                if (matrix[point.Y][i].BackgroundImage == btn.BackgroundImage) count++;
                else break;
            }

            return count >= 5;
        }

        private bool isEndVertical(Button btn)
        {
            Point point = getChessPoint(btn);
            int count = 0;

            // Đếm lên trên
            for (int i = point.Y; i >= 0; i--)
            {
                if (matrix[i][point.X].BackgroundImage == btn.BackgroundImage) count++;
                else break;
            }

            // Đếm xuống dưới
            for (int i = point.Y + 1; i < Cons.CHESS_BOARD_HEIGTH; i++)
            {
                if (matrix[i][point.X].BackgroundImage == btn.BackgroundImage) count++;
                else break;
            }

            return count >= 5;
        }

        private bool isEndPrimary(Button btn)
        {
            Point point = getChessPoint(btn);
            int count = 0;

            // Đếm lên trên-trái
            for (int i = 0; i <= point.X; i++)
            {
                if (point.Y - i < 0 || point.X - i < 0) break;
                if (matrix[point.Y - i][point.X - i].BackgroundImage == btn.BackgroundImage) count++;
                else break;
            }

            // Đếm xuống dưới-phải
            for (int i = 1; i < Cons.CHESS_BOARD_WIDTH; i++)
            {
                if (point.Y + i >= Cons.CHESS_BOARD_HEIGTH || point.X + i >= Cons.CHESS_BOARD_WIDTH) break;
                if (matrix[point.Y + i][point.X + i].BackgroundImage == btn.BackgroundImage) count++;
                else break;
            }

            return count >= 5;
        }

        private bool isEndSub(Button btn)
        {
            Point point = getChessPoint(btn);
            int count = 0;

            // Đếm lên trên-phải
            for (int i = 0; i <= point.X; i++) // Logic cũ của bạn đoạn này có thể bị sai giới hạn
            {
                if (point.Y - i < 0 || point.X + i >= Cons.CHESS_BOARD_WIDTH) break;
                if (matrix[point.Y - i][point.X + i].BackgroundImage == btn.BackgroundImage) count++;
                else break;
            }

            // Đếm xuống dưới-trái
            for (int i = 1; i < Cons.CHESS_BOARD_WIDTH; i++)
            {
                if (point.Y + i >= Cons.CHESS_BOARD_HEIGTH || point.X - i < 0) break;
                if (matrix[point.Y + i][point.X - i].BackgroundImage == btn.BackgroundImage) count++;
                else break;
            }

            return count >= 5;
        }



        private void Mark(Button btn)
        {
            // lấy ảnh từ file resources, tùy chỉnh theo player 
            btn.BackgroundImage = player[currentPlayer].Mark;

        }

        private void changePlayer()
        {
            txbPLayerName.Text = player[currentPlayer].Name;
            pctbMark.Image = player[currentPlayer].Mark;
        }

        private void tmCoolDown_Tick(object sender, EventArgs e)
        {
            prcbCoolDown.PerformStep();

            if (prcbCoolDown.Value >= prcbCoolDown.Maximum)
            {
                // 1. Dừng mọi thứ quan trọng
                tmCoolDown.Stop();
                pnlChessBoard.Enabled = false;
                undoToolStripMenuItem.Enabled = false;
                isGameOver = true;

                if (isLANMode)
                {
                    // === CHẾ ĐỘ LAN (ONLINE) ===
                    // Gửi tin báo "Tôi thua rồi" sang cho đối thủ
                    try
                    {
                        socket.Send(new SocketData((int)SocketCommand.TIME_OUT, "", new Point()));
                    }
                    catch { }

                    // Thông báo cho chính máy này (người bị hết giờ)
                    MessageBox.Show("Hết giờ! Bạn đã THUA cuộc do quá thời gian.");
                }
                else
                {
                    // === CHẾ ĐỘ OFFLINE (1 MÁY) ===
                    // Xác định ai là người vừa để hết giờ (người thua)
                    string loserName = player[currentPlayer].Name;

                    // Người thắng là người còn lại
                    string winnerName = player[currentPlayer == 1 ? 0 : 1].Name;

                    MessageBox.Show($"Hết giờ! {loserName} đã thua. Chúc mừng {winnerName} chiến thắng!");
                }
            }
        }

        private void newGameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NewGame();
            if (isLANMode)
            {
            socket.Send(new SocketData((int)SocketCommand.NEW_GAME, "", new Point()));
                if (_isServer)
                {
                    pnlChessBoard.Enabled = true;
                    tmCoolDown.Start(); // Chủ phòng đi trước -> Timer chạy
                }
                else
                {
                    pnlChessBoard.Enabled = false;
                    tmCoolDown.Stop();  // Khách đợi -> Timer dừng
                }
            }
            else
            {
                pnlChessBoard.Enabled = true;
                tmCoolDown.Start();
            }

        }


        private void undoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Undo();
            if (isLANMode)
            {
                undoToolStripMenuItem.Enabled = PlayTimeLine.Count > 2; // bật/tắt dựa số nước còn lại
                socket.Send(new SocketData((int)SocketCommand.UNDO, "", new Point()));
            }
            else
            {
                undoToolStripMenuItem.Enabled = false; // offline luôn tắt
            }

        }

        private void quitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Quit();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Điều kiện: Chỉ hiện hộp thoại hỏi "Có muốn thoát không" khi:
            // 1. Đang chơi Offline
            // 2. HOẶC Đang chơi Online VÀ Đã kết nối thành công (isConnected == true)

            if (!isLANMode || (isLANMode && isConnected))
            {
                if (MessageBox.Show("Bạn chắc chắn muốn thoát?", "Thông báo", MessageBoxButtons.OKCancel) != System.Windows.Forms.DialogResult.OK)
                {
                    e.Cancel = true;
                    return; // Nếu chọn Cancel thì dừng, không làm gì tiếp theo
                }
            }

            // Nếu code chạy xuống được đây nghĩa là: 
            // - Hoặc là người dùng đã bấm OK chịu thoát.
            // - Hoặc là kết nối thất bại (isConnected = false) nên tự động xuống đây luôn để đóng form.
            try
            {
                isListening = false;
                tmCoolDown.Stop();

                // Gửi thông báo thoát (Chỉ gửi nếu đang kết nối ổn định)
                if (isLANMode && socket != null && socket.IsConnected)
                {
                    socket.Send(new SocketData((int)SocketCommand.QUIT, "", new Point()));
                    Thread.Sleep(500);
                }

                if (socket != null)
                {
                    socket.Close();
                }
            }
            catch { }
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            if (isLANMode)
            {
                if (_isServer)
                {
                    // --- SERVER ---
                    socket.IP = socket.GetLocalIPv4(NetworkInterfaceType.Wireless80211);
                    if (string.IsNullOrEmpty(socket.IP)) socket.IP = "127.0.0.1";
                    string ip = socket.IP;
                    string roomID = ip.Substring(ip.LastIndexOf('.') + 1);

                    socket.isServer = true;
                    socket.CreateServer();

                    this.Text = "Game Cờ Caro - CHỦ PHÒNG [ID: " + roomID + "]";

                    pnlChessBoard.Enabled = true;

                    // QUAN TRỌNG: Gọi Listen ở đây, nhưng bên trong Listen mình sẽ sửa để nó đợi Client
                    Listen();

                    tmCoolDown.Stop();
                    pnlChessBoard.Enabled = false;

                    // --- TẠO THÔNG BÁO ĐỢI (CĂN GIỮA THỦ CÔNG) ---
                    waitForm = new Form();
                    waitForm.Size = new Size(300, 150);
                    waitForm.Text = "Đang tạo phòng...";
                    waitForm.ControlBox = false;
                    waitForm.FormBorderStyle = FormBorderStyle.FixedDialog; // Viền đẹp hơn
                    waitForm.StartPosition = FormStartPosition.Manual;
                    waitForm.Location = new Point(
                        this.Location.X + (this.Width - waitForm.Width) / 2,
                        this.Location.Y + (this.Height - waitForm.Height) / 2
                    );
                    // ---------------------------

                    Label lbl = new Label();
                    lbl.Text = "Tạo phòng thành công!\nID: " + roomID + "\n\nĐang đợi người chơi khác...";
                    lbl.AutoSize = false;
                    lbl.Dock = DockStyle.Fill;
                    lbl.TextAlign = ContentAlignment.MiddleCenter;
                    lbl.Font = new Font("Arial", 10, FontStyle.Bold);
                    waitForm.Controls.Add(lbl);

                    waitForm.Show(this);
                }
                else
                {
                    // --- CLIENT ---
                    socket.IP = _targetIP;
                    socket.isServer = false;
                    this.Text = "Game Cờ Caro - Đang kết nối...";

                    if (socket.ConnectServer())
                    {
                        pnlChessBoard.Enabled = false;
                        Listen();
                        socket.Send(new SocketData((int)SocketCommand.SEND_NAME, player[1].Name, new Point()));
                    }
                    else
                    {
                        MessageBox.Show("Không thể kết nối!");
                        this.Close();
                    }
                }
            }
            else
            {
                // OFFLINE
                this.Text = "Game Cờ Caro - Chơi 1 máy";
                pnlChessBoard.Enabled = true;
                tmCoolDown.Start();
            }
        }

        // Biến cờ để kiểm soát vòng lặp lắng nghe
        void Listen()
        {
            isListening = true;
            Thread listenThread = new Thread(() =>
            {
                try
                {
                    // Nếu là Server, phải đợi đến khi có khách (Client != null) mới được nghe
                    if (_isServer)
                    {
                        // Vòng lặp chờ khách kết nối
                        while (socket.IsConnected == false)
                        {
                            // Nếu trong lúc chờ mà thoát form thì dừng luôn
                            if (this.IsDisposed || isListening == false) return;

                            // Nghỉ 1 xíu để đỡ ngốn CPU
                            Thread.Sleep(500);
                        }
                    }
                    // ------------------------------------------------

                    while (isListening)
                    {
                        if (this.IsDisposed || this.Disposing || socket == null)
                        {
                            isListening = false;
                            break;
                        }

                        object dataRaw = socket.Receive();

                        if (dataRaw != null)
                        {
                            SocketData data = (SocketData)dataRaw;
                            ProcessData(data);
                        }
                        else
                        {
                            throw new Exception("Mất kết nối");
                        }
                    }
                }
                catch
                {
                    // 1. Ghi nhận mất kết nối
                    this.isConnected = false;

                    // 2. Chỉ báo lỗi khi Form chưa đóng
                    if (isListening && !this.IsDisposed)
                    {
                        this.Invoke((MethodInvoker)(() =>
                        {
                            if (isLANMode)
                            {
                                // Nếu đang hiện bảng đợi mà mất kết nối (lỗi mạng) thì tắt bảng đợi đi
                                if (waitForm != null && !waitForm.IsDisposed) waitForm.Close();

                                MessageBox.Show("Mất kết nối với đối thủ!");
                                this.Close();
                            }
                        }));
                    }
                    isListening = false;
                }
            });
            listenThread.IsBackground = true;
            listenThread.Start();
        }



        private void ProcessData(SocketData data)
        {
            if (this.IsDisposed || this.Disposing) return;

            try
            {
                switch (data.Command)
                {
                    case (int)SocketCommand.NOTIFY:
                        MessageBox.Show(data.Message);
                        break;

                    case (int)SocketCommand.NEW_GAME:
                        this.Invoke((MethodInvoker)(() =>
                        {
                            if (this.IsDisposed) return;
                            NewGame();
                            if (_isServer) { pnlChessBoard.Enabled = true; tmCoolDown.Start(); }
                            else { pnlChessBoard.Enabled = false; tmCoolDown.Stop(); }
                            MessageBox.Show("Đối thủ đã tạo ván mới!");
                        }));
                        break;

                    case (int)SocketCommand.SEND_POINT:
                        this.Invoke((MethodInvoker)(() =>
                        {
                            if (this.IsDisposed) return;
                            prcbCoolDown.Value = 0;
                            pnlChessBoard.Enabled = true;
                            tmCoolDown.Start();
                            otherPlayerMark(data.Point);
                            undoToolStripMenuItem.Enabled = true;
                        }));
                        break;
                    case (int)SocketCommand.SEND_NAME:
                        this.Invoke((MethodInvoker)(() =>
                        {
                            if (this.IsDisposed) return;
                            this.isConnected = true;

                            if (_isServer)
                            {
                                // === CHỦ PHÒNG ===

                                // 1. TỰ ĐỘNG TẮT BẢNG "ĐANG ĐỢI..."
                                if (waitForm != null && !waitForm.IsDisposed)
                                {
                                    waitForm.Close();
                                }

                                // 2. Cập nhật dữ liệu
                                player[1].Name = data.Message;
                                socket.Send(new SocketData((int)SocketCommand.SEND_NAME, player[0].Name, new Point()));
                                changePlayer();
                                this.Text = "Game Cờ Caro - Đang đấu với [" + player[1].Name + "]";

                                // 3. HIỆN THÔNG BÁO VÀO TRẬN (Lúc này mới chặn để chờ bấm OK)
                                MessageBox.Show("Người chơi [" + data.Message + "] đã vào phòng!\n\nBấm OK để BẮT ĐẦU.");

                                // 4. BẤM OK XONG MỚI CHẠY TIẾP
                                pnlChessBoard.Enabled = true;
                                tmCoolDown.Start();
                            }
                            else
                            {
                                // === KHÁCH ===
                                player[0].Name = data.Message;
                                changePlayer();
                                this.Text = "Game Cờ Caro - Đang đấu với [" + player[0].Name + "]";

                                // 3. HIỆN THÔNG BÁO VÀO TRẬN
                                MessageBox.Show("Đã vào phòng của [" + data.Message + "]!\n\nBấm OK để VÀO game.");

                                // 4. BẤM OK XONG MỚI CHẠY TIẾP
                                pnlChessBoard.Enabled = false;
                                tmCoolDown.Stop();
                            }
                        }));
                        break;
                    // ---------------------------------------------

                    case (int)SocketCommand.UNDO:
                        this.Invoke((MethodInvoker)(() =>
                        {
                            if (this.IsDisposed) return;
                            Undo();
                            prcbCoolDown.Value = 0;
                            pnlChessBoard.Enabled = true;
                        }));
                        break;

                    case (int)SocketCommand.END_GAME:
                        this.Invoke((MethodInvoker)(() =>
                        {
                            if (this.IsDisposed) return;
                            tmCoolDown.Stop();
                            pnlChessBoard.Enabled = false;
                            undoToolStripMenuItem.Enabled = false;
                            isGameOver = true;
                            string opponentName = _isServer ? player[1].Name : player[0].Name;
                            MessageBox.Show("Thật đáng tiếc! " + opponentName + " đã chiến thắng.");
                        }));
                        break;

                    case (int)SocketCommand.TIME_OUT:
                        this.Invoke((MethodInvoker)(() =>
                        {
                            if (this.IsDisposed) return;
                            tmCoolDown.Stop();
                            pnlChessBoard.Enabled = false;
                            undoToolStripMenuItem.Enabled = false;
                            isGameOver = true;
                            MessageBox.Show("Đối thủ đã hết giờ! Bạn đã CHIẾN THẮNG.");
                        }));
                        break;

                    case (int)SocketCommand.QUIT:
                        this.Invoke((MethodInvoker)(() =>
                        {
                            if (this.IsDisposed) return;

                            // Nếu đang hiện bảng đợi mà có lỗi thì cũng tắt luôn cho đỡ kẹt
                            if (waitForm != null && !waitForm.IsDisposed) waitForm.Close();

                            this.isConnected = false;
                            tmCoolDown.Stop();
                            isListening = false;
                            if (socket != null) socket.Close();

                            MessageBox.Show("Đối thủ đã thoát phòng!");
                            this.Close();
                        }));
                        break;
                }
            }
            catch
            {
                // Nuốt lỗi
            }
        }
    }

    public class buttonClickEvent : EventArgs
    {
        private Point clickedPoint;

        public Point ClickedPoint { get => clickedPoint; set => clickedPoint = value; }

        public buttonClickEvent(Point point)
        {
            this.clickedPoint = point;
        }
    }
}
