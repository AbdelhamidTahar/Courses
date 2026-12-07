#include <iostream>
#include "clsMyStackArr.h"
using namespace std;

int main()
{

	clsMyStackArr<int> MyStack;
	MyStack.push(100);
	MyStack.push(200);
	MyStack.push(300);
	MyStack.push(400);
	MyStack.push(500);
	MyStack.push(600);
	MyStack.Print();
	cout << endl;

	cout << MyStack.GetItem(1) << endl;

	MyStack.Reverse();
	MyStack.Print();
	cout << endl;

	MyStack.UpdateItem(3, 10000);
	MyStack.Print();
	cout << endl;

	MyStack.InsertAfter(0, 20000);
	MyStack.Print();
	cout << endl;

	MyStack.InsertAtFront(400000);
	MyStack.Print();
	cout << endl;

	MyStack.InsertAtBack(00000);

	MyStack.Print();
	cout << endl;

	MyStack.Clear();

	MyStack.Print();
	cout << endl;


	return 0;
}