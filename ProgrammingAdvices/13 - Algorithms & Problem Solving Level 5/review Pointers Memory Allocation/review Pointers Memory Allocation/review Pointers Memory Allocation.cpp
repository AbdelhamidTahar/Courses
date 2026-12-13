#include <iostream>
using namespace std;

void TestPionter(int*& Pointer)
{
	Pointer = new int;
	*Pointer = 555;
}


int main()
{
	int* Pointer = nullptr;

	TestPionter(Pointer);
	cout << *Pointer << endl;
	Pointer = nullptr;

	return 0;
}