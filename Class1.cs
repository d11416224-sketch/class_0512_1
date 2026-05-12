using System;

public interface IName
{
	void GetName();
}

public interface INumber
{
    void GetNumber();
}


public class Person : IName, INumber
{
	public void GetName()
	{

	}
    public void GetNumber()
    {

    }
}

public class Student : INumber
{
    public void GetNumber()
    {

    }
}
