namespace character;

public abstract class Character : IDamagable {
    private int _health;

    public int Health {
        get { return _health; }
        protected set {
            Console.WriteLine(_health - value);
            _health -= _health - value > 0 ? _health - value : _health;
        }
    }

    private string? _name;

    public string? Name {
        get { return _name; }
        private set { _name = value; }
    }
    public bool IsAlive => Health > 0;

    public static int Amount = 0;

    public Character(int health, string name) {
        _health = health;
        _name = name;
        Amount++;
    }

    public abstract void TakeDamage(int amount);

    public virtual void DoesDamage(IDamagable damagable, int amount) {
        damagable.TakeDamage(amount);
    }
}