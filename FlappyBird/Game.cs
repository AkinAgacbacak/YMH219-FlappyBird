namespace FlappyBird;

public enum Difficulty
{
    Kolay,
    Normal,
    Zor
}

public enum GameStatus
{
    Ready,      // SPACE bekleniyor
    Running,
    GameOver
}

/// <summary>
/// Oyun durumunu (skor, hız, seviye, engeller) yöneten sınıf.
/// Form sadece çizim ve klavye olaylarıyla ilgilenir.
/// </summary>
public class Game
{
    public const int AreaWidth = 480;
    public const int AreaHeight = 620;
    public const int GroundHeight = 70;
    public const float GroundY = AreaHeight - GroundHeight;

    private const int PipeCount = 3;
    private const float PipeSpacing = 250f;
    private const int PointsPerLevel = 5;

    private readonly Random _random = new();
    private readonly HighScoreStore _highScoreStore;

    public Bird Bird { get; } = new Bird(110, AreaHeight / 2f);
    public List<Pipe> Pipes { get; } = new();

    public GameStatus Status { get; private set; } = GameStatus.Ready;
    public Difficulty Difficulty { get; set; } = Difficulty.Normal;
    public int Score { get; private set; }
    public int HighScore { get; private set; }

    public int Level => 1 + Score / PointsPerLevel;
    public float Speed => BaseSpeed + (Level - 1) * 0.6f;

    private float BaseSpeed => Difficulty switch
    {
        Difficulty.Kolay => 3f,
        Difficulty.Zor => 5f,
        _ => 4f
    };

    private float GapSize => Difficulty switch
    {
        Difficulty.Kolay => 190f,
        Difficulty.Zor => 140f,
        _ => 165f
    };

    public event EventHandler? ScoreChanged;
    public event EventHandler? GameEnded;

    public Game(HighScoreStore highScoreStore)
    {
        _highScoreStore = highScoreStore;
        HighScore = _highScoreStore.Load();
        Reset();
    }

    /// <summary>Yeni oyun: kuşu ortaya alır, engelleri baştan dizer.</summary>
    public void Reset()
    {
        Score = 0;
        Status = GameStatus.Ready;
        Bird.Reset(AreaHeight / 2f - 60);
        Pipes.Clear();
        for (int i = 0; i < PipeCount; i++)
        {
            Pipes.Add(new Pipe(AreaWidth + 80 + i * PipeSpacing, RandomGapY(), GapSize));
        }
        ScoreChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Klavyeden gelen zıplama isteği.</summary>
    public void Flap()
    {
        if (Status == GameStatus.GameOver) return;
        if (Status == GameStatus.Ready) Status = GameStatus.Running;
        Bird.Flap();
    }

    /// <summary>Zamanlayıcının her adımında çağrılan oyun döngüsü.</summary>
    public void Tick()
    {
        if (Status != GameStatus.Running) return;

        Bird.Update();

        foreach (var pipe in Pipes)
        {
            pipe.Move(Speed);

            if (pipe.IsOffScreen)
            {
                float rightMost = Pipes.Max(p => p.X);
                pipe.Reposition(rightMost + PipeSpacing, RandomGapY(), GapSize);
            }

            if (!pipe.Passed && pipe.X + Pipe.Width < Bird.X)
            {
                pipe.Passed = true;
                Score++;
                ScoreChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        if (HasCollision()) EndGame();
    }

    private bool HasCollision()
    {
        var bounds = Bird.Bounds;
        // Kuşun köşeleri biraz affedilsin diye çarpışma kutusunu küçültüyoruz.
        bounds.Inflate(-4, -4);

        if (bounds.Bottom >= GroundY) return true;
        return Pipes.Any(p => p.CollidesWith(bounds, GroundY));
    }

    private void EndGame()
    {
        Status = GameStatus.GameOver;
        if (Score > HighScore)
        {
            HighScore = Score;
            _highScoreStore.Save(HighScore);
        }
        GameEnded?.Invoke(this, EventArgs.Empty);
    }

    private float RandomGapY()
    {
        int min = 60;
        int max = (int)(GroundY - GapSize - 60);
        return _random.Next(min, max);
    }
}
