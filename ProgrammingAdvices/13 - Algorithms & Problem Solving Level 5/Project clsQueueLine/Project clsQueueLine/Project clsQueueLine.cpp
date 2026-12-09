#include <iostream>
#include "clsQueueLine.h"
using namespace std;
int main()
{
	clsQueueLine TebessaPosta("A0", 10);
	TebessaPosta.IssueTicket();
	TebessaPosta.IssueTicket();
	TebessaPosta.IssueTicket();
	TebessaPosta.IssueTicket();
	TebessaPosta.IssueTicket();
	
	TebessaPosta.PrintInfo();
	
	TebessaPosta.PrintAllTickets();


	TebessaPosta.PrintTicketsLineRTL();
	TebessaPosta.PrintTicketsLineLTR();

	TebessaPosta.ServeNextClient();

	TebessaPosta.PrintAllTickets();

	TebessaPosta.PrintInfo();

}
 