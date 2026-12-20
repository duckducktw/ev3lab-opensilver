namespace NationalInstruments.X3.ClientInterfaces;

public abstract class ClientRequest
{
	public string IPAddress { get; set; }

	public bool CatchExceptionAndSendBackAsExceptionResponse { get; set; }
}
