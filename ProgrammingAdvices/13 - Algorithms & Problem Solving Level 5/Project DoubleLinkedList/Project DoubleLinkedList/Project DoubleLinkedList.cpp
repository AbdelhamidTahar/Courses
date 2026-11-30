#include <iostream>
#include "clsDblLinkedList.h"
using namespace std;



int main()
{


	clsDblLinkedList <int>MyFirstDoubleLinkedList;
	MyFirstDoubleLinkedList.InsertAtBeginning(16);
	MyFirstDoubleLinkedList.InsertAtBeginning(26);
	MyFirstDoubleLinkedList.InsertAtBeginning(36);
	MyFirstDoubleLinkedList.InsertAtBeginning(46);
	MyFirstDoubleLinkedList.InsertAtBeginning(56);
	MyFirstDoubleLinkedList.InsertAtBeginning(66);
	MyFirstDoubleLinkedList.InsertAtBeginning(76);
	cout << "____________________________________________________\n";
	MyFirstDoubleLinkedList.PrintList();
	cout << "____________________________________________________\n";

	
	
	
	clsDblLinkedList <string>MySecondDoubleLinkedList;
	MySecondDoubleLinkedList.InsertAtBeginning("hh1");
	MySecondDoubleLinkedList.InsertAtBeginning("hh2");
	MySecondDoubleLinkedList.InsertAtBeginning("hh3");
	MySecondDoubleLinkedList.InsertAtBeginning("hh4");
	MySecondDoubleLinkedList.InsertAtBeginning("hh5");
	MySecondDoubleLinkedList.InsertAtBeginning("hh6");
	MySecondDoubleLinkedList.InsertAtBeginning("hh7");
	cout << "____________________________________________________\n";
	MySecondDoubleLinkedList.PrintList();
	cout << "____________________________________________________\n";


	return 0;
}