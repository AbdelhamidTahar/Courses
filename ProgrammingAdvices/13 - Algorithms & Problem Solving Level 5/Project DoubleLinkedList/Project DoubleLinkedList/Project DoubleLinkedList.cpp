#include <iostream>
#include "clsDblLinkedList.h"
using namespace std;


int main()
{
	clsDblLinkedList <int>MyFirstDoubleLinkedList;
	MyFirstDoubleLinkedList.InsertInsertAtBeginning(16);
	MyFirstDoubleLinkedList.InsertInsertAtBeginning(26);
	MyFirstDoubleLinkedList.InsertInsertAtBeginning(36);
	MyFirstDoubleLinkedList.InsertInsertAtBeginning(46);
	MyFirstDoubleLinkedList.InsertInsertAtBeginning(56);
	MyFirstDoubleLinkedList.InsertInsertAtBeginning(66);
	MyFirstDoubleLinkedList.InsertInsertAtBeginning(76);
	cout << "____________________________________________________\n";
	MyFirstDoubleLinkedList.Print();
	cout << "____________________________________________________\n";


	
	
	clsDblLinkedList <string>MySecondDoubleLinkedList;
	MySecondDoubleLinkedList.InsertInsertAtBeginning("hh1");
	MySecondDoubleLinkedList.InsertInsertAtBeginning("hh2");
	MySecondDoubleLinkedList.InsertInsertAtBeginning("hh3");
	MySecondDoubleLinkedList.InsertInsertAtBeginning("hh4");
	MySecondDoubleLinkedList.InsertInsertAtBeginning("hh5");
	MySecondDoubleLinkedList.InsertInsertAtBeginning("hh6");
	MySecondDoubleLinkedList.InsertInsertAtBeginning("hh7");
	cout << "____________________________________________________\n";
	MySecondDoubleLinkedList.Print();
	cout << "____________________________________________________\n";


	return 0;
}