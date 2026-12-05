#pragma once

#include <iostream>
#include "clsDblLinkedList.h"


using namespace std;
template <class T>

class clsMyStack
{

protected:
	clsDblLinkedList <T> _MyList;

public:

	T Top()
	{
		return _MyList.GetItem(0);
	}

	T Buttom()
	{
		return _MyList.GetItem(Size() - 1);
	}

	void push(T Item)
	{
		_MyList.InsertAtBeginning(Item);
	}

	void pop()
	{
		_MyList.DeleteFirstNode();
	}

	void Print()
	{
		_MyList.PrintList();
	}

	int Size()
	{
		return _MyList.Size();
	}

	bool IsEmpty()
	{
		return _MyList.IsEmpty();
	}

	T GetItem(int Index)
	{
		return _MyList.GetItem(Index);
	}

	void Revorse()
	{
		_MyList.Reverse();
	}

	void UpdateItem(int Index, T NewValue)
	{
		 _MyList.UpdateItem(Index, NewValue);
	}
	
	void InsertAfter(int Index, T Value)
	{
		_MyList.InsertAfter(Index, Value);
	}
	//==============
	void InsertAtFront(T Value)
	{
		_MyList.InsertAtBeginning(Value);
	}

	void InsertAtBack(T Value)
	{
		_MyList.InsertAtEnd(Value);
	}
	//================
	void Clear()
	{
		_MyList.Clear();
	}

};

