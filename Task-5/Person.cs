using System;

namespace Task_5;

public class Person
{
    public string Name {get; set;} = "";
    
    public string Address {get; set;} = "";

    public Person (string name,string address)
    {
        Name = name;
        Address = address;
    }

    public void GetName()
    {
        
    }
}
