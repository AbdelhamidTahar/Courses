#include <iostream>
#include "clsMyStack.h"
using namespace std;

int main()
{

	clsMyStack<int> MyStack;
	MyStack.push(100);
	MyStack.push(200);
	MyStack.push(300);
	MyStack.push(400);
	MyStack.push(500);
	MyStack.push(600);
	MyStack.Print();


	cout << MyStack.GetItem(1) << endl;

	MyStack.Revorse();
	MyStack.Print();

	MyStack.UpdateItem(3, 10000);
	MyStack.Print();

	MyStack.InsertAfter(0, 20000);
	MyStack.Print();

	MyStack.InsertAtFront(400000);
	MyStack.Print();

	MyStack.InsertAtBack(00000);

	MyStack.Print();

	MyStack.Clear();

	MyStack.Print();



	return 0;
}