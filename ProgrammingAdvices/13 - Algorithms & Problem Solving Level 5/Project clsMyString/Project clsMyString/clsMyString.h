#pragma once

#include <stack>
#include <iostream>
using namespace std;

class clsMyString
{

private:

	stack <string> _Undo;
	stack <string> _Redo;
	string _Value;
	void _ClearStack(stack <string>& CurrentStack)
	{
		while (!CurrentStack.empty())
			CurrentStack.pop();
	}
public:

	void Set(string value)
	{
		_Undo.push(_Value);
		_Value = value;
		_ClearStack(_Redo);
	}

	string Get()
	{
		return _Value;
	}

	__declspec(property(get = Get, put = Set)) string Value;


	void Undo()
	{

		if (!_Undo.empty())
		{
			_Redo.push(_Value);
			_Value = _Undo.top();
			_Undo.pop();
		}

	}

	void Redo()
	{

		if (!_Redo.empty())
		{
			_Undo.push(_Value);
			_Value = _Redo.top();
			_Redo.pop();
		}


	}
};
