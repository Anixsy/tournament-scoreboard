 public class Player
{
    public string Name{ get; private set;}
    public int Score{ get; private set;}
    public bool IsActive{ get; private set;}
    public Player (string name)
    {
        Name = name;
        Score = 0;
        IsActive = true;
    }
    public void AddScore(int points)
    {
        if (points<0)
        {
            Console.WriteLine("Points to add cannot be negative.");
            return;
        }
        Score += points;
    }
    public void ShowInfo()
    {
        string status = IsActive ? "Active" : "Inactive";
        Console.WriteLine($"Player: {Name}, Score: {Score}, Status: {status}");
    }
    public void Eliminate()
    {
        IsActive=false;
    }
}