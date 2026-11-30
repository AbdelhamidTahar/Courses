#pragma once
#include <iostream>
using namespace std;

template<class TypeOfValueNode>
class Node
{
public:
    Node* prev;
    TypeOfValueNode value;
    Node* next;
};

