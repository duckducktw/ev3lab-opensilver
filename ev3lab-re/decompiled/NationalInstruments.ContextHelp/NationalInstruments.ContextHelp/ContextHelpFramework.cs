using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using NationalInstruments.ContextHelp.ConfigurationSettings;
using NationalInstruments.ContextHelp.HelpBroker;
using NationalInstruments.ContextHelp.HelpContent;
using NationalInstruments.ContextHelp.HelpDataSource;
using NationalInstruments.ContextHelp.Overridables;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.SilverlightSupport;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.ContextHelp;

[Export(typeof(ContextHelpFramework))]
public class ContextHelpFramework : IPartImportsSatisfiedNotification, IDisposable
{
	private IHelpContent _latestHelpContent;

	private DependencyObject _latestHelpElement;

	private IHelpIdGenerator _helpIdGenerator;

	private IDomainIdGenerator _domainIdGenerator;

	private IElementSupportsContextHelp _elementHasHelp;

	private DispatcherTimer _delayTimer;

	private DependencyObject _lastElementUnderMouse;

	private MouseEventArgs _lastMouseEventArgs;

	private IHelpBroker _cachedHelpBroker;

	private DependencyObject _cachedHelpBrokerForElement;

	private Point _relativeMousePositionWithinActiveHelpElement;

	private Point _cachedMousePosition;

	private DependencyObject _cachedElementUnderMouse;

	private DependencyPropertyWithDynamicSourceListener _dependencyPropertyWithDynamicSourceListener;

	private FrameworkElement _rootVisual;

	private FrameworkElement _overrideVisual;

	private bool _rootVisualRegisteredForMouseMove;

	[Import(typeof(ContextHelpConfigurationManager))]
	public ContextHelpConfigurationManager ConfigurationManager { get; set; }

	[Import(typeof(HelpBrokerFactory))]
	public HelpBrokerFactory BrokerFactory { get; set; }

	[Import(typeof(HelpDataSourceFactory))]
	public HelpDataSourceFactory DataSourceFactory { get; set; }

	public FrameworkElement RootVisual
	{
		get
		{
			SetRootVisual();
			return _rootVisual;
		}
	}

	public IHelpContent LatestHelpContent
	{
		get
		{
			return _latestHelpContent;
		}
		internal set
		{
			if (_latestHelpContent != value)
			{
				_latestHelpContent = value;
				OnLatestHelpContentChanged(value);
			}
		}
	}

	public DependencyObject LatestHelpElement
	{
		get
		{
			return _latestHelpElement;
		}
		internal set
		{
			_latestHelpElement = value;
			_dependencyPropertyWithDynamicSourceListener.SetSource(_latestHelpElement);
			GetContextHelpAsync(_latestHelpElement);
		}
	}

	public Point RelativeMousePositionWithinActiveHelpElement
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _relativeMousePositionWithinActiveHelpElement;
		}
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			_relativeMousePositionWithinActiveHelpElement = value;
			_cachedMousePosition = value;
		}
	}

	public IHelpIdGenerator HelpIdGenerator
	{
		get
		{
			return _helpIdGenerator;
		}
		set
		{
			_helpIdGenerator = value;
		}
	}

	public IDomainIdGenerator DomainIdGenerator
	{
		get
		{
			return _domainIdGenerator;
		}
		set
		{
			_domainIdGenerator = value;
		}
	}

	public IElementSupportsContextHelp ElementHasHelp
	{
		get
		{
			return _elementHasHelp;
		}
		set
		{
			_elementHasHelp = value;
		}
	}

	public event EventHandler<ContextHelpEventArgs> LatestHelpContentChanged;

	public ContextHelpFramework()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected Obj, but got Unknown
		DependencyProperty helpIdProperty = AttachedProperties.HelpIdProperty;
		Action changeAction = () =>
		{
			GetContextHelpAsync();
		};
		_dependencyPropertyWithDynamicSourceListener = new DependencyPropertyWithDynamicSourceListener(helpIdProperty, null, changeAction);
		_helpIdGenerator = new DefaultHelpIdGenerator();
		_domainIdGenerator = new DefaultDomainIdGenerator();
		_elementHasHelp = new DefaultElementSupportsContextHelp();
		_delayTimer = new DispatcherTimer();
		_delayTimer.Tick += HandleDelayTimerTick;
		_delayTimer.Interval = new TimeSpan(0, 0, 0, 0, 500);
		SetRootVisual();
	}

	public void OverrideRootVisual(FrameworkElement overrideVisual)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		if (_overrideVisual == null)
		{
			_overrideVisual = overrideVisual;
			if (_overrideVisual != null)
			{
				((UIElement)_overrideVisual).MouseMove += OnMouseMove;
			}
		}
	}

	public void ClearOverrideRootVisual()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		if (_overrideVisual != null)
		{
			((UIElement)_overrideVisual).MouseMove -= OnMouseMove;
			_overrideVisual = null;
		}
	}

	public void NotifyVisualElement(DependencyObject source, MouseEventArgs e)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		DependencyObject objectSupportingContextHelp = GetObjectSupportingContextHelp(source);
		if (objectSupportingContextHelp != _cachedElementUnderMouse && _delayTimer.IsEnabled)
		{
			StopTimer();
		}
		if (objectSupportingContextHelp == null)
		{
			return;
		}
		if (_lastElementUnderMouse == null || objectSupportingContextHelp != _lastElementUnderMouse)
		{
			StartTimer(objectSupportingContextHelp, e);
			if (AttachedProperties.GetHasComponentHelp(objectSupportingContextHelp))
			{
				_cachedMousePosition = GetRelativeMousePosition(e, objectSupportingContextHelp);
			}
		}
		else
		{
			if (objectSupportingContextHelp != _lastElementUnderMouse || !AttachedProperties.GetHasComponentHelp(objectSupportingContextHelp))
			{
				return;
			}
			IHelpBroker helpBrokerCached = GetHelpBrokerCached(objectSupportingContextHelp);
			if (helpBrokerCached != null)
			{
				Point relativeMousePosition = GetRelativeMousePosition(e, objectSupportingContextHelp);
				if (helpBrokerCached.IsNewHelpNeeded(_cachedMousePosition, relativeMousePosition))
				{
					StartTimer(objectSupportingContextHelp, e);
				}
			}
		}
	}

	public void AddConfiguration(string domainId, ContextHelpConfiguration configuration)
	{
		ConfigurationManager.AddConfiguration(domainId, configuration);
	}

	public void AddConfiguration(string domainId, IList<ContextHelpConfigurationItem> configurationItems)
	{
		ConfigurationManager.AddConfiguration(domainId, configurationItems);
	}

	private void SetRootVisual()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		if (_rootVisual == null && Application.Current != null)
		{
			UIElement rootVisual = UIHelpers.RootVisual;
			_rootVisual = (FrameworkElement)(object)((rootVisual is FrameworkElement) ? rootVisual : null);
			if (_rootVisual != null)
			{

				_rootVisualRegisteredForMouseMove = true;
			}
		}
	}

	internal void Initialize()
	{
		ConfigurationManager.Initialize();
	}

	internal DependencyObject GetObjectSupportingContextHelp(DependencyObject element)
	{
		while (element != null && !ElementHasHelp.CanShowContextHelp(element))
		{
			element = VisualTreeHelper.GetParent(element);
		}
		return element;
	}

	public void GetContextHelpAsync()
	{
		GetContextHelpAsync(LatestHelpElement);
	}

	internal bool CanShowHelpFor(DependencyObject element)
	{
		return ElementHasHelp.CanShowContextHelp(element);
	}

	internal IHelpBroker GetHelpBrokerCached(DependencyObject element)
	{
		IHelpBroker result = null;
		if (((object)element).Equals((object?)_cachedHelpBrokerForElement))
		{
			result = _cachedHelpBroker;
		}
		else if (CanShowHelpFor(element))
		{
			result = (_cachedHelpBroker = GetHelpBroker(element));
			_cachedHelpBrokerForElement = element;
		}
		return result;
	}

	internal IHelpBroker GetHelpBroker(DependencyObject element)
	{
		IHelpBroker result = null;
		string text = HelpIdGenerator.FindOrGenerateHelpId(element);
		string text2 = DomainIdGenerator.FindDomainId(element);
		if (!string.IsNullOrEmpty(text) && ConfigurationManager != null)
		{
			if (text2 == null)
			{
				text2 = string.Empty;
			}
			result = ConfigurationManager.GetHelpBroker(text, text2);
		}
		return result;
	}

	public void GetContextHelpAsync(DependencyObject element)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		GetHelpBroker(element)?.GetHelpContentAsync(element, RelativeMousePositionWithinActiveHelpElement);
	}

	private void ServeElementUnderMouse()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		DependencyObject lastElementUnderMouse = _lastElementUnderMouse;
		if (CanShowHelpFor(lastElementUnderMouse))
		{
			RelativeMousePositionWithinActiveHelpElement = GetRelativeMousePosition(lastElementUnderMouse);
			TriggerContextHelpFetchAndUpdate(_lastElementUnderMouse);
		}
	}

	internal Point GetRelativeMousePosition(DependencyObject sourceUIElement)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		return GetRelativeMousePosition(_lastMouseEventArgs, sourceUIElement);
	}

	internal static Point GetRelativeMousePosition(MouseEventArgs mouseArgs, DependencyObject sourceUIElement)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (sourceUIElement is UIElement && mouseArgs != null)
		{
			return mouseArgs.GetPosition((UIElement)sourceUIElement);
		}
		return default;
	}

	internal void TriggerContextHelpFetchAndUpdate(DependencyObject source)
	{
		LatestHelpElement = source;
	}

	private void StartTimer(DependencyObject elementUnderMouse, MouseEventArgs e)
	{
		X3Log.DebugLog.Assert(elementUnderMouse != null, "StartTimer with null elementUnderMouse?!");
		_delayTimer.Start();
		_cachedElementUnderMouse = elementUnderMouse;
		_lastMouseEventArgs = e;
	}

	private void StopTimer()
	{
		_delayTimer.Stop();
		_cachedElementUnderMouse = null;
		_lastMouseEventArgs = null;
	}

	private HitTestFilterBehavior HitTestFilterCallback(DependencyObject Target)
	{
		FrameworkElement val = (FrameworkElement)(object)((Target is FrameworkElement) ? Target : null);
		if (val != null && val is DesigntimeCanvas)
		{
			return HitTestFilterBehavior.ContinueSkipSelf;
		}
		return HitTestFilterBehavior.Continue;
	}

	private void OnMouseMove(object sender, MouseEventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		UIElement val = (UIElement)((sender is UIElement) ? sender : null);
		if (val != null)
		{
			FrameworkElement frameworkElementAtPosition = DesignerNodeHelpers.GetFrameworkElementAtPosition(val, e.GetPosition(val), HitTestFilterCallback);
			NotifyVisualElement((DependencyObject)(object)frameworkElementAtPosition, e);
		}
	}

	protected virtual void OnLatestHelpContentChanged(IHelpContent help)
	{
		if (LatestHelpContentChanged != null)
		{
			LatestHelpContentChanged(this, new ContextHelpEventArgs(help));
		}
	}

	private void HandleDelayTimerTick(object sender, EventArgs e)
	{
		_lastElementUnderMouse = _cachedElementUnderMouse;
		StopTimer();
		ServeElementUnderMouse();
	}

	public void OnImportsSatisfied()
	{
		Initialize();
	}

	~ContextHelpFramework()
	{
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		if (disposing)
		{
			ClearOverrideRootVisual();
			if (_rootVisualRegisteredForMouseMove)
			{

			}
			DispatcherTimer delayTimer = _delayTimer;
			_delayTimer = null;
			if (delayTimer != null)
			{
				delayTimer.Stop();
			}
		}
	}
}
