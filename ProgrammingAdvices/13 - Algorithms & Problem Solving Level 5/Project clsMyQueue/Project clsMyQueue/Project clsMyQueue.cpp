#include <iostream>
#include "clsMyQueue.h"
using namespace std;

int main()
{

	clsMyQueue<int> MyQueue;
	MyQueue.push(100);
	MyQueue.push(200);
	MyQueue.push(300);
	MyQueue.push(400);
	MyQueue.push(500);
	MyQueue.push(600);
	MyQueue.Print();


	cout << MyQueue.GetItem(1) << endl;

	MyQueue.Revorse();
	MyQueue.Print();

	MyQueue.UpdateItem(3, 10000);
	MyQueue.Print();

	MyQueue.InsertAfter(0, 20000);
	MyQueue.Print();

	MyQueue.InsertAtFront(400000);
	MyQueue.Print();

	MyQueue.InsertAtBack(00000);

	MyQueue.Print();

	MyQueue.Clear();

	MyQueue.Print();

	return 0;
}