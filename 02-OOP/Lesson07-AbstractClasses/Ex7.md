# Lesson 7: Abstract Classes

## Ejercicio: Character abstracto y ataques

### Objetivo
Entender qué es una Abstract Class, en qué se diferencia un método `abstract` de uno `virtual`, y cuándo elegir una Abstract Class o una Interface.

### Instrucciones
1. Copia `Lesson06-Interfaces/` a `Lesson07-AbstractClasses/` y cambia el Namespace y el RootNamespace a `Lesson07`.
2. Declara `Character` como `public abstract class`.
3. Añade a `Character` un método abstracto `public abstract int GetAttackPower();` (sin cuerpo).
4. Implementa `GetAttackPower` con `override` en las clases hijas: `Player` devuelve `12` y `Enemy` devuelve `8`.
5. Añade a `Character` un método normal (no abstracto) `public string Attack(IDamageable target)` que llame a `target.TakeDamage(GetAttackPower())` y devuelva `Name + " attacks for " + GetAttackPower()`.
6. Sustituye el contenido de `Program.cs`:
   - Crea Hero, Slime y un `Crate` como en Lesson 6 (con `Initialize()` en Hero y Slime).
   - Escribe `Character test = new Character();`, compila, anota el error que aparece y luego comenta esa línea.
   - Hero ataca a Slime, Slime ataca a Hero y Hero ataca al `Crate`. Después de cada ataque, imprime el texto que devuelve `Attack` y luego el `GetStatus()` del objetivo.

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
1. ¿Qué error da `new Character()` y por qué tiene sentido que no se pueda crear un `Character` "genérico"?

El error que da es "Cannot create an instance of the abstract type or interface Character" y tiene sentido no se puede instanciar un objeto de una clase abstracta porque un Character genérico no sabría qué devolver en el método GetAttackPower ya que no tiene cuerpo. Solo un Player o un Enemy lo saben porque ellos sí tienen un cuerpo para ese método.

2. ¿Qué diferencia hay entre un método `abstract` y uno `virtual`? ¿Qué pasa si `Enemy` no implementa `GetAttackPower`?

Un método virtual indica que puede ser sobreescrita con la palabra clave "override" en una clase hija y un método abstract no contiene código y obliga a que las clases hijas lo implementen.

Si Enemy no implementa GetAttackPower no compila porque Character obliga a que sus clases hijas implementen dicho método porque es abstracto.

3. `Attack` recibe un `IDamageable`, no un `Character`. ¿Qué te permite eso?

Porque Attack sirve para atacar cualquier cosa que implemente la interface IDamageable y no solo Characters.

4. ¿Cuándo usarías una Abstract Class y cuándo una Interface? Piensa en por qué `Crate` no podría heredar de `Character` pero sí implementar `IDamageable`.

Usaría un Abstract Class cuando necesite obligar que las clases hijas implementen métodos mediante la creación de métodos abstractos en la clase abstracta y una Interface cuando necesite establecer un contrato de métodos que debe tener una clase. Y porque una clase abstracta se usa para definar una entidad, en este caso la de Player y Enemy y una interface decide lo que pueden hacer. Por ejemplo, IDamagable indica que es una interface para recibir daño pero no tiene porqué estar relacionada con un Character como Player o Enemy ya que Crate también puede recibir daño y no es un Character.