#pragma once
#include<iostream>
#include "clsMyStackArr.h"
using namespace std;

class clsMyString
{
private:
	string _Value;
	clsMyStackArr <string> _Undo, _Redo;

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
		_Redo.Clear();
	}
	string GetValue()
	{
		return _Value;
	}
	__declspec(property(put = SetValue, get = GetValue)) string Value;

	void Undo()
	{
		_Redo.push(_Undo.Top());

		if (_Undo.Size() > 1);
		    _Undo.pop();

		_Value = _Undo.Top();
	}

	void Redo()
	{
		if (!_Redo.IsEmpty())
		{
			_Value = _Redo.Top();
			_Undo.push(_Redo.Top());
			_Redo.pop();
		}
	}

};

