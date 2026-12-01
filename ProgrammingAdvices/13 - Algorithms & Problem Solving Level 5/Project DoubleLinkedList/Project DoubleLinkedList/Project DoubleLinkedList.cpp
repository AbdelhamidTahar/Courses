#include <iostream>
#include "clsDblLinkedList.h"
using namespace std;



int main()
{

    clsDblLinkedList <int> MydblLinkedList;

    if (MydblLinkedList.IsEmpty())
        cout << "Yes Is Empty\n";
    else
        cout << "No is Not Empty\n";

    MydblLinkedList.Clear();
    cout << "Size After clear is: " << MydblLinkedList.size() << endl;

    MydblLinkedList.InsertAtBeginning(5);
    MydblLinkedList.InsertAtBeginning(4);
    MydblLinkedList.InsertAtBeginning(3);
    MydblLinkedList.InsertAtBeginning(2);
    MydblLinkedList.InsertAtBeginning(1);
    
    cout << "_____________________________________\n";
    cout << "\nLinked List Contenet:\n";
    MydblLinkedList.PrintList();
    cout << "Size is: " << MydblLinkedList.size() << endl;
    MydblLinkedList.Clear();
    cout << "Size After clear is: " << MydblLinkedList.size() << endl;
    cout << "_____________________________________\n";

    if (MydblLinkedList.IsEmpty())
        cout << "Yes Is Empty\n";
    else
        cout << "No is Not Empty\n";


    system("pause>0");

}