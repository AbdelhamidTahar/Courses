#include <iostream>
using namespace std;

class Node
{
public:
	Node* Next;
	int Value;
	Node* Prev;
};


void InsertInsertAtBeginning(Node* Head, int Value)
{
	Node* NewNode = new Node();
	NewNode->Value = Value;
	NewNode->Prev = NULL;
	NewNode->Next = Head;

	if (Head != NULL)
		Head->Prev = NewNode;

	Head = NewNode;
}

Node* Find(Node* Head, int Value)
{
	while (Head != NULL)
	{
		if (Head->Value == Value)
			return Head;
		Head = Head->Next;
	}

	return NULL;
}

void InsertAfter(Node* Current, int Value)
{
	if (Current == NULL) return;

	Node* NewNode = new Node();

	NewNode->Value = Value;
	NewNode->Prev = Current;
	NewNode->Next = Current->Next;

	if (Current->Next != NULL)
		Current->Next->Prev = NewNode;

	Current->Next = NewNode;
}

void DeleteFirstNode(Node*& head) {

	/*
		1-Store a reference to the head node in a temporary variable.
		2-Update the head pointer to point to the next node in the list.
		3-Set the previous pointer of the new head to NULL.
		4-Delete the temporary reference to the old head node.
	*/

	if (head == NULL) {
		return;
	}
	Node* temp = head;
	head = head->Next;
	if (head != NULL) {
		head->Prev = NULL;
	}
	delete temp;
}

void DeleteNode(Node*& head, Node*& NodeToDelete) {


	/*
		1-Set the next pointer of the previous node to the next pointer of the current node.
		2-Set the previous pointer of the next node to the previous pointer of the current node.
		3-Delete the current node.
	*/
	if (head == NULL || NodeToDelete == NULL) {
		return;
	}
	if (head == NodeToDelete) {
		head = NodeToDelete->Next;
	}
	if (NodeToDelete->Next != NULL) {
		NodeToDelete->Next->Prev = NodeToDelete->Prev;
	}
	if (NodeToDelete->Prev != NULL) {
		NodeToDelete->Prev->Next = NodeToDelete->Next;
	}
	delete NodeToDelete;
}

void DeleteLastNode(Node*& head) {

	/*
		1-Traverse the list to find the last node.
		2-Set the next pointer of the second-to-last node to NULL.
		3-Delete the last node.
	*/

	if (head == NULL) {
		return;
	}
	if (head->Next == NULL) {
		delete head;
		head = NULL;
		return;
	}
	Node* current = head;
	while (current->Next->Next != NULL) {
		current = current->Next;
	}
	Node* temp = current->Next;
	current->Next = NULL;
	delete temp;
}

int main()
{


	return 0;
}