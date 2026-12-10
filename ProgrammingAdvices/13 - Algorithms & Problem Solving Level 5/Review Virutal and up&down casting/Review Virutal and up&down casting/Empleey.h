#pragma once
#include <iostream>
#include "Human.h"
using namespace std;


class Empleey :public Human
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
		cout << "This Is An Empleey\n";
	}
};

