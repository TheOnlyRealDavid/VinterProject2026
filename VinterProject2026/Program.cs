using VinterProject2026;

Player player = new Player("Knight", 50, 15, 5, 5); // namnet är Knight, har 50 stamina, 15 i damage, 5 i attackspeed och attackrange

Enemy enemy1 = new Enemy("UrukHai", 100, 5, 3, 5, 50); // alla stats har samma plats förutom den sista som är antalet exp som urukhi ger när den dör

Console.WriteLine("----=== Player ===----");
Console.WriteLine($"Name: {player.Name}");
Console.WriteLine($"Stamina: {player.Stamina} ");
Console.WriteLine($"Damage: {player.Damage}");
Console.WriteLine("Press any button");
Console.ReadLine();
Console.Clear();


Console.WriteLine("----=== Enemy ===----");
Console.WriteLine($"Name: {enemy1.Name}");
Console.WriteLine($"Stamina: {enemy1.Stamina}");
Console.WriteLine($"Damage: {enemy1.Damage}");
Console.WriteLine("Press any button");
Console.ReadLine();
Console.Clear();

while(player.IsALive() && enemy1.IsALive())
{
    

player.Attack(enemy1);

Console.WriteLine($"{enemy1.Name} stamina after attack: {enemy1.Stamina}");

enemy1.Attack(player);

Console.WriteLine($"{player.Name} stamina after attack: {player.Stamina}");
Console.WriteLine("Press any button");
Console.ReadLine();
Console.Clear();
}

if(player.IsALive())
{
    Console.WriteLine("You won over the enemy");

    player.GainExperience(enemy1.GainExperience);
    Console.WriteLine($"your curent level: {player.level}");
}

else
{
    Console.WriteLine("The enemy has defeted you");
}


Console.ReadKey();

//note jag vill fixa så attackrange och attackspeed har en betyelse nästa lektion
