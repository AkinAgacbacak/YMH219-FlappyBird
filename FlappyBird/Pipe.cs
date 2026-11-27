namespace FlappyBird;

/// <summary>
/// Üst ve alt borudan oluşan engel. Arada kuşun geçeceği bir boşluk vardır.
/// </summary>
public class Pipe
{
    public const float Width = 70f;

    public float X { get; private set; }
    public float GapY { get; private set; }
    public float GapSize { get; private set; }

    /// <summary>Kuş bu engeli geçti mi? (skor bir kez artsın diye)</summary>
    public bool Passed { get; set; }

    public Pipe(float x, float gapY, float gapSize)
    {
        Reposition(x, gapY, gapSize);
    }

    public RectangleF TopRect => new RectangleF(X, 0, Width, GapY);

    public RectangleF BottomRect(float groundY) =>
        new RectangleF(X, GapY + GapSize, Width, groundY - (GapY + GapSize));

    public bool IsOffScreen => X + Width < 0;

    public void Move(float speed) => X -= speed;

    /// <summary>Ekrandan çıkan engeli sağ tarafa yeni bir boşlukla taşır.</summary>
    public void Reposition(float x, float gapY, float gapSize)
    {
        X = x;
        GapY = gapY;
        GapSize = gapSize;
        Passed = false;
    }

    public bool CollidesWith(RectangleF bird, float groundY) =>
        bird.IntersectsWith(TopRect) || bird.IntersectsWith(BottomRect(groundY));
}
