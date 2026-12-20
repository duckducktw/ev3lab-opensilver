using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.Web.NiDotComServices.Base;

[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Ni", Justification = "TODO")]
public abstract class NiServiceCall<T>
{
	private List<IServicePreValidate> _preValidateHandlers;

	private List<IServiceRetry<T>> _serviceRetryHandlers;

	private ServiceState _serviceState;

	protected ServiceState ServiceState => _serviceState;

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	protected List<IServicePreValidate> PreValidateHandlers => _preValidateHandlers;

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	protected List<IServiceRetry<T>> ServiceRetryHandlers => _serviceRetryHandlers;

	protected NiServiceCall(ServiceState serviceState)
	{
		_serviceState = serviceState;
		_preValidateHandlers = new List<IServicePreValidate>();
		_serviceRetryHandlers = new List<IServiceRetry<T>>();
	}

	public abstract IServiceRequest CreateRequest();

	protected abstract void DoService(ServiceCompletedAction<T> onComplete);

	private void PreValidate(IEnumerator<IServicePreValidate> preValidators, ServiceCompletedAction<T> onSvcComplete, Action onSuccess)
	{
		if (preValidators.MoveNext())
		{
			IServicePreValidate current = preValidators.Current;
			current.ValidateAsync((bool success, Exception error) =>
			{
				if (!success)
				{
					onSvcComplete(new ServiceCompletedArgs<T>(default, error ?? new ServiceException("Internal error on pre-validation", ErrorCode.InternalError), cancelled: false, null));
				}
				else
				{
					PreValidate(preValidators, onSvcComplete, onSuccess);
				}
			});
		}
		else
		{
			onSuccess();
		}
	}

	private void CallServiceAndRetry(ServiceCompletedAction<T> onComplete)
	{
		DoService((ServiceCompletedArgs<T> args) =>
		{
			if (args.Error == null)
			{
				onComplete(args);
			}
			else
			{
				IServiceRetry<T> serviceRetry = null;
				foreach (IServiceRetry<T> serviceRetryHandler in _serviceRetryHandlers)
				{
					if (serviceRetryHandler.ShouldRetry(args))
					{
						serviceRetry = serviceRetryHandler;
						break;
					}
				}
				if (serviceRetry != null)
				{
					serviceRetry.ValidateAsync((bool success, Exception error) =>
					{
						if (success)
						{
							CallServiceAndRetry(onComplete);
						}
						else
						{
							onComplete(new ServiceCompletedArgs<T>(default, error ?? new ServiceException("Internal Error", ErrorCode.InternalError), cancelled: false, null));
						}
					});
				}
				else
				{
					onComplete(args);
				}
			}
		});
	}

	public void CallService(ServiceCompletedAction<T> onComplete)
	{
		IEnumerator<IServicePreValidate> preValidators = _preValidateHandlers.GetEnumerator();
		PreValidate(preValidators, onComplete, () =>
		{
			CallServiceAndRetry(onComplete);
		});
	}
}
