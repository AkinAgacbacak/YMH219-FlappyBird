namespace FlappyBird;

/// <summary>
/// Oyuncunun kontrol ettiği kuş. Konum, hız ve yer çekimi bilgisini tutar.
/// </summary>
public class Bird
{
    public const float Size = 34f;
    private const float MaxFallSpeed = 11f;

    public float X { get; }
    public float Y { get; private set; }
    public float Velocity { get; private set; }

    public float Gravity { get; set; } = 0.55f;
    public float FlapStrength { get; set; } = -8.5f;

    public Bird(float x, float y)
    {
        X = x;
        Y = y;
    }

    public RectangleF Bounds => new RectangleF(X, Y, Size, Size);

    /// <summary>Kuşu yukarı doğru zıplatır.</summary>
    public void Flap() => Velocity = FlapStrength;

    /// <summary>Her zamanlayıcı adımında yer çekimini uygular.</summary>
    public void Update()
    {
        Velocity = Math.Min(Velocity + Gravity, MaxFallSpeed);
        Y += Velocity;
        if (Y < 0)
        {
            Y = 0;
            Velocity = 0;
        }
    }

    public void Reset(float y)
    {
        Y = y;
        Velocity = 0;
    }
}
