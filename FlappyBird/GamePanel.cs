namespace FlappyBird;

/// <summary>
/// Titremeyi önlemek için çift tamponlu (double buffered) panel.
/// </summary>
public class GamePanel : Panel
{
    public GamePanel()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
    }
}
