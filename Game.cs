using PromTrainer;

public class Game
{
    private int _idxCurrent;
    private List<Person> _persons;

    public Game(List<Person> persons)
    {
        _persons = persons;
        _idxCurrent = 0;
        Current = _persons[_idxCurrent];
        Size = _persons.Count;
    }

    public bool Running { get; set; } = false;

    public int Size { get; } = 0;

    public int Played { get; set; } = 0;

    public int CorrecOnes { get; set; } = 0;

    public string CorrectQuote => ((double)CorrecOnes / Played * 100).ToString("N1");

    public Person Current { get; private set; }

    public bool Next()
    {
        if (_idxCurrent != _persons.Count - 1)
        {
            _idxCurrent++;
            Current = _persons[_idxCurrent];

            return true;
        }

        return false;
    }

}