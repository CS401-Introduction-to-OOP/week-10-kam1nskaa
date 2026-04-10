namespace week_10_oop;

public class Character
{
    public string Name { get; set; }
    public int Level { get; set; } = 1;
    private int _health = 100;

    public int Health
    {
        get;
        set
        {
            _health = Math.Clamp(value, 0, 100); 
        }

    }

    private int _gold;
    public int Gold
    {
        get => _gold;
        set => _gold = Math.Max(0, value);
    }
    public enum Role
    {
        Warrior,
        Wizard,
        Archer,
        Mage
    }
    public enum Status
    {
        Healthy,
        Poisoned,
        Dead,
        Injured
    }
}