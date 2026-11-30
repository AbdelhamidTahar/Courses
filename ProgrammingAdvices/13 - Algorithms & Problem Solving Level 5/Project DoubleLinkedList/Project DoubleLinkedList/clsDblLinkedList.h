#pragma once

#include <iostream>
#include "clsNode.h"
using namespace std;

template<class TypeOfValueNode>
class clsDblLinkedList:private Node<TypeOfValueNode>
{
	struct MyStruct
	{

	};
public:
	Node <TypeOfValueNode>* head = NULL;

	void InsertInsertAtBeginning(TypeOfValueNode Value)
	{
		Node< TypeOfValueNode>* NewNode = new Node<TypeOfValueNode>();
		NewNode->value = Value;
		NewNode->prev = NULL;
		NewNode->next = head;

		if (head != NULL)
			head->prev = NewNode;

		head = NewNode;
	}

	Node< TypeOfValueNode>* Find(TypeOfValueNode Value)
	{
		Node< TypeOfValueNode>*current = head;
		while (current != NULL)
		{
			if (current->value == Value)
				return current;
			current = current->next;
		}

		return NULL;
	}

	void InsertAfter(Node<TypeOfValueNode>* Current, TypeOfValueNode Value)
	{
		if (Current == NULL) return;

		Node<TypeOfValueNode>* NewNode = new Node< TypeOfValueNode>();

		NewNode->value = Value;
		NewNode->prev = Current;
		NewNode->next = Current->next;

		if (Current->next != NULL)
			Current->next->prev = NewNode;

		Current->next = NewNode;
	}

	void DeleteFirstNode() {

		/*
			1-Store a reference to the head node in a temporary variable.
			2-Update the head pointer to point to the next node in the list.
			3-Set the previous pointer of the new head to NULL.
			4-Delete the temporary reference to the old head node.
		*/

		if (head == NULL) {
			return;
		}
		Node< TypeOfValueNode>* temp = head;
		head = head->next;
		if (head != NULL) {
			head->prev = NULL;
		}
		delete temp;
	}

	void DeleteNode(Node<TypeOfValueNode>*& NodeToDelete) {


		/*
			1-Set the next pointer of the previous node to the next pointer of the current node.
			2-Set the previous pointer of the next node to the previous pointer of the current node.
			3-Delete the current node.
		*/
		if (head == NULL || NodeToDelete == NULL) {
			return;
		}
		if (head == NodeToDelete) {
			head = NodeToDelete->next;
		}
		if (NodeToDelete->next != NULL) {
			NodeToDelete->next->prev = NodeToDelete->prev;
		}
		if (NodeToDelete->prev != NULL) {
			NodeToDelete->prev->next = NodeToDelete->next;
		}
		delete NodeToDelete;
	}

	void DeleteLastNode() {

		/*
			1-Traverse the list to find the last node.
			2-Set the next pointer of the second-to-last node to NULL.
			3-Delete the last node.
		*/

		if (head == NULL) {
			return;
		}
		if (head->next == NULL) {
			delete head;
			head = NULL;
			return;
		}
		Node<TypeOfValueNode>* current = head;
		while (current->next->next != NULL) {
			current = current->next;
		}
		Node<TypeOfValueNode>* temp = current->next;
		current->next = NULL;
		delete temp;
	}

	void Print()
	{
		Node<TypeOfValueNode>* current = head;
		while (current != NULL)
		{
			cout << current->value << endl;
			current = current->next;
		}
	}
};

