// GameConfig.DefaultSpawn = new Point(1, 1);
// Esto es un error porque no se puede cambiar el valor de DefaultSpawn debido a que está declarado como static readonly

Console.WriteLine("Max players: " + GameConfig.MaxPlayers);
Console.WriteLine("Game title: " + GameConfig.GameTitle);
Console.WriteLine("Default spwn: " + GameConfig.DefaultSpawn.X + " - " + GameConfig.DefaultSpawn.Y);
Console.WriteLine("Started at: " + GameConfig.StartedAt);



GameConfig.StartingScores[0] = 50;
Console.WriteLine("Starting Scores updated: " + GameConfig.StartingScores[0]);
// Esto sí compila porque se está modificando un valor de la array y no cambiando el valor de StartingScores ya que sigue apuntando a la misma array.

// GameConfig.StartingScores = new int[2];
// No compila porque se está cambiando el valor de StartingScores y eso no está permitido porque StarintScores es static readonly.


Session session1 = new Session(1);
Session session2 = new Session(2);

Console.WriteLine("Session 1 ID: " + session1.Id);
Console.WriteLine("Session 2 ID: " + session2.Id);

// session1.Id = 99;
//error CS0191: A readonly field cannot be assigned to (except in a constructor or init-only setter of the type in which the field is defined or a variable initializer)
