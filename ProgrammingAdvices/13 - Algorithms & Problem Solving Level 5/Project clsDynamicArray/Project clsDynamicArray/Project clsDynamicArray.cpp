#include <iostream>
#include "clsDynamicArray.h"

using namespace std;

int main()
{

    clsDynamicArray <int> MyDynamicArray(5);

    MyDynamicArray.SetItem(0, 10);
    MyDynamicArray.SetItem(1, 20);
    MyDynamicArray.SetItem(2, 30);
    MyDynamicArray.SetItem(3, 40);
    MyDynamicArray.SetItem(4, 50);

    MyDynamicArray.PrintList();



    cout << endl;

    if (MyDynamicArray.InsertAt(100, 9090))
    {
        cout << "insert is done\n";
        MyDynamicArray.PrintList();
    }
    else
    {
        cout << "insert is't done\n";
        MyDynamicArray.PrintList();
    }

    system("pause>0");

 
}