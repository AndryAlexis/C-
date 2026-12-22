
Position p1 = new Position(x: 1, y: 2);
Position p2 = p1;
p2.X = 9;
p2.Y = 12;

Console.WriteLine("p1.x = " + p1.X + " p1.y = " + p1.Y);

Unit unit1 = new Unit();
unit1.Name = "Unit 1";
Unit unit2 = unit1;
unit2.Name = "Unit 2";

Console.WriteLine("unit1.Name = " + unit1.Name);

void MoveRight(Position pos) {
    pos.X++;
}

MoveRight(p1);

Console.WriteLine("p1.X = " + p1.X);

// Se puede ver que p1.X = a 1 aún después de haber invocado MoveRight(p1) y ese sumara 1 a su X porque Position es un struct y eso significa es un value type y al pasar p1 como parámetro de MoveRight, se está pasando una copia de los datos y cada copia es independiente.

void Rename(Unit unit) {
    unit.Name = "Another name";
}

Rename(unit1);

Console.WriteLine("unit1.Name = " + unit1.Name);

//Aquí sí podemos ver que el Name de unit1 ha cambiado porque unit1 es de tipo Unit, que es una class y una class es un reference type y eso significa que las copias de la misma variable apuntan al mismo objeto.

// unit1.Position.X = 5;
// error CS1612: Cannot modify the return value of 'Unit.Position' because it is not a variable

// Porque devuelve una copia temporal de struct así que modificar la X se esa copia se perdería al instante y el compilador te lo prohibe.

unit1.Position = new Position(x: 5, unit1.Position.Y);

Console.WriteLine("unit1.Position.X = " + unit1.Position.X);

/*
¿Cuándo usar un struct y cuándo una clase?
Se usa struct para datos pequeños que representan un único valor. En este caso tenemos Posicion que representar un Vector2 con su X e Y y se usa una clase para representar una identidad, al menos en este caso
*/