class Character
{
    public string Name;
    public int HP;
    public Character(string name, int hp)
    {
        Name = name;
        HP = hp;
    }

    public void TakeDamage(int damage)
    {
        HP -= damage;
        if (HP < 0)
        {
            HP = 0;
        }
        
        Console.WriteLine($"{Name} còn {HP} HP");
    }
}
