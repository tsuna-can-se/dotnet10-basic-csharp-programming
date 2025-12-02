namespace PropertySample;

public class Employee
{
    public int Age
    {
        get { return field; }
        set
        {
            if (value < 0)
            {
                field = 0;
            }
            else
            {
                field = value;
            }
        }
    }
}
