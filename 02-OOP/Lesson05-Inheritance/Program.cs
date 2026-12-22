using Lesson05;

Player player = new Player();
player.Initialize();
player.Name = "Hero";

Enemy enemy = new Enemy();
enemy.Initialize();
enemy.Name = "Slime";

Character[] characters = [player, enemy];

foreach(Character character in characters) {
    character.TakeDamage(10);
    Console.WriteLine(character.GetStatus());
}