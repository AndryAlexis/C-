namespace character;

public abstract class Character : IDamagable {
    private int _health;

    public int Health {
        get { return _health; }
        protected set {
            _health = value < 0 ? 0 : value;
        }
    }

    private string? _name;

    public string? Name {
        get { return _name; }
        private set { _name = value; }
    }
    public bool IsAlive => Health > 0;

    private static int Amount = 0;

    protected Character(int health, string name) {
        _health = health;
        _name = name;
        Amount++;
    }

    public abstract void TakeDamage(int amount);

    public virtual void DoesDamage(IDamagable damagable, int amount) {
        damagable.TakeDamage(amount);
    }
}