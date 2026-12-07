#include <iostream>
#include "clsMyQueueArr.h"
using namespace std;

int main()
{

	clsMyQueueArr<int> MyQueue;
	MyQueue.push(100);
	MyQueue.push(200);
	MyQueue.push(300);
	MyQueue.push(400);
	MyQueue.push(500);
	MyQueue.push(600);
	MyQueue.Print();
	cout << endl;

	cout << MyQueue.GetItem(1) << endl;

	MyQueue.Reverse();
	MyQueue.Print();
	cout << endl;

	MyQueue.UpdateItem(3, 10000);
	MyQueue.Print();
	cout << endl;

	MyQueue.InsertAfter(0, 20000);
	MyQueue.Print();
	cout << endl;

	MyQueue.InsertAtFront(400000);
	MyQueue.Print();
	cout << endl;

	MyQueue.InsertAtBack(00000);
	MyQueue.Print();
	cout << endl;

	MyQueue.Clear();

	MyQueue.Print();

	return 0;
}