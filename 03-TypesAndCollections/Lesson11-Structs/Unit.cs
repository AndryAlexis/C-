
public class Unit {
    private string _name = "";
    public string Name {
        get => _name;
        set { _name = value; }
    }

    private Position _position;
    public Position Position {
        get => _position;
        set { _position = value; }
    }
}