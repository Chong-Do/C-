Player player = new Player("Knight", 100);

Console.WriteLine($"Player: {player.Name}");
Console.WriteLine($"HP: {player.HP}");
Console.WriteLine($"Mana: {player.Mana}");

player.UseMana(20);

Console.WriteLine();

Monster monster = new Monster("Goblin", 80, 15);

Console.WriteLine($"Monster: {monster.Name}");
Console.WriteLine($"HP: {monster.HP}");

monster.Attack();