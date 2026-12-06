#include <iostream>
#include "clsDynamicArray.h"

using namespace std;

int main()
{

	clsDynamicArray<int> MyDynamicArray(1);
	cout << MyDynamicArray.Size() << endl;

	MyDynamicArray.PrintList();
	cout << endl;
	MyDynamicArray.Resize(0);
	cout << endl;
	MyDynamicArray.PrintList();
	cout << endl;
	cout << MyDynamicArray.IsEmpty();

}