#pragma once
#include <iostream>
#include "clsDblLinkedList.h"
using namespace std;

template<class T>
class clsMyQueue
{
private:
	clsDblLinkedList<T>_MyQueue;
public:
	
	void Push(T Value)
	{
		_MyQueue.InsertAtEnd(Value);
	}

	void Print()
	{
		_MyQueue.PrintList();
	}

	int Size()
	{
		return _MyQueue.size();
	}

	T front()
	{
		return _MyQueue.GetItem(0);
	}

	T back()
	{
		return _MyQueue.GetItem(_MyQueue.size() - 1);
	}

	void pop()
	{
		_MyQueue.DeleteFirstNode();
	}
};

