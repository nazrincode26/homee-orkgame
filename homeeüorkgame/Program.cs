
using System;


abstract class Skill
{
    public abstract void Use(Character target);
}

class Fireball : Skill
{
    public override void Use(Character target)
    {
        Console.WriteLine("Alov topu atıldı! -30 point");
        target.Health -= 30;
    }
}

class Character
{
    private int health;
    private int mana;

    public string Name { get; set; }
    public int Level { get; set; }

    public int Health
    {
        get { return health; }
        set
        {
            if (value < 0) health = 0; 
            else health = value;
        }
    }

    public int Mana
    {
        get { return mana; }
        set
        {
            if (value < 0) mana = 0;
            else mana = value;
        }
    }

    public Character(string name, int health, int mana)
    {
        Name = name;
        Health = health;
        Mana = mana;
    }

    
    public virtual void Attack()
    {
        if (Health <= 0) Console.WriteLine(Name + " ölüdür, hücum edə bilməz");
        else Console.WriteLine(Name + " hücum edir");
    }
}


class Warrior : Character
{
    public Warrior(string name) : base(name, 120, 20) { }
    public override void Attack()
    {
        if (Health > 0) Console.WriteLine(Name + " qılıncla vurdu ");
    }
}

class Mage : Character
{
    public Mage(string name) : base(name, 80, 100) { }
    public override void Attack()
    {
        if (Health > 0)
        {
            Console.WriteLine(Name + " sehrli əsa ilə vurdu (Mana getdi)");
            Mana -= 10;
        }
    }
}


class Program
{
    static void Main()
    {

        Warrior qehreman = new Warrior("Arif");
        Mage dusmen = new Mage("Pis Sehrbaz");


        qehreman.Attack();


        Fireball top = new Fireball();
        top.Use(qehreman);


        Console.WriteLine(qehreman.Name + " qalan canı: " + qehreman.Health);


        qehreman.Health = 0;
        qehreman.Attack();
    }
}