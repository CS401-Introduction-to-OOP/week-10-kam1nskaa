namespace week_10_oop;

public class Party : IEnumerable<Character>
{
    private List<Character> _characters = new List<Character>();

    public void Add(Character character)
    {
        _characters.Add(character);
    }

    public IEnumerable<Character> GetEnumerable()
    {
        foreach (var character in _characters)
        {
            yield return character;
        }
    }
    
    private readonly int _tolerableHealth = 60;
    public IEnumerable<Character> GetInjuredCharacters()
    {
        foreach (var character in _characters)
        {
            if (character.Health < _tolerableHealth)
            {
                yield return character;
            }
        }
    }

    public IEnumerable<Character> GetActiveCharacters()
    {
        foreach (var character in _characters)
        {
            if (character.Health > 0)
            {
                yield return character;
            }
        }
    }
}