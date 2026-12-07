#pragma once
#include <iostream>
using namespace std;

template<class T>
class clsDynamicArray
{
private:

	int _Size = 0;
	T* _TempArray;
	bool _IsIndexInRange(int Index)
	{
		return (Index >= 0 && Index <= _Size - 1);
	}
	void _InsertElementInEmptyArray(T Value)
	{
		Resize(1);
		OriginalArray[0] = Value;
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
		for (int i = 0; i < _Size; i++)
		{
			cout << OriginalArray[i] << " ";
		}
	}

	void Resize(int NewSize)
	{
		if (NewSize < 0)
			_Size = 0;

		if (NewSize < _Size)
			_Size = NewSize;

		_TempArray = new T [NewSize];

		for (int i = 0; i < _Size; i++)
		{
			_TempArray[i] = OriginalArray[i];
		}
		_Size = NewSize;
		delete[] OriginalArray;
		OriginalArray = _TempArray;

	}

	T GetItem(int Index)
	{
		if (!_IsIndexInRange(Index))
			//return Defulte Value Of Type "T".
			return T();


		return OriginalArray[Index];
	}

	void Reverse()
	{
		_TempArray = new T [_Size];
		int Count = 0;
		for (int i = _Size - 1; i >= 0; i--)
		{
			_TempArray[Count] = OriginalArray[i];
			Count++;
		}
		delete[] OriginalArray;
		OriginalArray = _TempArray;
	}

	void Clear()
	{
		_Size = 0;
		_TempArray = new T[0];
		delete[] OriginalArray;
		OriginalArray = _TempArray;


		// MY CODE
		//delete[] OriginalArray;
		//OriginalArray = nullptr;
		//_Size = 0;
	}

	bool DeleteItemAt(int Index)
	{
		if (!_IsIndexInRange(Index))
			return false;

		_Size--;
		_TempArray = new T[_Size];

		for (int i = 0; i < Index; i++)
		{
		  _TempArray[i] = OriginalArray[i];
		}

		for (int i = Index + 1; i < _Size + 1; i++)
		{
			_TempArray[i - 1] = OriginalArray[i];
		}

		delete[] OriginalArray;
		OriginalArray = _TempArray;
		_TempArray = nullptr;
		return true;
	}

	void DeleteFirstItem()
	{
		DeleteItemAt(0);
	}

	void DeleteLastItem()
	{
		DeleteItemAt(_Size - 1);
	}

	int Find(T value)
	{
		for (int i = 0; i < _Size; i++)
		{
			if (OriginalArray[i] == value)
				return i;
		}
		return -1;
	}

	bool DeleteItem(T value)
	{
		int Index= Find(value);
		if (Index == -1)
			return false;

		DeleteItemAt(Index);
		return true;
	}

	bool InsertAt(int Index, T Value)
	{
		if (!_IsIndexInRange(Index))
			return false;

		_Size++;
		_TempArray =  new T [_Size];


		for (int i = 0; i < Index; i++)
		{
	    	_TempArray[i] = OriginalArray[i];
		}

		_TempArray[Index] = Value;

		for (int i = Index; i < _Size-1; i++)
		{
			_TempArray[i + 1] = OriginalArray[i];
		}

		delete [] OriginalArray;
		OriginalArray = _TempArray;
		return true;
	}

	bool InsertBefore(int Index, T Value)
	{
		return InsertAt(Index, Value);
	}

	bool InsertAfter(int Index, T Value)
	{
		if (!_IsIndexInRange(Index))
			return false;

		if (_IsIndexInRange(Index + 1))
			return InsertAt(Index + 1, Value);
		

		_Size++;
		_TempArray = new T[_Size];

		for (int i = 0; i <= Index; i++)
		{
			_TempArray[i] = OriginalArray[i];
		}

		_TempArray[Index + 1] = Value;

		for (int i = Index + 1; i < _Size - 1; i++)
		{
			_TempArray[i + 1] = OriginalArray[i];
		}
		delete[]OriginalArray;
		OriginalArray = _TempArray;
		return true;
	}

	bool InsertAtBeginning(T Value)
	{
		if (IsEmpty())
		{
			_InsertElementInEmptyArray(Value);
			return true;
		}

	    return InsertAt(0, Value);
	}

	bool InsertAtEnd(T Value)
	{
		if (IsEmpty())
		{
			_InsertElementInEmptyArray(Value);
			return true;
		}
		
		return InsertAfter(_Size - 1, Value);
	}

};

