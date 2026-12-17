using Lesson08;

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