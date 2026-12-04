using System;
using System.Security.Cryptography.X509Certificates;

namespace VinterProject2026;

public class Battle
{
    public Player Player;
    public Enemy Enemy;
    public Battle(Player player, Enemy enemy) // en konstruktor som tar fienden och spelaren i program cs så dem kan slås
    {
        Player = player;
        Enemy = enemy;
    }

    public void StartBattle()
    {
        Console.WriteLine($"{Player.Name} VS {Enemy.Name}!");
        Console.ReadLine(); // jag har märkt att jag aldrig skrev consolereadline under några av mina writelines därför det aldrig fungerade i program.cs
        Console.Clear();

        while(Player.IsALive() && Enemy.IsALive()) // håller koll så att det spelet spelas så länge båda är vid liv
        {
            Player.Attack(Enemy);

            if(Player.AttackSpeed >= Enemy.AttackSpeed)
            {
                if(!Enemy.IsALive()) // spelaren attakerar först så innan fienden attakerar kollar vi om fienden dör innan
                {
                    break;
                }
            }
            else
            {
                Enemy.Attack(Player);

                if(!Player.IsALive())
                {
                    break;
                }

                Player.Attack(Enemy);
            }

            Console.WriteLine("Press any button to continue");
            Console.ReadLine();
            Console.Clear();
        }

        EndBattle();
    }

    public void EndBattle()
    {

        Console.WriteLine("----=== END BATTLE ===----");
        Console.ReadLine();
        Console.Clear();

        if(Player.IsALive())
        {
            Console.WriteLine("YOU WON!!!");
            Console.ReadLine();
            Console.Clear();
            //lägg senare till sp man kan få xp
        }
        else
        {
            Console.WriteLine("YOU LOST!!!");
            Console.ReadLine();
            Console.Clear();
        }
    }
}
