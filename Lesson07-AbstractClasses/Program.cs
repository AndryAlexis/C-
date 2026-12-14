using Lesson07;

Player hero = new Player();
hero.Name = "Hero";
hero.Initialize();

Enemy slime = new Enemy();
slime.Name = "Slime";
slime.Initialize();

Crate crate = new Crate();

// Character test = new Character();
// Error al compular con la linea de arriba:
// A:\GithubRepositories\C#\Lesson07-AbstractClasses\Program.cs(13,18): error CS0144: Cannot create an instance of the abstract type or interface 'Character'

Console.WriteLine(hero.Attack(slime));
Console.WriteLine(slime.GetStatus());
Console.WriteLine(slime.Attack(hero));
Console.WriteLine(hero.GetStatus());
Console.WriteLine(hero.Attack(crate));
Console.WriteLine(crate.GetStatus());