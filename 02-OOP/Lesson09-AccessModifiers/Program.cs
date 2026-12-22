using Lesson09;

Player hero = new Player("Hero");
Enemy slime = new Enemy("Slime");
Crate crate = new Crate(20);

Console.WriteLine(hero.Attack(slime));
Console.WriteLine(slime.GetStatus());
Console.WriteLine(slime.Attack(hero));
Console.WriteLine(hero.GetStatus());
Console.WriteLine(hero.Attack(crate));
Console.WriteLine(crate.GetStatus());

// Player broken = new Player();
// rror CS7036: There is no argument given that corresponds to the required parameter 'name' of 'Player.Player(string)'

// hero.Health = 999;
// hero.Name = "Other";
// Console.WriteLine(hero.attackPower);

// error CS0272: The property or indexer 'Character.Health' cannot be used in this context because the set accessor is inaccessible

// error CS0272: The property or indexer 'Character.Name' cannot be used in this context because the setaccessor is inaccessible

// error CS0122: 'Player.attackPower' is inaccessible due to its protection level