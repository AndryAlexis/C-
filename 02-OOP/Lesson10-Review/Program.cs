using character;

// Escribir un programa de combate.
// 1.- Personajes = Character - HECHO
// 2.- 2 tipos de Character (Player, Enemy) - HECHO
// 3.- Un Character puede recibir daño. - HECHO
// 4.- Y solo uno de los Character puede curarse. - HECHO
// 5.- Se debe poder mostrar si un personaje sigue vivo y mostrar su estado. - HECHO
// 6.- Se debe poder contar cuántos personajes se han creado en total. - HECHO

// La solución debe usar los siguientes conceptos:
// 1.- abstract class - HECHO
// 2.- inheritance - HECHO
// 3.- interface - HECHO
// 4.- constructor - HECHO
// 5.- virtual y override - HECHO
// 6.- extension method - HECHO
// 7.- static - HECHO
// 8.- access modifiers y properties - HECHO

// Mostrar un combate corto que haga funcionar todo lo anterior.

Player player = new Player(100, "Andry");
Enemy enemy = new Enemy(100, "Enemy");

player.DoesDamage(enemy, 10);
enemy.DoesDamage(player, 15);

Character[] characters = [player, enemy];

Console.WriteLine("Existen " + Character.Amount + " tipos de personajes.");

foreach(Character character in characters) {
    Console.WriteLine(character.CurrentState());
}

player.RestoreHealth(10);
Console.WriteLine(player.CurrentState());

/*
Elegí poner que la clase Character sea abstract porque encaja en la idea de que es una identidad que no requiere que declare un objeto de ella y para forzar a que las clases hijas declaren el método TakeDamage con su propio cuerpo así tanto Player como Enemy podría tener su propia forma de recibir daño.

Elegí crear la interface IDamagable porque consideré en separar los métodos que realizan las acciones relacionadas con hacer daño y así poder hacer que el método de DoesDamage de Character se le pueda pasar como parámetro solo la interface de cada Character para poder hacerle daño.
*/