using System;
using System.Data;

namespace VinterProject2026;

public class Player : Character
{
    public int level; //Jag tänker att spelaren ska kunna levla upp efter att ha dödat en fiende så man blir starkare ju fler matcher man överlever
    public int Experince;

    public Player(string name, int stamina, int damage, int attackspeed, int attackrange) : base(name, stamina, damage, attackspeed, attackrange) //jag testat något nytt om att ny base ska anropa konstruktorn i Character så player ska ha alla variablar
    {
        level  = 1;
        Experince = 0;
    }

    public void GainExperience(int amount)
    {
        Experince += amount;

        Console.WriteLine($"You gained {amount} of exp!!!");

        if(Experince >= level * 100)
        {
            LevelUp(); // när spelaren har tillräkligt med exp så körs levelup
        }
    }

    public void LevelUp()
    {
        level ++;
        Stamina += 20;
        Damage += 5;

        Console.WriteLine($"You are level: {level}");
    }

}
