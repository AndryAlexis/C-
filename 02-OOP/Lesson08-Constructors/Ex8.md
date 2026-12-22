# Lesson 8: Constructors

## Ejercicio: de Initialize() a constructores

### Objetivo
Sustituir `Initialize()` por constructores, para que cada objeto nazca ya con sus datos, y usar `: base(...)` para pasar datos de la clase hija al constructor de la clase padre.

### Instrucciones
1. Copia `Lesson07-AbstractClasses/` a `Lesson08-Constructors/` y cambia el Namespace y el RootNamespace a `Lesson08`.
2. En `Character`, elimina `Initialize()` y añade un constructor `public Character(string name, int health)` que guarde `name` en `Name` y `health` en `Health`.
3. En `Player`, elimina `Initialize()` y añade un constructor `public Player(string name) : base(name, 100)` que ponga `Armor` a `3`.
4. En `Enemy`, elimina `Initialize()` y añade un constructor `public Enemy(string name) : base(name, 40)`.
5. En `Crate`, añade un constructor `public Crate(int durability)` que guarde `durability` en `Durability`.
6. En `Program.cs`, crea los objetos así, sin llamar a `Initialize()` y sin asignar `Name` después:
   - `Player hero = new Player("Hero");`
   - `Enemy slime = new Enemy("Slime");`
   - `Crate crate = new Crate(20);`
   Mantén el mismo combate del Lesson 7.
7. Escribe `Player broken = new Player();`, compila, anota el error en `Ex8.md` y luego comenta esa línea.

### Resultado esperado
```
Hero attacks for 12
Enemy Slime: 28 HP
Slime attacks for 8
Hero: 95 HP
Hero attacks for 12
Crate: 8 HP
```

### Preguntas para pensar
1. ¿Qué ventaja tiene un constructor frente a `Initialize()`? Piensa en qué pasaría si olvidaras llamar a `Initialize()`.

La ventaja es que te obliga a pasar parámetros evitando así que te olvides de hacerlo como podría pasar al hacerlo con el método Initialize.

2. ¿Qué hace `: base(name, 100)` en el constructor de `Player`, y en qué orden se ejecutan el constructor del padre y el del hijo?

": base(name, 100)" en el constructor de Player llama al constructor de la clase que está heredando pasándole a la vez valores en sus parámetros. El orden es primero el constructor base y luego el de Player.

3. `Character` es abstracta, así que no puedes hacer `new Character(...)`. ¿Para qué sirve entonces su constructor?

Aunque Character, por ser abstracta, no pueda inicializar un objeto de su clase y pasar parámetros en su constructor, este sirve para que cualquier clase que herede de Character sí pueda hacerlo.

4. ¿Qué error da `new Player()` y por qué?

Da el siguiente error:
There is no argument given that corresponds to the required parameter 'name' of 'Player.Player(string)'

Y dice que no se le ha pasado el argumento "name" al momento de declarar el objeto, cosa que debe hacer porque lo exige su constructor.

### Repaso
1. ¿Puede una clase heredar de dos clases a la vez en C#? ¿Y puede implementar dos interfaces a la vez?

No, en C# una clase no puede heredar de 2 clases a la vez pero sí puede implementar múltiples interfaces simultaneamente.

2. Encuentra el error:
```csharp
public static class TextTools {
    public static string Shout(string text) {
        return text.ToUpper() + "!";
    }
}

Console.WriteLine("hello".Shout());
```

Una forma de arreglarlo es la siguiente:
El error es que la clase interna string no posee el método estático "Shout()" así que no se podría usar '"hello".Shout()'. Eso es otro concepto que ahora no recuerdo. Y para poder usar el método Shout() se debería hacer lo siguiente: TextTools.Shout("hello");

Otra forma sería usando Extension Methods:
Para ello se tendría que poner la palabra clase "this" justo antes de "string" en el parámetro del método Shout. Tal que así:

```csharp
public static class TextTools {
   public static string Shout(this string text) { // HERE IS THE CHANGE
      return text.ToUpper() + "!";
   }
}
```

Con ese cambio, se estaría usando Extension Methods y ahora le clase interna string aunque no tiene un nuevo método estático, el compilar lo traduce como si lo tuviera, y así parece que tiene un nuevo método estático sin la necesidad de haber tocado la clase original. Entonces ya tendría sentido hacer lo siguiente:
```csharp
Console.WriteLine("hello".Shout());
```

3. ¿Qué imprime este código?
```csharp
public static class Counter {
    public static int Value;
}

Counter.Value = 2;
Counter.Value++;
Console.WriteLine(Counter.Value);
```

Imprime 3. Esto es debido a que Value solo tiene una copia que pertenece a la clase y no a cada objeto.

Responde las preguntas y el Repaso en `Ex8.md`.