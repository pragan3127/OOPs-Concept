using System;

using System.Collections;
class Employee
{
    public static void S1()
    {
        Hashtable ht = new Hashtable();
        ht.Add(1, "Aniket");
        ht.Add(2, "Abhinav");
        ht.Add(3, "ram");
        ht.Add(3.7, "rajasaheb");
        ht.Add(4, "mahi");
        ht.Add(5, null);
        ht.Add(33, "ram");
        ht.Add(44, "mahi");
        //ht.Add('c', null);



        foreach (DictionaryEntry item in ht)
        {
            Console.WriteLine(item.Key + " : " + item.Value);
        }


        SortedList list = new SortedList();
        list.Add(1, "Aniket");
        list.Add(4, "Abhinav");
        list.Add(3, "ram");
        list.Add(2, "mahi");
        //list.Add('5', null);
        Console.WriteLine(list[1]);

        foreach (DictionaryEntry item in list)
        {
            Console.WriteLine(item.Key + " : " + item.Value);
        }


    }
}