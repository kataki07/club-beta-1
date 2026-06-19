class Person
{

    public virtual int salary(int count)
    {
        int presult = 0;
        return presult;
    }

    private string name;
    private string id;
    private string phoneNumber;

    public string Name
    {
        get { return name; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                name = "no name";
            else
                name = value;
        }
    }

    public string Id
    {
        get { return id; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                id = "no id";
            else
                id = value;
        }
    }

    public string PhoneNumber
    {
        get { return phoneNumber; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                phoneNumber = "no phone";
            else
                phoneNumber = value;
        }
    }
}

class coach : Person
{
    public override int salary(int count)
    {
        int cresult = -20000000 * count;
        return cresult;
    }
}

class member : Person
{
    public override int salary(int count)
    {
        int mresult = 2000000 * count;
        return mresult;
    }
}

class normal_member : member
{

}

class vip_member : member
{
    public override int salary(int count)
    {
        int mresult = 2000000 * count + 1000000;
        return mresult;
    }
}