#pragma once
#include <iostream>
using namespace std;


class Object
{
private:
	string _Name;
public:
	void SetName(string Name)
	{
		_Name = Name;
	}
	string GetName()
	{
		return _Name;
	}
	__declspec(property(put = SetName, get = GetName))string Name;

	virtual void Print()
	{
		cout << "This Is An Object\n";
	}
};

