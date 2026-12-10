#pragma once
#include <iostream>
#include "Object.h"
using namespace std;


class Human :public Object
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

	 void Print()
	{
		cout << "This Is A Human\n";
	}
};

