using Lesson06;

Player player = new Player();
Enemy enemy = new Enemy();
Crate crate = new Crate();


player.Name = "Hero";
enemy.Name = "Slime";

player.Initialize();
enemy.Initialize();

IDamageable[] damageables = [ player, enemy, crate ];

foreach (IDamageable damageable in damageables) {
    damageable.TakeDamage(10);
    Console.WriteLine(damageable.GetStatus());
}

player.Heal(5);
Console.WriteLine(player.GetStatus());
