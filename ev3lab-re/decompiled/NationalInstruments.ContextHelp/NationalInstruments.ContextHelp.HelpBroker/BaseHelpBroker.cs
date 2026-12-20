using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Windows;
using System.Windows.Threading;
using NationalInstruments.ContextHelp.HelpContent;
using NationalInstruments.ContextHelp.HelpDataSource;

namespace NationalInstruments.ContextHelp.HelpBroker;

public abstract class BaseHelpBroker : IHelpBroker, IDisposable, IAnnotationAdapter
{
	private BackgroundWorker _backgroundWorker = new BackgroundWorker();

	private ManualResetEvent _manualResetEvent = new ManualResetEvent(initialState: false);

	private object _elementReference;

	private Dispatcher _uiThreadDispatcher;

	private bool _disposed;

	[Import]
	public ContextHelpFramework HelpFramework { get; set; }

	public HelpSourceInfo SourceInfo { get; set; }

	protected object ElementReference
	{
		get
		{
			return _elementReference;
		}
		set
		{
			_elementReference = value;
		}
	}

	protected Dispatcher UIThreadDispatcher
	{
		get
		{
			return _uiThreadDispatcher;
		}
		set
		{
			_uiThreadDispatcher = value;
		}
	}

	protected BaseHelpBroker()
	{
		_backgroundWorker.DoWork += GetAndProcessHelpWorker;
		_backgroundWorker.RunWorkerCompleted += GetAndProcessHelpCompleted;
	}

	public abstract void ProcessElement(Point mousePositionWithinElement);

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "Starts with word Get, but is not a property")]
	public abstract IHelpContent GetAndProcessHelp();

	public abstract string GetValueForAnnotation(Annotation annotation);

	public abstract bool IsNewHelpNeeded(Point oldMousePosition, Point newMousePosition);

	public void GetHelpContentAsync(object elementReference, Point position)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		ElementReference = elementReference;
		UIThreadDispatcher = ((DependencyObject)elementReference).Dispatcher;
		ProcessElement(position);
		try
		{
			_backgroundWorker.RunWorkerAsync();
		}
		catch (InvalidOperationException)
		{
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected object DoWorkInUIThread(Delegate workerDelegate)
	{
		object returnValue = null;
		Action action = () =>
		{
			if (!_disposed)
			{
				returnValue = workerDelegate.DynamicInvoke(new object[0]);
				_manualResetEvent.Set();
			}
		};
		_uiThreadDispatcher.BeginInvoke(action);
		_manualResetEvent.WaitOne();
		_manualResetEvent.Reset();
		return returnValue;
	}

	protected IHelpDataSource GetDataSource(HelpSourceInfo sourceInfo)
	{
		if (HelpFramework.DataSourceFactory != null)
		{
			return HelpFramework.DataSourceFactory.GetHelpDataSource(sourceInfo);
		}
		return null;
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			if (disposing)
			{
				_manualResetEvent.Dispose();
			}
			_disposed = true;
		}
	}

	private void GetAndProcessHelpWorker(object sender, DoWorkEventArgs e)
	{
		e.Result = GetAndProcessHelp();
	}

	private void GetAndProcessHelpCompleted(object sender, RunWorkerCompletedEventArgs e)
	{
		HelpFramework.LatestHelpContent = e.Result as IHelpContent;
	}

	internal void ProcessHelpContent(IHelpContent helpContent)
	{
		helpContent?.ProcessDynamicHelp(this);
	}
}
