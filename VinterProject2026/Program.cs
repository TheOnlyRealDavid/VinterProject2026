using VinterProject2026;

Player player = new Player("Test", 20, 10, 5, 15);
Enemy goblin = new Enemy("Testfiende1", 20, 10, 5, 15, 50, false);
Enemy teti = new Enemy("Testfiende2", 20, 10, 5, 15, 50, false);

Battle testbattle = new Battle(player, goblin);

testbattle.StartBattle();


Battle testbattle2 = new Battle(player, goblin);

testbattle2.StartBattle();


Battle testbattle3 = new Battle(player, goblin);
testbattle3.StartBattle();


Battle testbattle4 = new Battle(player, goblin);
testbattle4.StartBattle();

Console.WriteLine($"levels {player.level}");
Console.ReadLine();

