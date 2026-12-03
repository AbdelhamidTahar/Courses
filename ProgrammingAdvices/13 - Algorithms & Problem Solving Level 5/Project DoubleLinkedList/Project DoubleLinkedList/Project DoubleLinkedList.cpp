#include <iostream>
#include "clsDblLinkedList.h"
using namespace std;



int main()
{

    clsDblLinkedList <int> MydblLinkedList;





    MydblLinkedList.InsertAtBeginning(5);
    MydblLinkedList.InsertAtBeginning(4);
    MydblLinkedList.InsertAtBeginning(3);
    MydblLinkedList.InsertAtBeginning(2);
    MydblLinkedList.InsertAtBeginning(1);
    
    cout << "_____________________________________\n";
    cout << "\nLinked List Contenet:\n";
    MydblLinkedList.PrintList();
    cout << "Size is: " << MydblLinkedList.size() << endl;

    cout << "_____________________________________\n";


    MydblLinkedList.Reverse();


    cout << "_____________________________________\n";
    cout << "\nLinked List Contenet After Revors:\n";
    MydblLinkedList.InsertAtEnd(00);
    MydblLinkedList.PrintList();
    cout << "Size is: " << MydblLinkedList.size() << endl;
    cout << "_____________________________________\n";



    cout << MydblLinkedList.GetItem(100) << endl;
 

    system("pause>0");

}