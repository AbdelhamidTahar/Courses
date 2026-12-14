using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Runtime.InteropServices;

interface IMyInterface
{
     void Print();
}


class clsAddrees: IMyInterface
{
    // Data Members.
    string _Country;
    string _City;
    string _PostalCode;
    string _Region;
    string _State;
    string _Street;
    string _NumberOfHome;

    //Property.
   public string Country
    {
        set { _Country = value; }
        get { return _Country; }
    }
   public string City
    {
        set { _City = value; }
        get { return _City; }
    }
   public string PostalCode
    {
        set { _PostalCode = value; }
        get { return _PostalCode; }
    }
   public string Region
    {
        set { _Region = value; }
        get { return _Region; }
    }
   public string State
    {
        set { _State = value; }
        get { return _State; }
    }
   public string Street
    {
        set { _Street = value; }
        get { return _Street; }
    }
   public string NumberOfHome
    {
        set { _NumberOfHome = value; }
        get { return _NumberOfHome; }
    }

    //Constranger.
   public clsAddrees(string country, string City, string PostalCode,
        string Region, string State, string Street, string NumberOfHome)
    {
        _Country = country;
        _City = City;
        _PostalCode = PostalCode;
        _Region = Region;
        _State = State;
        _Street = Street;
        _NumberOfHome = NumberOfHome;
    }

    public void Dispose()
    {

    }

    public static void PrintAddressCard(clsAddrees card)
    {
        Console.WriteLine("============================================");
        Console.WriteLine("\t\t Adrees Card");
        Console.WriteLine("============================================");

        Console.WriteLine("Country:      " + card.Country);
        Console.WriteLine("City:         " + card.City);
        Console.WriteLine("PostalCode:   " + card.PostalCode);
        Console.WriteLine("Region:       " + card.Region);
        Console.WriteLine("State:        " + card.State);
        Console.WriteLine("Street:       " + card.Street);
        Console.WriteLine("NumberOfHome: " + card.NumberOfHome);

        Console.WriteLine("============================================");

    }

    public virtual void Print()
    {
        PrintAddressCard(this);
    }
}



//===================================
  class clsPerson: clsAddrees
{
    //Data Members.
    string _FirstName;
    string _LastName;
    short _Age;
    bool _Sex;
    string _PhoneNumber;
    string _Email;
    
    //Protertys
    public string FirsName
    {
        set { _FirstName = value; }
        get { return _FirstName; }
    }
    public string Lastname
    {
        set { _LastName = value; }
        get { return _LastName; }
    }
    public short Age
    {
        set { _Age = value; }
        get { return _Age; }
    }
    public bool Sex
    {
        set { _Sex = value; }
        get { return _Sex; }
    }
    public string PhoneNumber
    {
        set { _PhoneNumber = value; }
        get { return _PhoneNumber; }
    }
    public string Email
    {
        set { _Email = value; }
        get { return _Email; }
    }

    public clsPerson
        (string firstName, string lastName, short age, bool sex, string phoneNumber, string email,
        string country, string City, string PostalCode,
        string Region, string State, string Street, string NumberOfHome)
        :base(country,City,PostalCode,Region,State,Street,NumberOfHome)
    {
        _FirstName = firstName;
        _LastName = lastName;
        _Age = age;
        _Sex = sex;
        _PhoneNumber = phoneNumber;
        _Email = email;
    }

    public void Dispose()
    {

    }
    public static void PrintPersonCard(clsPerson card)
    {
        Console.WriteLine("============================================");
        Console.WriteLine("\t\t Person Card");
        Console.WriteLine("============================================");

        Console.WriteLine("First Name:   " + card._FirstName);
        Console.WriteLine("Last name:    " + card._LastName);
        Console.WriteLine("Age:          " + card._Age);
        Console.WriteLine("Sex:          " + card._Sex);
        Console.WriteLine("Phone Number: " + card._PhoneNumber);
        Console.WriteLine("Email:        " + card._Email);

        Console.WriteLine("Country:      " + card.Country);
        Console.WriteLine("City:         " + card.City);
        Console.WriteLine("PostalCode:   " + card.PostalCode);
        Console.WriteLine("Region:       " + card.Region);
        Console.WriteLine("State:        " + card.State);
        Console.WriteLine("Street:       " + card.Street);
        Console.WriteLine("NumberOfHome: " + card.NumberOfHome);

        Console.WriteLine("============================================");

    }

    public override void Print()
    {
        PrintPersonCard(this);
    }
    public struct test
    {
        public test(int y)
        {
            x = y;
        }
        public readonly int x;
    }

}

class clsEmpleeye:clsPerson
{
    private string _Title;
    private string _Description;

    public string Title
    {
        set {  _Title = value; }
        get { return _Title; }
    }

    public string Description
    {
        set { _Description = value; }
        get { return _Description; }
    }
    public clsEmpleeye(string title, string description,
        string firstName, string lastName, short age, bool sex, string phoneNumber, string email,
        string country, string City, string PostalCode,
        string Region, string State, string Street, string NumberOfHome)
        :
        base
        (firstName,  lastName,  age,  sex,  phoneNumber,  email,
         country,  City,  PostalCode,
         Region,  State,  Street,  NumberOfHome)
    {
        _Title = title;
        _Description = description;
    }

    static public void PrintEmpleeyeCard(clsEmpleeye Empleeye)
    {
        Console.WriteLine("============================================");
        Console.WriteLine("\t\t Empleeye Card");
        Console.WriteLine("============================================");

        Console.WriteLine("First Name:   " + Empleeye.FirsName);
        Console.WriteLine("Last name:    " + Empleeye.Lastname);
        Console.WriteLine("Age:          " + Empleeye.Age);
        Console.WriteLine("Sex:          " + Empleeye.Sex);
        Console.WriteLine("Phone Number: " + Empleeye.PhoneNumber);
        Console.WriteLine("Email:        " + Empleeye.Email);
                                             
        Console.WriteLine("Country:      " + Empleeye.Country);
        Console.WriteLine("City:         " + Empleeye.City);
        Console.WriteLine("PostalCode:   " + Empleeye.PostalCode);
        Console.WriteLine("Region:       " + Empleeye.Region);
        Console.WriteLine("State:        " + Empleeye.State);
        Console.WriteLine("Street:       " + Empleeye.Street);
        Console.WriteLine("NumberOfHome: " + Empleeye.NumberOfHome);

        Console.WriteLine("============================================");


    }

    public override void Print()
    {
        PrintEmpleeyeCard(this);
    }

}

namespace Mian
{
    internal class Program
    {
        public enum Days
        {
            Sunday,
            Monday,
            Tuesday,
            Wednesday,
            Thursday,
            Friday,
            Saturday
        }

        static void Main()
        {

            


            clsEmpleeye P1 = new clsEmpleeye
                ("CEO", "Manager" ,"ABDELHAMID", "TAHAR", 24, true, "+213555174615", "taharabdalhamid12@gmail.com",
                "ALGERIA", "TEBESSA", "12000", "5", "A", "Air Port Street", "1244ZPK");

            P1.Print();
             
            clsPerson Prs = P1;
            Prs.Print();

            clsPerson[] Persones = new clsPerson[100];
            for (int i = 0; i < 99; i++)
            {
                Persones[i] = P1;
            }

            for (int i = 0; i < 99; i++)
            {
                Persones[i].Print();
            }

        }
    }
}