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

    clsDblLinkedList<int>::Node* N1 = MydblLinkedList.Find(2);

    if (N1 != NULL)
        cout << "\nNode with value 2 is Found :-)\n";
    else
        cout << "\nNode Is not found :-(\n";


    MydblLinkedList.InsertAfter(N1, 500);
    cout << "_____________________________________\n";
    cout << "\nAfter Inserting 500 after 2:\n";
    MydblLinkedList.PrintList();
    cout << "Size is: " << MydblLinkedList.size() << endl;
    cout << "_____________________________________\n";


    MydblLinkedList.InsertAtEnd(700);
    cout << "_____________________________________\n";
    cout << "\nAfter Inserting 700 at end:\n";
    MydblLinkedList.PrintList();
    cout << "Size is: " << MydblLinkedList.size() << endl;
    cout << "_____________________________________\n";



    clsDblLinkedList<int>::Node* N2 = MydblLinkedList.Find(4);
    MydblLinkedList.DeleteNode(N2);
    cout << "_____________________________________\n";
    cout << "\nAfter Deleting 4:\n";
    MydblLinkedList.PrintList();
    cout << "Size is: " << MydblLinkedList.size() << endl;
    cout << "_____________________________________\n";


    MydblLinkedList.DeleteFirstNode();
    cout << "_____________________________________\n";
    cout << "\nAfter Deleting First Node:\n";
    MydblLinkedList.PrintList();
    cout << "Size is: " << MydblLinkedList.size() << endl;
    cout << "_____________________________________\n";

    cout << "_____________________________________\n";
    cout << "\nAfter Deleting Last Node:\n";
    MydblLinkedList.DeleteLastNode();
    MydblLinkedList.PrintList();
    cout << "Size is: " << MydblLinkedList.size() << endl;
    cout << "_____________________________________\n";


    system("pause>0");

}