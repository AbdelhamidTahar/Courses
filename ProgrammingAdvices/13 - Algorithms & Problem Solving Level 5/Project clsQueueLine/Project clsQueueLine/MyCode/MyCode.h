#pragma once
#include<iostream>
#include <queue>
#include <stack>
#include "clsDate.h"
using namespace std;


class clsQueueLine
{
private:

	class clsTicket
	{
	private:
		string _Prefix;
		int _NumberOfTicket;
		string _DateAndTime;
		int _WatingClients;
		int _ServeTimeIn;
	public:
		clsTicket(string Prefix, int NumberOfTickets, const int WatingClients, int ServeTimeIn)
		{
			_Prefix = Prefix;
			_NumberOfTicket = NumberOfTickets + 1;
			_DateAndTime = clsDate::GetSystemDateTimeString();
			_WatingClients = WatingClients;
			_ServeTimeIn = WatingClients * ServeTimeIn;
		}
		string GetPrefix()
		{
			return _Prefix;
		}
		__declspec(property(get = GetPrefix))string Prefix;

		int GetNumberOfTicket()
		{
			return _NumberOfTicket;
		}
		__declspec(property(get = GetNumberOfTicket))int NumberOfTicket;

		string GetDateAndTime()
		{
			return _DateAndTime;
		}
		__declspec(property(get = GetDateAndTime))string DateAndTime;

		int GetWatingClients()
		{
			return _WatingClients;
		}
		__declspec(property(get = GetWatingClients))int WatingClients;

		int GetServeTimeIn()
		{
			return _ServeTimeIn;
		}
		__declspec(property(get = GetServeTimeIn))int ServeTimeIn;

		void Print()
		{
			cout << "\n\t\t\t_____________________\n";

			cout << endl;
			cout << "\t\t\t\t" << _Prefix << _NumberOfTicket << endl;
			cout << endl;

			cout <<"\t\t\t " <<  _DateAndTime << endl;
			cout << "\t\t\t Wating Clients: " << _WatingClients << endl;
			cout << "\t\t\t Serve Time In: " << _ServeTimeIn << endl;
			cout << endl;
						
			cout << "\n\t\t\t_____________________\n";
		}




	};


	string _Prefix;
	int _ServeTimeIn ;
	int _TotalTickets = 0;
	int _ServedClients = 0;
	int _WatingClients = 0;
	queue< clsTicket> _Tickets;

	stack< clsTicket> _CopyQueueToStack(queue< clsTicket> OrigianlQueue)
	{
		stack< clsTicket> Values;
		while (!OrigianlQueue.empty())
		{
			Values.push(OrigianlQueue.front());
			OrigianlQueue.pop();
		}
		return Values;
	}

	queue< clsTicket> _CopyStackToQueue(stack< clsTicket> OrigianlStack)
	{
		queue< clsTicket> Values;
		while (!OrigianlStack.empty())
		{
			Values.push(OrigianlStack.top());
			OrigianlStack.pop();
		}
		return Values;
	}

	queue< clsTicket> _ReversQueue(queue< clsTicket> OrigianlQueue)
	{
		stack< clsTicket> OrigianlQueueAsStack = _CopyQueueToStack(OrigianlQueue);

		return _CopyStackToQueue(OrigianlQueueAsStack);
	}


public:
	clsQueueLine(string Prefix, int ServeTimeIn)
	{
		_Prefix = Prefix;
		_ServeTimeIn = ServeTimeIn;
	}

	void IssueTicket()
	{
		clsTicket NewTicket(_Prefix, _TotalTickets, _WatingClients, _ServeTimeIn);
		_Tickets.push(NewTicket);
		_TotalTickets++;
		_WatingClients++;
	}
	void ServeNextClient()
	{
		if (!_Tickets.empty())
		{
			_Tickets.pop();
			_ServedClients++;
			_WatingClients--;
		}
	}
	void PrintInfo()
	{
		cout << "\t\t\t\tQueue Info\n";
		cout << endl;

		cout << "\t\t\t Prefix = " << _Prefix << endl;
		cout << "\t\t\t Total Tickets = " << _TotalTickets << endl;
		cout << "\t\t\t Served Clients = " << _ServedClients << endl;
		cout << "\t\t\t Wating Clients = " << _WatingClients << endl;

		cout << endl;
	
	}
	void PrintTicketsFromRTL()
	{

		queue< clsTicket> TempTickets = _Tickets;
		cout << "\t\t";
		while (!TempTickets.empty())
		{
			cout << TempTickets.front().Prefix << TempTickets.front().NumberOfTicket << "<---";
			TempTickets.pop();
		}
		cout << endl;
	}
	void PrintTicketsFromLTR()
	{
		queue< clsTicket> TempTickets = _ReversQueue(_Tickets);
		cout << "\t\t";
		while (!TempTickets.empty())
		{
			cout << TempTickets.front().Prefix << TempTickets.front().NumberOfTicket << "<---";
			TempTickets.pop();
		}
		cout << endl;
	}
	void PrintAllTickets()
	{
		queue < clsTicket>CopyTickets = _Tickets;

		while (!CopyTickets.empty())
		{
			CopyTickets.front().Print();
			CopyTickets.pop();
		}
		cout << endl;
	}

};

