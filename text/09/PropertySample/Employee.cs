namespace PropertySample;

public class Employee
{
    public int Age
    {
        get { return field; }
        set { field = value < 0 ? 0 : value; }
    }
}
