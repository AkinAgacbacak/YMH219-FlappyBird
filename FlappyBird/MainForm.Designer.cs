namespace FlappyBird;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        gamePanel = new GamePanel();
        sidePanel = new Panel();
        lblTitle = new Label();
        lblScore = new Label();
        lblHighScore = new Label();
        lblLevel = new Label();
        lblSpeed = new Label();
        lblStatus = new Label();
        lblDifficulty = new Label();
        cmbDifficulty = new ComboBox();
        btnNewGame = new Button();
        lblHelp = new Label();
        gameTimer = new System.Windows.Forms.Timer(components);
        sidePanel.SuspendLayout();
        SuspendLayout();
        //
        // gamePanel
        //
        gamePanel.Location = new Point(0, 0);
        gamePanel.Name = "gamePanel";
        gamePanel.Size = new Size(480, 620);
        gamePanel.TabIndex = 0;
        gamePanel.Paint += GamePanel_Paint;
        //
        // sidePanel
        //
        sidePanel.BackColor = Color.FromArgb(245, 240, 225);
        sidePanel.Controls.Add(lblTitle);
        sidePanel.Controls.Add(lblScore);
        sidePanel.Controls.Add(lblHighScore);
        sidePanel.Controls.Add(lblLevel);
        sidePanel.Controls.Add(lblSpeed);
        sidePanel.Controls.Add(lblStatus);
        sidePanel.Controls.Add(lblDifficulty);
        sidePanel.Controls.Add(cmbDifficulty);
        sidePanel.Controls.Add(btnNewGame);
        sidePanel.Controls.Add(lblHelp);
        sidePanel.Location = new Point(480, 0);
        sidePanel.Name = "sidePanel";
        sidePanel.Size = new Size(220, 620);
        //
        // lblTitle
        //
        lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblTitle.Location = new Point(15, 15);
        lblTitle.Size = new Size(190, 35);
        lblTitle.Text = "Flappy Bird";
        //
        // lblScore
        //
        lblScore.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblScore.Location = new Point(15, 70);
        lblScore.Size = new Size(190, 28);
        lblScore.Text = "Skor: 0";
        //
        // lblHighScore
        //
        lblHighScore.Font = new Font("Segoe UI", 11F);
        lblHighScore.Location = new Point(15, 102);
        lblHighScore.Size = new Size(190, 26);
        lblHighScore.Text = "En Yüksek: 0";
        //
        // lblLevel
        //
        lblLevel.Font = new Font("Segoe UI", 11F);
        lblLevel.Location = new Point(15, 132);
        lblLevel.Size = new Size(190, 26);
        lblLevel.Text = "Seviye: 1";
        //
        // lblSpeed
        //
        lblSpeed.Font = new Font("Segoe UI", 11F);
        lblSpeed.Location = new Point(15, 162);
        lblSpeed.Size = new Size(190, 26);
        lblSpeed.Text = "Hız: 4.0";
        //
        // lblStatus
        //
        lblStatus.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblStatus.Location = new Point(15, 192);
        lblStatus.Size = new Size(190, 26);
        lblStatus.Text = "Durum: Hazır";
        //
        // lblDifficulty
        //
        lblDifficulty.Font = new Font("Segoe UI", 10F);
        lblDifficulty.Location = new Point(15, 240);
        lblDifficulty.Size = new Size(190, 22);
        lblDifficulty.Text = "Zorluk";
        //
        // cmbDifficulty
        //
        cmbDifficulty.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbDifficulty.Font = new Font("Segoe UI", 10F);
        cmbDifficulty.Location = new Point(15, 265);
        cmbDifficulty.Size = new Size(190, 31);
        cmbDifficulty.TabStop = false;
        cmbDifficulty.SelectedIndexChanged += CmbDifficulty_SelectedIndexChanged;
        //
        // btnNewGame
        //
        btnNewGame.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnNewGame.Location = new Point(15, 315);
        btnNewGame.Size = new Size(190, 42);
        btnNewGame.TabStop = false;
        btnNewGame.Text = "Yeni Oyun";
        btnNewGame.UseVisualStyleBackColor = true;
        btnNewGame.Click += BtnNewGame_Click;
        //
        // lblHelp
        //
        lblHelp.Font = new Font("Segoe UI", 9.5F);
        lblHelp.ForeColor = Color.DimGray;
        lblHelp.Location = new Point(15, 380);
        lblHelp.Size = new Size(190, 140);
        lblHelp.Text = "Kontroller\r\nSPACE / ↑ / W : Zıpla\r\nR / Enter : Yeniden başlat\r\n\r\nHer 5 puanda seviye ve hız artar.";
        //
        // gameTimer
        //
        gameTimer.Interval = 20;
        gameTimer.Tick += GameTimer_Tick;
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(700, 620);
        Controls.Add(gamePanel);
        Controls.Add(sidePanel);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        KeyPreview = true;
        MaximizeBox = false;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 - Flappy Bird";
        KeyDown += MainForm_KeyDown;
        sidePanel.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private GamePanel gamePanel;
    private Panel sidePanel;
    private Label lblTitle;
    private Label lblScore;
    private Label lblHighScore;
    private Label lblLevel;
    private Label lblSpeed;
    private Label lblStatus;
    private Label lblDifficulty;
    private ComboBox cmbDifficulty;
    private Button btnNewGame;
    private Label lblHelp;
    private System.Windows.Forms.Timer gameTimer;
}
