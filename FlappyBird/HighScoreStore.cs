namespace FlappyBird;

/// <summary>
/// En yüksek skoru basit bir metin dosyasında saklar.
/// </summary>
public class HighScoreStore
{
    private readonly string _filePath;

    public HighScoreStore(string filePath)
    {
        _filePath = filePath;
    }

    public int Load()
    {
        try
        {
            if (!File.Exists(_filePath)) return 0;
            return int.TryParse(File.ReadAllText(_filePath).Trim(), out int value) ? value : 0;
        }
        catch (IOException)
        {
            return 0;
        }
    }

    public void Save(int score)
    {
        try
        {
            File.WriteAllText(_filePath, score.ToString());
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Skor kaydedilemezse oyun yine de devam etsin.
            System.Diagnostics.Debug.WriteLine("Skor kaydedilemedi: " + ex.Message);
        }
    }
}
