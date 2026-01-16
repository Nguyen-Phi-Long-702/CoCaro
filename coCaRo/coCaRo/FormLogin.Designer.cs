namespace coCaRo
{
    partial class FormLogin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnOffline = new System.Windows.Forms.Button();
            this.btnLAN = new System.Windows.Forms.Button();
            this.pnlOffline = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnBackOffline = new System.Windows.Forms.Button();
            this.txbPlayer2 = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.txbPlayer1 = new System.Windows.Forms.TextBox();
            this.pnlLAN = new System.Windows.Forms.Panel();
            this.btnBackLAN = new System.Windows.Forms.Button();
            this.btnJoinRoom = new System.Windows.Forms.Button();
            this.btnCreateRoom = new System.Windows.Forms.Button();
            this.pnlJoin = new System.Windows.Forms.Panel();
            this.lblError = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txbNameClient = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnBackFromJoin = new System.Windows.Forms.Button();
            this.txbRoomID = new System.Windows.Forms.TextBox();
            this.btnConnect = new System.Windows.Forms.Button();
            this.pnlCreate = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.txbNameHost = new System.Windows.Forms.TextBox();
            this.btnBackFromCreate = new System.Windows.Forms.Button();
            this.btnStartServer = new System.Windows.Forms.Button();
            this.lblRoomID = new System.Windows.Forms.Label();
            this.pnlOffline.SuspendLayout();
            this.pnlLAN.SuspendLayout();
            this.pnlJoin.SuspendLayout();
            this.pnlCreate.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnOffline
            // 
            this.btnOffline.Location = new System.Drawing.Point(168, 170);
            this.btnOffline.Name = "btnOffline";
            this.btnOffline.Size = new System.Drawing.Size(219, 108);
            this.btnOffline.TabIndex = 0;
            this.btnOffline.Text = "Offline Play Mode";
            this.btnOffline.UseVisualStyleBackColor = true;
            this.btnOffline.Click += new System.EventHandler(this.btnOffline_Click);
            // 
            // btnLAN
            // 
            this.btnLAN.Location = new System.Drawing.Point(488, 170);
            this.btnLAN.Name = "btnLAN";
            this.btnLAN.Size = new System.Drawing.Size(219, 110);
            this.btnLAN.TabIndex = 1;
            this.btnLAN.Text = "Online Play Mode";
            this.btnLAN.UseVisualStyleBackColor = true;
            this.btnLAN.Click += new System.EventHandler(this.btnLAN_Click);
            // 
            // pnlOffline
            // 
            this.pnlOffline.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlOffline.Controls.Add(this.label5);
            this.pnlOffline.Controls.Add(this.label4);
            this.pnlOffline.Controls.Add(this.btnBackOffline);
            this.pnlOffline.Controls.Add(this.txbPlayer2);
            this.pnlOffline.Controls.Add(this.button1);
            this.pnlOffline.Controls.Add(this.txbPlayer1);
            this.pnlOffline.Location = new System.Drawing.Point(262, 127);
            this.pnlOffline.Name = "pnlOffline";
            this.pnlOffline.Size = new System.Drawing.Size(350, 197);
            this.pnlOffline.TabIndex = 6;
            this.pnlOffline.Visible = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(30, 64);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(92, 20);
            this.label5.TabIndex = 5;
            this.label5.Text = "Tên Player2";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(30, 28);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(92, 20);
            this.label4.TabIndex = 4;
            this.label4.Text = "Tên Player1";
            // 
            // btnBackOffline
            // 
            this.btnBackOffline.Location = new System.Drawing.Point(191, 120);
            this.btnBackOffline.Name = "btnBackOffline";
            this.btnBackOffline.Size = new System.Drawing.Size(125, 45);
            this.btnBackOffline.TabIndex = 3;
            this.btnBackOffline.Text = "Thoát";
            this.btnBackOffline.UseVisualStyleBackColor = true;
            this.btnBackOffline.Click += new System.EventHandler(this.btnBackOffline_Click);
            // 
            // txbPlayer2
            // 
            this.txbPlayer2.Location = new System.Drawing.Point(191, 58);
            this.txbPlayer2.Name = "txbPlayer2";
            this.txbPlayer2.Size = new System.Drawing.Size(125, 26);
            this.txbPlayer2.TabIndex = 1;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(34, 120);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(125, 45);
            this.button1.TabIndex = 2;
            this.button1.Text = "Bắt đầu";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.btnStartOffline_Click);
            // 
            // txbPlayer1
            // 
            this.txbPlayer1.Location = new System.Drawing.Point(191, 25);
            this.txbPlayer1.Name = "txbPlayer1";
            this.txbPlayer1.Size = new System.Drawing.Size(125, 26);
            this.txbPlayer1.TabIndex = 0;
            // 
            // pnlLAN
            // 
            this.pnlLAN.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlLAN.Controls.Add(this.btnBackLAN);
            this.pnlLAN.Controls.Add(this.btnJoinRoom);
            this.pnlLAN.Controls.Add(this.btnCreateRoom);
            this.pnlLAN.Location = new System.Drawing.Point(262, 127);
            this.pnlLAN.Name = "pnlLAN";
            this.pnlLAN.Size = new System.Drawing.Size(350, 197);
            this.pnlLAN.TabIndex = 3;
            this.pnlLAN.Visible = false;
            // 
            // btnBackLAN
            // 
            this.btnBackLAN.Location = new System.Drawing.Point(92, 134);
            this.btnBackLAN.Name = "btnBackLAN";
            this.btnBackLAN.Size = new System.Drawing.Size(144, 37);
            this.btnBackLAN.TabIndex = 2;
            this.btnBackLAN.Text = "Thoát";
            this.btnBackLAN.UseVisualStyleBackColor = true;
            this.btnBackLAN.Click += new System.EventHandler(this.btnBackLAN_Click);
            // 
            // btnJoinRoom
            // 
            this.btnJoinRoom.Location = new System.Drawing.Point(92, 85);
            this.btnJoinRoom.Name = "btnJoinRoom";
            this.btnJoinRoom.Size = new System.Drawing.Size(144, 37);
            this.btnJoinRoom.TabIndex = 1;
            this.btnJoinRoom.Text = "Vào phòng";
            this.btnJoinRoom.UseVisualStyleBackColor = true;
            this.btnJoinRoom.Click += new System.EventHandler(this.btnJoinRoom_Click);
            // 
            // btnCreateRoom
            // 
            this.btnCreateRoom.Location = new System.Drawing.Point(92, 36);
            this.btnCreateRoom.Name = "btnCreateRoom";
            this.btnCreateRoom.Size = new System.Drawing.Size(144, 37);
            this.btnCreateRoom.TabIndex = 0;
            this.btnCreateRoom.Text = "Tạo phòng";
            this.btnCreateRoom.UseVisualStyleBackColor = true;
            this.btnCreateRoom.Click += new System.EventHandler(this.btnCreateRoom_Click);
            // 
            // pnlJoin
            // 
            this.pnlJoin.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlJoin.Controls.Add(this.lblError);
            this.pnlJoin.Controls.Add(this.label3);
            this.pnlJoin.Controls.Add(this.txbNameClient);
            this.pnlJoin.Controls.Add(this.label2);
            this.pnlJoin.Controls.Add(this.btnBackFromJoin);
            this.pnlJoin.Controls.Add(this.txbRoomID);
            this.pnlJoin.Controls.Add(this.btnConnect);
            this.pnlJoin.Location = new System.Drawing.Point(262, 127);
            this.pnlJoin.Name = "pnlJoin";
            this.pnlJoin.Size = new System.Drawing.Size(350, 197);
            this.pnlJoin.TabIndex = 7;
            this.pnlJoin.Visible = false;
            // 
            // lblError
            // 
            this.lblError.AutoSize = true;
            this.lblError.ForeColor = System.Drawing.Color.Red;
            this.lblError.Location = new System.Drawing.Point(37, 97);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(192, 20);
            this.lblError.TabIndex = 4;
            this.lblError.Text = "Không tìm thấy phòng này";
            this.lblError.Visible = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(37, 20);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(117, 20);
            this.label3.TabIndex = 5;
            this.label3.Text = "Nhập ID phòng";
            // 
            // txbNameClient
            // 
            this.txbNameClient.Location = new System.Drawing.Point(195, 57);
            this.txbNameClient.Name = "txbNameClient";
            this.txbNameClient.Size = new System.Drawing.Size(100, 26);
            this.txbNameClient.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(37, 63);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 20);
            this.label2.TabIndex = 6;
            this.label2.Text = "Tên của bạn";
            // 
            // btnBackFromJoin
            // 
            this.btnBackFromJoin.Location = new System.Drawing.Point(178, 141);
            this.btnBackFromJoin.Name = "btnBackFromJoin";
            this.btnBackFromJoin.Size = new System.Drawing.Size(117, 38);
            this.btnBackFromJoin.TabIndex = 3;
            this.btnBackFromJoin.Text = "Thoát";
            this.btnBackFromJoin.UseVisualStyleBackColor = true;
            this.btnBackFromJoin.Click += new System.EventHandler(this.btnBackFromJoin_Click);
            // 
            // txbRoomID
            // 
            this.txbRoomID.Location = new System.Drawing.Point(195, 15);
            this.txbRoomID.Name = "txbRoomID";
            this.txbRoomID.Size = new System.Drawing.Size(100, 26);
            this.txbRoomID.TabIndex = 0;
            // 
            // btnConnect
            // 
            this.btnConnect.Location = new System.Drawing.Point(37, 141);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(117, 37);
            this.btnConnect.TabIndex = 2;
            this.btnConnect.Text = "Kết nối";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // pnlCreate
            // 
            this.pnlCreate.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlCreate.Controls.Add(this.label1);
            this.pnlCreate.Controls.Add(this.txbNameHost);
            this.pnlCreate.Controls.Add(this.btnBackFromCreate);
            this.pnlCreate.Controls.Add(this.btnStartServer);
            this.pnlCreate.Controls.Add(this.lblRoomID);
            this.pnlCreate.Location = new System.Drawing.Point(262, 127);
            this.pnlCreate.Name = "pnlCreate";
            this.pnlCreate.Size = new System.Drawing.Size(350, 197);
            this.pnlCreate.TabIndex = 5;
            this.pnlCreate.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(39, 51);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(97, 20);
            this.label1.TabIndex = 4;
            this.label1.Text = "Tên của bạn";
            // 
            // txbNameHost
            // 
            this.txbNameHost.Location = new System.Drawing.Point(186, 48);
            this.txbNameHost.Name = "txbNameHost";
            this.txbNameHost.Size = new System.Drawing.Size(127, 26);
            this.txbNameHost.TabIndex = 0;
            // 
            // btnBackFromCreate
            // 
            this.btnBackFromCreate.Location = new System.Drawing.Point(186, 135);
            this.btnBackFromCreate.Name = "btnBackFromCreate";
            this.btnBackFromCreate.Size = new System.Drawing.Size(127, 49);
            this.btnBackFromCreate.TabIndex = 2;
            this.btnBackFromCreate.Text = "Thoát";
            this.btnBackFromCreate.UseVisualStyleBackColor = true;
            this.btnBackFromCreate.Click += new System.EventHandler(this.btnBackFromCreate_Click);
            // 
            // btnStartServer
            // 
            this.btnStartServer.Location = new System.Drawing.Point(36, 135);
            this.btnStartServer.Name = "btnStartServer";
            this.btnStartServer.Size = new System.Drawing.Size(127, 49);
            this.btnStartServer.TabIndex = 1;
            this.btnStartServer.Text = "Tạo phòng ngay";
            this.btnStartServer.UseVisualStyleBackColor = true;
            this.btnStartServer.Click += new System.EventHandler(this.btnStartServer_Click);
            // 
            // lblRoomID
            // 
            this.lblRoomID.AutoSize = true;
            this.lblRoomID.Location = new System.Drawing.Point(39, 97);
            this.lblRoomID.Name = "lblRoomID";
            this.lblRoomID.Size = new System.Drawing.Size(26, 20);
            this.lblRoomID.TabIndex = 3;
            this.lblRoomID.Text = "ID";
            // 
            // FormLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(874, 450);
            this.Controls.Add(this.btnOffline);
            this.Controls.Add(this.btnLAN);
            this.Controls.Add(this.pnlJoin);
            this.Controls.Add(this.pnlCreate);
            this.Controls.Add(this.pnlOffline);
            this.Controls.Add(this.pnlLAN);
            this.Name = "FormLogin";
            this.Text = "FormLogin";
            this.pnlOffline.ResumeLayout(false);
            this.pnlOffline.PerformLayout();
            this.pnlLAN.ResumeLayout(false);
            this.pnlJoin.ResumeLayout(false);
            this.pnlJoin.PerformLayout();
            this.pnlCreate.ResumeLayout(false);
            this.pnlCreate.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnOffline;
        private System.Windows.Forms.Button btnLAN;
        private System.Windows.Forms.Panel pnlOffline;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txbPlayer1;
        private System.Windows.Forms.Panel pnlLAN;
        private System.Windows.Forms.Button btnJoinRoom;
        private System.Windows.Forms.Button btnCreateRoom;
        private System.Windows.Forms.TextBox txbPlayer2;
        private System.Windows.Forms.Panel pnlJoin;
        private System.Windows.Forms.TextBox txbRoomID;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Panel pnlCreate;
        private System.Windows.Forms.Button btnStartServer;
        private System.Windows.Forms.Label lblRoomID;
        private System.Windows.Forms.Button btnBackOffline;
        private System.Windows.Forms.Button btnBackFromJoin;
        private System.Windows.Forms.Button btnBackFromCreate;
        private System.Windows.Forms.Button btnBackLAN;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txbNameHost;
        private System.Windows.Forms.TextBox txbNameClient;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
    }
}