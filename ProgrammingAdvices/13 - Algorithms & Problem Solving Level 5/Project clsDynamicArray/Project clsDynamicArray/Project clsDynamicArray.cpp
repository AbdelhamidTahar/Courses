#include <iostream>
#include "clsDynamicArray.h"

using namespace std;

int main()
{

	clsDynamicArray<int> MyDynamicArray(99);
	cout << MyDynamicArray.Size() << endl;

}