class Monster : Character
{
    public int Damage;

    public Monster(string name, int hp, int damage)
        : base(name, hp)
    {
        Damage = damage;
    }

    public void Attack()
    {
        Console.WriteLine($"{Name} tấn công gây {Damage} sát thương!");
    }
}