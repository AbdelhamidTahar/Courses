#include <iostream>
#include "clsMyQueue.h"
using namespace std;

int main()
{

	clsMyQueue<int> MyQueue;
	MyQueue.Push(54);
	MyQueue.Push(100);
	MyQueue.Print();

	cout << MyQueue.front() << endl;
	cout << MyQueue.back() << endl;

	cout << MyQueue.Size() << endl;

	MyQueue.pop();

	MyQueue.Print();

	return 0;
}