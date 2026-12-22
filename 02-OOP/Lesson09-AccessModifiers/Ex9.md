# Lesson 9: Access Modifiers and Properties

## Ejercicio: proteger los datos de tus clases

### Objetivo
Controlar quién puede leer y quién puede cambiar los datos de cada clase, usando access modifiers (`public`, `private`, `protected`) y properties con `private set` y `protected set`.

### Instrucciones
1. Parte de una copia de `Lesson08-Constructors` llamada `Lesson09-AccessModifiers`, con el namespace `Lesson09`.
2. En `Character`, cambia el constructor a `protected Character(string name, int health)`.
3. En `Character`, convierte los fields en properties:
   - `Name` pasa a `public string Name { get; private set; } = "";`
   - `Health` pasa a `public int Health { get; protected set; }`
4. En `Player`, `Armor` pasa a `public int Armor { get; private set; }`.
5. En `Crate`, `Durability` pasa a `public int Durability { get; private set; }`.
6. Opcional: los fields privados `AttackPower` de `Player` y `Enemy` están en PascalCase. Por convención, un field privado se escribe en camelCase: `attackPower`.
7. En `Program.cs`, añade estas líneas, compila, anota cada error en `Ex9.md` y luego coméntalas:
   - `hero.Health = 999;`
   - `hero.Name = "Other";`
   - `Console.WriteLine(hero.AttackPower);`
8. Comprueba que el combate sigue dando el mismo resultado que en el Lesson 8.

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
1. ¿Qué diferencia hay entre un field público y una property con `{ get; private set; }`?

Un field público permite el completo acceso al field desde fuera de la clase ya sea por herencia o por instanciar un objeto de la clase. Una property con get y private set indica que dicha property solo permite obtener su valor pero no cambiarlo a excepción de hacerlo dentro de su propia clase.

2. `Character` ya es abstracta, así que nadie puede hacer `new Character(...)`. ¿Qué aporta entonces que su constructor sea `protected`?

Aporta que solo las clases que heredan de Character puedan usarlo. Eso es lo que significa protected, que es un Access Modifier que indica que solo las clases hijas pueden usarlo.

3. ¿Por qué `Health` necesita `{ get; protected set; }` y no `{ get; private set; }`? Prueba a cambiarlo a `private set` y mira qué pasa con `Player.Heal`.

Health necesita {get; protected set; } porque interesa que se pueda obtener su valor fuera donde sea pero que solo lo pueda modificar una clase hija y la propia clase a la que pertenece, por ejemplo, la de Player porque tiene un método llamado Heal que usa el field Health de Character.

4. ¿Qué error da cada una de las tres líneas del paso 7, y por qué?

error CS0272: The property or indexer 'Character.Health' cannot be used in this context because the set accessor is inaccessible

Indica que no se puede usar Character.Health porque no es accesible. Eso es debido a que en la linea 17 de Program tenemos hero.Health = 999; y ahí estamos intentando modificar el valor de la property Health de hero cosa que no podemos porque indicamos en la clase Character que el set de esa property es protected, haciendo así que solo se pueda cambiar el valor en las clases hijas y program no es una clase hija de Character.

error CS0272: The property or indexer 'Character.Name' cannot be used in this context because the setaccessor is inaccessible

Aquí el problema es similar pero esta vez es porque la property Name de Character tiene su set en private y eso significa que no se puede el valor fuera de la propia clase Character y como vemos en la linea 18 de Program, estamos intentando hacerlo.

error CS0122: 'Player.attackPower' is inaccessible due to its protection level

El mismo problema de accesibilidad. En Program se está intentando acceder al valor de attackPower de Player y ese field está en private haciendo que no se pueda leer o modificar desde fuera de Player tal y como se está intentando hacer en la línea 19 de Program.

### Repaso
1. ¿Qué significa que una clase sea `partial`, y pueden estar sus partes en archivos distintos?

Significa que vamos a "fraccionar" una misma clase en múltiples ficheros y sí pueden estar sus partes en archivos distintos.

2. ¿Qué imprime este código si se compila sin definir `DEBUG`?

```csharp
#if DEBUG
Console.WriteLine("Debug mode");
#else
Console.WriteLine("Release mode");
#endif
```

Si se compila sin definiar DEBUG, se imprimiría solo Release mode.

3. Encuentra el error:

```csharp
public abstract class Shape {
    public abstract double GetArea();
}

public class Square : Shape {
    public double Side = 2;
}
```

El error sería que Square no está creando el método GetArea que Shape le está forzando a crear porque Shape es una clase abstracta y su método GetArea() también. Para arréglarlo, se tendría que hacer lo siguiente:

```csharp
public abstract class Shape {
    public abstract double GetArea();
}

public class Square : Shape {
    public double Side = 2;

    public override double GetArea() {
        // Code
    }
}
```