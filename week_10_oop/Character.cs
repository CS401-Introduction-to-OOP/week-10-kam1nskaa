namespace week_10_oop;

public class Character
{
    public string Name { get; set; }
    public int Level { get; set; } = 1;
    private int _health = 100;
    public Role CurrentRole { get; set; }
    public Status CurrentStatus { get; set; }
    public int Health
    {
        get
        {
            return _health;
        }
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
    public Character(string name, Role role, Status status)
    {
        Name = name;
        CurrentRole = role;
        CurrentStatus = status;
    }
}