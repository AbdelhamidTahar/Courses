#pragma once
#include<iostream>
#include <stack>
using namespace std;

class clsMyString
{
private:
	string _Value;
	stack <string> _Undo;
	stack <string> _Redo;
	void _ClearStack(stack <string> &CurrentStack)
	{
		while (!CurrentStack.empty())
			CurrentStack.pop();
	}
public:
	clsMyString(string Value = "")
	{
		_Value = Value;
		_Undo.push(Value);
	}

	void SetValue(string Value)
	{
		_Value = Value;
		_Undo.push(Value);
		_ClearStack(_Redo);
	}
	string GetValue()
	{
		return _Value;
	}
	__declspec(property(put = SetValue, get = GetValue)) string Value;

	void Undo()
	{
		if (!_Undo.empty() )
		{
			_Redo.push(_Undo.top());
			_Undo.pop();
		}

		_Value = _Undo.top();
	}

	void Redo()
	{
		if (!_Redo.empty())
		{
			_Value = _Redo.top();
			_Undo.push(_Redo.top());
			_Redo.pop();
		}
	}

};