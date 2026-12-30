
public struct Point {
    private int _x;
    private int _y;

    private int X { 
        get {
            return _x;
        }
        set { _x = value; }
    }
    private int Y { 
        get {
            return _y;
        }
        set { _y = value; }
    }

    public Point(int x, int y) {
        X = x;
        Y = y;
    }
}