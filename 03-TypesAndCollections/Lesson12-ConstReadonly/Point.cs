
public struct Point {
    private int _x;
    private int _y;

    public int X { 
        get {
            return _x;
        }
        private set { _x = value; }
    }
    public int Y { 
        get {
            return _y;
        }
        private set { _y = value; }
    }

    public Point(int x, int y) {
        X = x;
        Y = y;
    }
}