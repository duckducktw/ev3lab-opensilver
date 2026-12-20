using System;

namespace Microsoft.Silverlight.Testing.Service;

public class ServiceResult
{
	private SimpleXElement _result;

	protected bool Processed { get; set; }

	public Exception Exception { get; set; }

	public SimpleXElement Element
	{
		get
		{
			if (!Processed)
			{
				ProcessResponse();
			}
			if (Exception != null)
			{
				throw Exception;
			}
			return _result;
		}
	}

	public bool Successful
	{
		get
		{
			if (!Processed)
			{
				ProcessResponse();
			}
			return Exception == null;
		}
	}

	public static ServiceResult CreateExceptionalResult(Exception except)
	{
		ServiceResult serviceResult = new ServiceResult();
		serviceResult.Exception = except;
		return serviceResult;
	}

	protected virtual void ProcessResponse()
	{
		Processed = true;
	}

	public SimpleXElement TryGetElement()
	{
		if (!Processed)
		{
			ProcessResponse();
		}
		if (Exception != null)
		{
			return null;
		}
		return Element;
	}

	protected void SetResult(SimpleXElement result)
	{
		_result = result;
	}
}
