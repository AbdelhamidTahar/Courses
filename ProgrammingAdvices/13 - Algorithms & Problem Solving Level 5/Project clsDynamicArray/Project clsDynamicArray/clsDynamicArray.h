#pragma once
#include <iostream>
using namespace std;

template<class T>
class clsDynamicArray
{
private:

	int _Size = 0;

	bool _IsIndexInRange(int Index)
	{
		return (Index >= 0 && Index <= _Size - 1);
	}
protected:
	T* OriginalArray;
public:
	clsDynamicArray(int Size = 0)
	{
		if (Size < 0)
			Size = 0;

		_Size = Size;
		OriginalArray = new T[_Size];
		
	}

	~clsDynamicArray()
	{
		delete[] OriginalArray;
	}

	bool SetItem(int Index, T Value)
	{
		if (!_IsIndexInRange(Index))
			return false;

		OriginalArray[Index] = Value;
		return true;

	}

	bool IsEmpty()
	{
		return (_Size == 0 ? true : false);
	}

	int Size()
	{
		return _Size;
	}

	void PrintList()
	{
		for (int i = 0; i <= _Size-1; i++)
		{
			cout << OriginalArray[i] << " ";
		}
	}

	void Resize(int NewLengthOfArray)
	{
		if (NewLengthOfArray < 0)
			return;

		if (NewLengthOfArray == 0)
		{
			delete[] OriginalArray;
			OriginalArray = NULL;
			_Size = NewLengthOfArray;
			return;
		}

		T* NewOriginalArray = new T [NewLengthOfArray];
		for (int i = 0; i <= NewLengthOfArray - 1; i++)
		{
			if (_IsIndexInRange(i))
				NewOriginalArray[i] = OriginalArray[i];
			else
				break;
		}

		delete[] OriginalArray;
		OriginalArray = NewOriginalArray;
		NewOriginalArray = NULL;
		_Size = NewLengthOfArray;
	}
};

