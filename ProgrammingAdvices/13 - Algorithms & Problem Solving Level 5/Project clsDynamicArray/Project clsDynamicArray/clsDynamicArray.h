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
		_Size--;
		_TempArray =  new T [_Size];

		for (int i = 0; i < _Size; i++)
			_TempArray[i] = OriginalArray[i + 1];

		delete[]OriginalArray;
		OriginalArray = _TempArray;
	}

	void DeleteLastItem()
	{
		_Size--;
		_TempArray = new T [_Size];

		for (int i = 0; i < _Size; i++)
			_TempArray[i] = OriginalArray[i];

		delete[]OriginalArray;
		OriginalArray = _TempArray;
	}

};

