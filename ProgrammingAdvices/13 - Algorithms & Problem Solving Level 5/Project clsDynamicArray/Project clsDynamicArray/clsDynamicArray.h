#pragma once
#include <iostream>
using namespace std;

template<class T>
class clsDynamicArray
{
private:
	T* _DynamicArray;
	int _Size = 0;

	bool _IsIndexInRange(int Index)
	{
		return (Index >= 0 && Index <= _Size - 1);
	}

public:
	clsDynamicArray(int LengthofArray = 0)
	{
		_DynamicArray = new T[LengthofArray];
		_Size = LengthofArray;
	}

	bool SetItem(int Index, T ItemValue)
	{
		if (!_IsIndexInRange(Index))
			return false;

		_DynamicArray[Index] = ItemValue;
		return true;

	}

	bool IsEmpty()
	{
		return (_Size == 0);
	}

	int Size()
	{
		return _Size;
	}

	void PrintList()
	{
		for (int i = 0; i <= _Size; i++)
		{
			cout << _DynamicArray[i] << " ";
		}
	}
};

