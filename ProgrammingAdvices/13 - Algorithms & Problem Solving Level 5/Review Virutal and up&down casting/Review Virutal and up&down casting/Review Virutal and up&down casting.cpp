#include <iostream>
#include "Empleey.h"
using namespace std;

int main()
{
 // A -> Object
 // B -> Human.
 // C -> Empleey.
 //* Virtual Function Lookup Flow (A -> B -> C):
 //* 1. Base Class (A): Defines print() as virtual -> tells the compiler to check the actual object at runtime.
 //* 2. Derived Class (B): Overrides print() -> becomes the latest version available.
 //* 3. Derived Class (C): Inherits print() from B without defining its own version.
 //*
 //* Execution (A* ptr = &objC; ptr->print();):
 //* -> Pointer type is A*, sees print() is virtual, so it jumps to the actual object type (C).
 //* -> Class C has no print() of its own, so it looks up the chain to B.
 //* -> Finds B::print() and executes it!

	Empleey Dectore;
	Dectore.Print();

	Empleey::Human::Object* EmpleeyAsAnObject = &Dectore;

	EmpleeyAsAnObject->Print();
	return 0;
}