class Player : Character
{
    public int Mana;

    public Player(string name, int hp)
        : base(name, hp)
    {
        Mana = 50;
    }

    public void UseMana(int amount)
    {
        Mana -= amount;

        Console.WriteLine($"{Name} còn {Mana} Mana");
    }
}