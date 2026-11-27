using System.Drawing.Drawing2D;

namespace FlappyBird;

public partial class MainForm : Form
{
    private readonly Game _game;

    public MainForm()
    {
        InitializeComponent();

        string scoreFile = Path.Combine(AppContext.BaseDirectory, "highscore.txt");
        _game = new Game(new HighScoreStore(scoreFile));
        _game.ScoreChanged += (_, _) => UpdateInfoLabels();
        _game.GameEnded += (_, _) => UpdateInfoLabels();

        cmbDifficulty.DataSource = Enum.GetValues<Difficulty>();
        cmbDifficulty.SelectedItem = Difficulty.Normal;

        UpdateInfoLabels();
        gameTimer.Start();
    }

    // ---------------- Klavye olayları ----------------

    private void MainForm_KeyDown(object? sender, KeyEventArgs e)
    {
        switch (e.KeyCode)
        {
            case Keys.Space:
            case Keys.Up:
            case Keys.W:
                _game.Flap();
                e.Handled = true;
                e.SuppressKeyPress = true;
                break;
            case Keys.R:
            case Keys.Enter:
                if (_game.Status == GameStatus.GameOver) StartNewGame();
                e.Handled = true;
                break;
        }
        UpdateInfoLabels();
    }

    // ---------------- Zamanlayıcı (oyun döngüsü) ----------------

    private void GameTimer_Tick(object? sender, EventArgs e)
    {
        _game.Tick();
        gamePanel.Invalidate();
    }

    // ---------------- Butonlar ----------------

    private void BtnNewGame_Click(object? sender, EventArgs e) => StartNewGame();

    private void CmbDifficulty_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cmbDifficulty.SelectedItem is Difficulty d)
        {
            _game.Difficulty = d;
            StartNewGame();
        }
    }

    private void StartNewGame()
    {
        _game.Reset();
        UpdateInfoLabels();
        ActiveControl = null; // Odak butonda kalırsa SPACE butona basar.
        gamePanel.Invalidate();
    }

    private void UpdateInfoLabels()
    {
        lblScore.Text = $"Skor: {_game.Score}";
        lblHighScore.Text = $"En Yüksek: {_game.HighScore}";
        lblLevel.Text = $"Seviye: {_game.Level}";
        lblSpeed.Text = $"Hız: {_game.Speed:0.0}";
        lblStatus.Text = _game.Status switch
        {
            GameStatus.Ready => "Durum: Hazır",
            GameStatus.Running => "Durum: Oynanıyor",
            _ => "Durum: Game Over"
        };
        lblStatus.ForeColor = _game.Status == GameStatus.GameOver ? Color.Firebrick : Color.DarkGreen;
    }

    // ---------------- Çizim ----------------

    private void GamePanel_Paint(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        // Oyun mantığı 480x620 sabit koordinatlarla çalışır; yüksek DPI'da panel büyürse ölçekle.
        g.ScaleTransform(gamePanel.Width / (float)Game.AreaWidth, gamePanel.Height / (float)Game.AreaHeight);

        DrawBackground(g);
        foreach (var pipe in _game.Pipes) DrawPipe(g, pipe);
        DrawGround(g);
        DrawBird(g, _game.Bird);
        DrawHud(g);
    }

    private static void DrawBackground(Graphics g)
    {
        var rect = new Rectangle(0, 0, Game.AreaWidth, Game.AreaHeight);
        using var sky = new LinearGradientBrush(rect, Color.FromArgb(112, 197, 206), Color.FromArgb(200, 235, 240), 90f);
        g.FillRectangle(sky, rect);

        using var cloud = new SolidBrush(Color.FromArgb(235, 255, 255, 255));
        g.FillEllipse(cloud, 40, 90, 110, 40);
        g.FillEllipse(cloud, 90, 75, 80, 45);
        g.FillEllipse(cloud, 300, 160, 120, 40);
        g.FillEllipse(cloud, 340, 145, 70, 40);
    }

    private static void DrawPipe(Graphics g, Pipe pipe)
    {
        using var body = new SolidBrush(Color.FromArgb(96, 178, 60));
        using var border = new Pen(Color.FromArgb(45, 90, 30), 3);

        var top = pipe.TopRect;
        var bottom = pipe.BottomRect(Game.GroundY);
        g.FillRectangle(body, top);
        g.DrawRectangle(border, top.X, top.Y, top.Width, top.Height);
        g.FillRectangle(body, bottom);
        g.DrawRectangle(border, bottom.X, bottom.Y, bottom.Width, bottom.Height);

        // Boru ağızları
        var topCap = new RectangleF(top.X - 6, top.Bottom - 26, Pipe.Width + 12, 26);
        var bottomCap = new RectangleF(bottom.X - 6, bottom.Y, Pipe.Width + 12, 26);
        g.FillRectangle(body, topCap);
        g.DrawRectangle(border, topCap.X, topCap.Y, topCap.Width, topCap.Height);
        g.FillRectangle(body, bottomCap);
        g.DrawRectangle(border, bottomCap.X, bottomCap.Y, bottomCap.Width, bottomCap.Height);
    }

    private static void DrawGround(Graphics g)
    {
        using var dirt = new SolidBrush(Color.FromArgb(222, 216, 149));
        using var grass = new SolidBrush(Color.FromArgb(115, 191, 46));
        g.FillRectangle(dirt, 0, Game.GroundY, Game.AreaWidth, Game.GroundHeight);
        g.FillRectangle(grass, 0, Game.GroundY, Game.AreaWidth, 14);
    }

    private static void DrawBird(Graphics g, Bird bird)
    {
        var b = bird.Bounds;
        var state = g.Save();

        // Kuş düşerken burnu aşağı, zıplarken yukarı baksın.
        float angle = Math.Clamp(bird.Velocity * 4, -30, 70);
        g.TranslateTransform(b.X + b.Width / 2, b.Y + b.Height / 2);
        g.RotateTransform(angle);
        g.TranslateTransform(-b.Width / 2, -b.Height / 2);

        using var bodyBrush = new SolidBrush(Color.Gold);
        using var outline = new Pen(Color.FromArgb(120, 80, 0), 2);
        g.FillEllipse(bodyBrush, 0, 0, b.Width, b.Height);
        g.DrawEllipse(outline, 0, 0, b.Width, b.Height);

        g.FillEllipse(Brushes.White, 18, 5, 12, 12);
        g.FillEllipse(Brushes.Black, 23, 9, 5, 5);
        g.FillEllipse(Brushes.Orange, 4, 14, 14, 9); // kanat
        g.FillPolygon(Brushes.OrangeRed, new[] { new PointF(30, 17), new PointF(42, 21), new PointF(30, 25) });

        g.Restore(state);
    }

    private void DrawHud(Graphics g)
    {
        using var bigFont = new Font("Segoe UI", 48, FontStyle.Bold, GraphicsUnit.Pixel);
        using var midFont = new Font("Segoe UI", 22, FontStyle.Bold, GraphicsUnit.Pixel);
        using var center = new StringFormat { Alignment = StringAlignment.Center };

        DrawOutlinedText(g, _game.Score.ToString(), bigFont, new RectangleF(0, 20, Game.AreaWidth, 60), center);

        if (_game.Status == GameStatus.Ready)
        {
            DrawOutlinedText(g, "Başlamak için SPACE", midFont, new RectangleF(0, 380, Game.AreaWidth, 40), center);
        }
        else if (_game.Status == GameStatus.GameOver)
        {
            using var shade = new SolidBrush(Color.FromArgb(120, 0, 0, 0));
            g.FillRectangle(shade, 0, 0, Game.AreaWidth, Game.AreaHeight);

            var box = new RectangleF(70, 200, Game.AreaWidth - 140, 190);
            using var boxBrush = new SolidBrush(Color.FromArgb(250, 240, 200));
            g.FillRectangle(boxBrush, box);
            g.DrawRectangle(new Pen(Color.FromArgb(120, 80, 0), 3), box.X, box.Y, box.Width, box.Height);

            using var titleFont = new Font("Segoe UI", 38, FontStyle.Bold, GraphicsUnit.Pixel);
            using var infoFont = new Font("Segoe UI", 17, GraphicsUnit.Pixel);
            g.DrawString("GAME OVER", titleFont, Brushes.Firebrick, new RectangleF(box.X, box.Y + 15, box.Width, 50), center);
            g.DrawString($"Skor: {_game.Score}    En Yüksek: {_game.HighScore}", infoFont, Brushes.Black,
                new RectangleF(box.X, box.Y + 85, box.Width, 30), center);
            g.DrawString("Yeniden başlatmak için R / Enter", infoFont, Brushes.DimGray,
                new RectangleF(box.X, box.Y + 125, box.Width, 30), center);
        }
    }

    private static void DrawOutlinedText(Graphics g, string text, Font font, RectangleF rect, StringFormat format)
    {
        using var path = new GraphicsPath();
        path.AddString(text, font.FontFamily, (int)font.Style, font.Size, rect, format);
        using var pen = new Pen(Color.FromArgb(60, 40, 0), 4) { LineJoin = LineJoin.Round };
        g.DrawPath(pen, path);
        g.FillPath(Brushes.White, path);
    }
}
