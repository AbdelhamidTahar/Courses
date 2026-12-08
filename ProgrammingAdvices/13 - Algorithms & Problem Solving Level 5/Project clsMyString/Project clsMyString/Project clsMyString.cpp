#include <iostream>
#include "clsMyString.h"
using namespace std;

int main()
{
	clsMyString S1("Defelt VAlue");

	S1.Value = "1";
	S1.Value = "2";
	S1.Value = "3";
	S1.Value = "4";
	S1.Value = "5";

	cout << "The Last Value Before Any OP Is: " << S1.Value << endl;

	{
		cout << "\nUNDO\n";
		cout << "________________________________________\n";
		S1.Undo();
		cout << S1.Value << endl;
		S1.Undo();
		cout << S1.Value << endl;
		S1.Undo();
		cout << S1.Value << endl;
		S1.Undo();
		cout << S1.Value << endl;
		S1.Undo();
		cout << S1.Value << endl;
		S1.Undo();
		cout << S1.Value << endl;
		S1.Undo();
		cout << S1.Value << endl;
		S1.Undo();
		cout << S1.Value << endl;
		S1.Undo();
		cout << S1.Value << endl;
		cout << "________________________________________\n";
	}

	{
		cout << "\REDO\n";
		cout << "________________________________________\n";
		S1.Redo();
		cout << S1.Value << endl;
		S1.Redo();
		cout << S1.Value << endl;

		S1.Value = "HackValue\n";

		S1.Redo();
		cout << S1.Value << endl;
		S1.Redo();
		cout << S1.Value << endl;
		S1.Redo();
		cout << S1.Value << endl;
		S1.Redo();
		cout << S1.Value << endl;
		S1.Redo();
		cout << S1.Value << endl;
		S1.Redo();
		cout << S1.Value << endl;
		S1.Redo();
		cout << S1.Value << endl;
		cout << "________________________________________\n";
	}


	return 0;
}