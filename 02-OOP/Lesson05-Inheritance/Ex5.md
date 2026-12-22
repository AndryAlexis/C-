# Lesson 5: Inheritance

## Ejercicio: Character, Player y Enemy

### Objetivo
Entender la herencia (`:`), las palabras clave `virtual`, `override` y `base`, y ver el Polymorphism: al llamar un método a través de una variable de la clase base, se ejecuta la versión de la clase real del objeto.

### Instrucciones
1. Crea un proyecto de consola en `Lesson05-Inheritance/` con el Namespace `Lesson05` (y el mismo RootNamespace en el `.csproj`).
2. En `Character.cs`, declara un `public class Character` con:
   - Los campos `public string Name` y `public int Health`.
   - Un método `public virtual void Initialize()` que asigne `Health = 100`.
   - Un método `public virtual void TakeDamage(int amount)` que reste `amount` a `Health` y no deje que baje de `0`.
   - Un método `public virtual string GetStatus()` que devuelva `Name + ": " + Health + " HP"`.
3. En `Player.cs`, declara un `public class Player : Character` con:
   - Un campo `public int Armor`.
   - `override Initialize()`: llama a `base.Initialize()` y luego asigna `Armor = 3`.
   - `override TakeDamage(int amount)`: resta `Armor` al daño (sin dejar que el daño reducido baje de `0`) y luego llama a `base.TakeDamage` con ese valor reducido.
4. En `Enemy.cs`, declara un `public class Enemy : Character` con:
   - `override Initialize()`: llama a `base.Initialize()` y luego asigna `Health = 40`.
   - `override GetStatus()`: devuelve `"Enemy " + base.GetStatus()`.
5. En `Program.cs`:
   - Crea un `Player` con `Name = "Hero"` y un `Enemy` con `Name = "Slime"`.
   - Llama a `Initialize()` en cada uno.
   - Ponlos en un array `Character[]` y, con un `foreach`, llama a `TakeDamage(10)` y luego imprime `GetStatus()` de cada uno. Tienes que llamarlos a través del array de `Character`, no con las variables `Player` y `Enemy`, para ver el Polymorphism.

### Resultado esperado
```
Hero: 93 HP
Enemy Slime: 30 HP
```

El `Player` recibe 10 de daño menos 3 de `Armor`, así que pierde 7 y queda en 93. El `Enemy` empieza en 40, pierde 10 y queda en 30.

### Preguntas para pensar
1. Si en `Player.Initialize()` te olvidas de llamar a `base.Initialize()`, ¿qué valor tendrá `Health` después de `Initialize()` y por qué?

Si me olvido de llamar a base.Initialize() en Player.Initialize(), el valor que tendrá Health después de Initialize() sería 0 porque la clase base no inicializa el parámetro de clase Health así que el valor por defecto de un int en C#, si eso pasa, es de 0.

2. ¿Por qué el método de la clase base tiene que ser `virtual` para poder hacer `override` en la hija?

Porque "virtual" indica que ese método puede ser sobreescrito. Sin eso, override no podría sobreescribir al método padre.

3. Si tienes `Character fighter = new Player();` y llamas `fighter.TakeDamage(10)`, ¿qué versión se ejecuta, la de `Character` o la de `Player`? ¿Por qué?

Si tengo "Character fighter = new Player();" y llamo a "figther.TakeDamage(10);" la versión que se ejecutaría sería la de Player porque estoy inicializando el valor de fighter con Player usando polimorfismo.

4. ¿Puede `Player` heredar al mismo tiempo de `Character` y de otra clase? ¿Y cuándo preferirías un Extension Method en lugar de herencia?

Sí, C# permite herencia múltiple.
Preferiría un Extension Method cuando no necesito controlar estados, solo los métodos de un tipo o clase sin la necesidad de modificarlos directamente.