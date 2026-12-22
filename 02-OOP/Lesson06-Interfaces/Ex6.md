# Lesson 6: Interfaces

## Ejercicio: IDamageable, IHealable y Crate

### Objetivo
Entender una Interface como contrato, ver que una clase puede implementar varias interfaces (aunque solo herede de una clase) y usar Polymorphism a través de un `IDamageable[]`.

### Instrucciones
1. Copia el proyecto de Lesson 5 a `Lesson06-Interfaces/` y cambia el Namespace a `Lesson06` (también el RootNamespace del `.csproj`).
2. Crea `IDamageable.cs` con una `public interface IDamageable` que declare `void TakeDamage(int amount)` y `string GetStatus()`.
3. Haz que `Character` implemente `IDamageable`. Los métodos ya existen, así que solo tienes que añadir la Interface a la declaración de la clase.
4. Crea `Crate.cs` con un `public class Crate : IDamageable` (no hereda de `Character`) que tenga un campo `public int Durability = 20`, un `TakeDamage` que reste a `Durability` sin dejar que baje de `0`, y un `GetStatus` que devuelva `"Crate: " + Durability + " HP"`.
5. Crea `IHealable.cs` con una `public interface IHealable` que declare `void Heal(int amount)`. Haz que `Player` la implemente, además de seguir heredando de `Character`: `public class Player : Character, IHealable`. `Heal` debe sumar `amount` a `Health`.
6. En `Program.cs`:
   - Crea el `Player` "Hero", el `Enemy` "Slime" y un `Crate`, y llama a `Initialize()` solo en el `Player` y el `Enemy`.
   - Pon los tres en un array `IDamageable[]` y, con un `foreach`, llama a `TakeDamage(10)` y luego imprime `GetStatus()` de cada uno.
   - Después del `foreach`, llama a `Heal(5)` del `Player` (puedes hacerlo con la variable `Player` o a través de `IHealable`) e imprime otra vez su `GetStatus()`.

### Resultado esperado
```
Hero: 93 HP
Enemy Slime: 30 HP
Crate: 10 HP
Hero: 98 HP
```

### Preguntas para pensar
1. ¿Por qué `Crate` implementa `IDamageable` en lugar de heredar de `Character`?

Porque no interesa que Crate se considere un personaje teniendo así todas las características de uno pero sí que se le pueda hacer daño.

2. Si tienes `IDamageable target = new Crate();`, ¿puedes llamar `target.Heal(5)`? ¿Por qué?

Da error porque target es IDamageable y esa interface que funciona como contrato no contempla Heal como un método suyo.

3. ¿Puede una clase implementar más de una Interface? ¿Y heredar de más de una clase?

Una clase puede implementar más de una Interface pero no puede herdar de más de una clase.

4. `Enemy` no declara `IDamageable` en su propia línea. ¿Por qué entonces puedes meterlo en un `IDamageable[]`?

Porque Enemy hereda de su clase padre Character y esta sí usa la interface IDamageable.