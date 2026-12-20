using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.X3.ClientInterfaces;

public interface IClientBase
{
	void IssueRequest(ClientRequest request, EventHandler<RequestCompletedEventArgs> handler);

	void IssueRequest(ClientRequest request, EventHandler<RequestCompletedEventArgs> handler, object userState);

	void IssueRequest(ClientRequest request, EventHandler<RequestCompletedEventArgs> handler, object userState, bool responseCanBeOnAnyThread);

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	void CreatePollingRequest(string pollingRequestID, string ipAddress, TimeSpan interval, ClientRequest request, EventHandler<RequestCompletedEventArgs> handler, object userState);

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	void RemovePollingRequest(string pollingRequestID);

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	void StartPollingRequest(string pollingRequestID);

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	void StopPollingRequest(string pollingRequestID);
}
