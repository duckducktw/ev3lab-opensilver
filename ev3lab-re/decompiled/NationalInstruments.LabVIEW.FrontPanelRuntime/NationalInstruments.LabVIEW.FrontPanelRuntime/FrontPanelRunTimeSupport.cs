using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

namespace NationalInstruments.LabVIEW.FrontPanelRuntime;

[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "RunTime", Justification = "TODO")]
public class FrontPanelRunTimeSupport : IFrontPanelRunTimeSupport
{
	private FrameworkElement _root;

	private IExecutionVI _runningVI;

	private Panel _content;

	private List<PropertyChangedNotifier> _propertyNotifiers = new List<PropertyChangedNotifier>();

	private FrameworkElement _currentElement;

	private ScriptErrors _propertyError;

	private string _missingControlName = string.Empty;

	private bool _viAborted;

	private IScriptSupport _pythonSupport;

	public FrameworkElement Root => _root;

	public bool SuppressErrorMessages { get; set; }

	private PanelEventTable EventTable { get; set; }

	private IScriptSupport PythonSupport
	{
		get
		{
			if (_pythonSupport == null)
			{
				Assembly assembly = Assembly.Load("NationalInstruments.LabVIEW.PythonSupport, Version=1.0.0.0, Culture=neutral");
				if ((object)assembly != null)
				{
					Type type = assembly.GetType("NationalInstruments.LabVIEW.PythonSupport.PythonSupport");
					if ((object)type != null)
					{
						_pythonSupport = (IScriptSupport)Activator.CreateInstance(type);
					}
				}
			}
			if (_pythonSupport != null)
			{
				_pythonSupport.InitScriptEngine(this);
			}
			return _pythonSupport;
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "parent", Justification = "TODO")]
	public static FrontPanelRunTimeSupport AddFrontPanelRuntimeSupport(FrameworkElement parent, Panel content)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		Canvas val = new Canvas();
		((Panel)val).Background = (Brush)(object)System.Windows.Media.Brushes.Transparent;
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)val).Children).Add((UIElement)(object)content);
		FrontPanelRunTimeSupport frontPanelRunTimeSupport = new FrontPanelRunTimeSupport((FrameworkElement)(object)val, null);
		frontPanelRunTimeSupport.UpdateContent(content);
		return frontPanelRunTimeSupport;
	}

	public FrontPanelRunTimeSupport(FrameworkElement root, IExecutionVI vi)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected Obj, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected Obj, but got Unknown
		SuppressErrorMessages = false;
		_runningVI = vi;
		_root = root;
		if (root != null)
		{
			_root.Loaded += OnPanelLoaded;
			_root.Unloaded += OnPanelUnloaded;
		}
	}

	private void VIExecutionStopped(object sender, ExecutionStoppedEventArgs e)
	{
		((DependencyObject)Root).Dispatcher.BeginInvoke((Action)(() =>
		{
			if (!_viAborted)
			{
				foreach (PanelEventTableKey key in EventTable.Keys)
				{
					if (key.KeyType == EventInfoEventType.VIStopped)
					{
						object obj = ((FrameworkElement)_content).FindName(key.KeyName);
						FrameworkElement val = (FrameworkElement)((obj is FrameworkElement) ? obj : null);
						if (val != null)
						{
							DoEventAction(val, EventInfoEventType.VIStopped, string.Empty);
						}
					}
				}
			}
			_viAborted = false;
		}));
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM001:EventHandlerMethodsArePrivateOrProtected", Justification = "TODO")]
	public void OnPanelUnloaded(object sender, RoutedEventArgs args)
	{
		foreach (PropertyChangedNotifier propertyNotifier in _propertyNotifiers)
		{
			propertyNotifier.Enabled = false;
		}
		if (_runningVI != null)
		{
			_runningVI.ExecutionStopped -= VIExecutionStopped;
		}
	}

	public void UpdateContent(Panel content)
	{
		_content = content;
		CreateEventTable(_content);
	}

	private void CreateEventTable(Panel content)
	{
		EventTable = new PanelEventTable(content);
		AddEventHandlers();
	}

	private void AddMouseRoutedEventHandler(FrameworkElement f, RoutedEvent e, string name)
	{
		EventHandlerInfo eventHandlerInfo = new EventHandlerInfo();
		eventHandlerInfo.RegisterForMouseRoutedEvent(this, f, e, name);
	}

	private void AddEventHandler(FrameworkElement f, string name)
	{
		EventHandlerInfo eventHandlerInfo = new EventHandlerInfo();
		eventHandlerInfo.RegisterForEvent(this, f, name);
	}

	private void AddEventHandlers()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		if (((PresentationFrameworkCollection<UIElement>)(object)_content.Children).Count == 0)
		{
			return;
		}
		foreach (PanelEventTableKey key in EventTable.Keys)
		{
			FrameworkElement val = (FrameworkElement)((FrameworkElement)_content).FindName(key.KeyName);
			if (val == null)
			{
				continue;
			}
			switch (key.KeyType)
			{
			case EventInfoEventType.MouseLeftButtonDown:
				AddMouseRoutedEventHandler(val, UIElement.MouseLeftButtonDownEvent, "MouseLeftButtonDown");
				break;
			case EventInfoEventType.MouseLeftButtonUp:
				AddMouseRoutedEventHandler(val, UIElement.MouseLeftButtonUpEvent, "MouseLeftButtonUp");
				break;
			case EventInfoEventType.Click:
				AddEventHandler(val, "Click");
				break;
			case EventInfoEventType.MouseMove:
				AddEventHandler(val, "MouseMove");
				break;
			case EventInfoEventType.MouseEnter:
				AddEventHandler(val, "MouseEnter");
				break;
			case EventInfoEventType.MouseLeave:
				AddEventHandler(val, "MouseLeave");
				break;
			case EventInfoEventType.PropertyChanged:
			{
				List<PanelEventTableEntry> eventInfo = EventTable.GetEventInfo(key.KeyName, key.KeyType);
				foreach (PanelEventTableEntry item in eventInfo)
				{
					AddPropertyChangedNotifier(val, (string)item.EventData);
				}
				break;
			}
			}
		}
	}

	private void FindStoryboard(EventAnimationActionInfo ev, ref Storyboard controlStoryboard, ref Storyboard labelStoryboard)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		FrameworkElement val = (FrameworkElement)((FrameworkElement)_content).FindName(ev.ControlName);
		if (val == null)
		{
			return;
		}
		object obj = val.FindResource(ev.AnimationName);
		controlStoryboard = (Storyboard)((obj is Storyboard) ? obj : null);
		if (controlStoryboard != null)
		{
			controlStoryboard.Stop();
			Storyboard.SetTarget((Timeline)(object)controlStoryboard, (DependencyObject)(object)val);
		}
		BuddyProperties buddyProperties = (BuddyProperties)((DependencyObject)val).GetValue(BuddyReferenceProperties.BuddyPropertiesProperty);
		BuddyReferenceDictionaryWrapper buddyReferenceDictionaryWrapper = null;
		if (buddyProperties != null)
		{
			buddyReferenceDictionaryWrapper = buddyProperties.BuddyReferences;
		}
		if (buddyReferenceDictionaryWrapper == null || !buddyReferenceDictionaryWrapper.WrappedDictionary.ContainsKey("Label"))
		{
			return;
		}
		FrameworkElement val2 = (FrameworkElement)((FrameworkElement)_content).FindName(buddyReferenceDictionaryWrapper.WrappedDictionary["Label"]);
		if (val2 != null)
		{
			object obj2 = val2.Resources[(object)ev.AnimationName];
			labelStoryboard = (Storyboard)((obj2 is Storyboard) ? obj2 : null);
			if (labelStoryboard != null)
			{
				labelStoryboard.Stop();
				Storyboard.SetTarget((Timeline)(object)labelStoryboard, (DependencyObject)(object)val2);
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private EventInfoEventType ConvertNameToEventType(string name)
	{
		return name switch
		{
			"Click" => EventInfoEventType.Click, 
			"MouseLeftButtonDown" => EventInfoEventType.MouseLeftButtonDown, 
			"MouseLeftButtonUp" => EventInfoEventType.MouseLeftButtonUp, 
			"MouseEnter" => EventInfoEventType.MouseEnter, 
			"MouseLeave" => EventInfoEventType.MouseLeave, 
			"MouseMove" => EventInfoEventType.MouseMove, 
			"PropertyChanged" => EventInfoEventType.PropertyChanged, 
			"Loaded" => EventInfoEventType.Loaded, 
			"VIStopped" => EventInfoEventType.VIStopped, 
			_ => EventInfoEventType.Loaded, 
		};
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "e", Justification = "TODO")]
	public void DoGenericEventAction(object sender, string name, EventArgs e)
	{
		EventInfoEventType eventType = ConvertNameToEventType(name);
		DoEventAction(sender, eventType, string.Empty);
	}

	private void DoEventAction(object sender, EventInfoEventType eventType, string propertyName)
	{
		FrameworkElement val = (FrameworkElement)((sender is FrameworkElement) ? sender : null);
		if (val == null)
		{
			return;
		}
		_currentElement = val;
		List<PanelEventTableEntry> eventInfo = EventTable.GetEventInfo(val.Name, eventType);
		foreach (PanelEventTableEntry item in eventInfo)
		{
			if (eventType == EventInfoEventType.PropertyChanged && !string.IsNullOrEmpty((string)item.EventData) && propertyName != (string)item.EventData)
			{
				continue;
			}
			if (item.ActionType == EventInfoActionType.RunAnimation)
			{
				RunAnimation(item);
				continue;
			}
			if (item.ActionType == EventInfoActionType.SetPropertyValue || item.ActionType == EventInfoActionType.Script)
			{
				DoScriptAction(val, item);
				continue;
			}
			throw new ArgumentException("Unsupported event action");
		}
	}

	private void DoScriptAction(FrameworkElement el, PanelEventTableEntry evtInfo)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		string expression = ((evtInfo.ActionType != EventInfoActionType.SetPropertyValue) ? XamlUnescapeChars(evtInfo.EventScriptActionInfo.Script) : MakePythonScript(el, evtInfo.EventSetPropertyActionInfo));
		string errorMessage = PythonSupport.ExecuteScript(expression);
		if (string.IsNullOrEmpty(errorMessage))
		{
			return;
		}
		errorMessage = FilterErrorMessage(errorMessage);
		string message;
		MessageBoxButton button;
		if (_runningVI != null && _runningVI.IsRunning)
		{
			message = "Error (OK=continue, Cancel=Abort)";
			button = (MessageBoxButton)1;
		}
		else
		{
			message = "Error";
			button = (MessageBoxButton)0;
		}
		if (SuppressErrorMessages)
		{
			return;
		}
		((DependencyObject)el).Dispatcher.BeginInvoke((Action)(() =>
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Invalid comparison between Unknown and I4
			MessageBoxResult val = NIMessageBox.Show(errorMessage, message, button);
			if ((int)val == 2 && _runningVI != null && _runningVI.IsRunning)
			{
				_viAborted = true;
				_runningVI.Abort();
			}
		}));
	}

	private string FilterErrorMessage(string errorMessage)
	{
		if (_propertyError == ScriptErrors.MissingControlName)
		{
			errorMessage = "Cannot find control " + _missingControlName;
		}
		else if (_propertyError == ScriptErrors.MissingPropertyName)
		{
			errorMessage = "Cannot find control name or cannot find attached property on the current control: " + _missingControlName;
		}
		return errorMessage;
	}

	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "1#", Justification = "Keep interface simple")]
	public object CompilePythonScript(string expression, out string errorMessage)
	{
		return PythonSupport.CompileScript(expression, out errorMessage);
	}

	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "1#", Justification = "Needs only the error string")]
	public static ScriptErrors CheckScript(EventSetPropertyActionInfo info, out string errorMessageReturn)
	{
		ScriptErrors result = ScriptErrors.NoError;
		errorMessageReturn = string.Empty;
		if (string.IsNullOrEmpty(info.ControlName))
		{
			result = ScriptErrors.MissingControlName;
		}
		if (string.IsNullOrEmpty(info.PropertyName))
		{
			result = ScriptErrors.MissingPropertyName;
		}
		FrontPanelRunTimeSupport frontPanelRunTimeSupport = new FrontPanelRunTimeSupport(null, null);
		string expression = frontPanelRunTimeSupport.MakePythonScript(null, info);
		object obj = frontPanelRunTimeSupport.CompilePythonScript(expression, out errorMessageReturn);
		if (obj == null)
		{
			result = ScriptErrors.ScriptError;
		}
		return result;
	}

	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "1#", Justification = "Needs only the error string")]
	public static ScriptErrors CheckScript(EventScriptActionInfo info, out string errorMessageReturn)
	{
		ScriptErrors result = ScriptErrors.NoError;
		FrontPanelRunTimeSupport frontPanelRunTimeSupport = new FrontPanelRunTimeSupport(null, null);
		string expression = XamlUnescapeChars(info.Script);
		object obj = frontPanelRunTimeSupport.CompilePythonScript(expression, out errorMessageReturn);
		if (obj == null)
		{
			result = ScriptErrors.ScriptError;
		}
		return result;
	}

	public string MakePythonScript(FrameworkElement el, EventSetPropertyActionInfo eventSetPropertyActionInfo)
	{
		string text = eventSetPropertyActionInfo.PropertyValue;
		if (el != null && eventSetPropertyActionInfo.PropertyValueBehavior == PropertyValueBehaviors.Constant)
		{
			GetPropertyNameAndOwner(eventSetPropertyActionInfo.ControlName + "." + eventSetPropertyActionInfo.PropertyName, out var _, out var _, out var t);
			if ((object)t != null)
			{
				PropertyInfo property = t.GetProperty(eventSetPropertyActionInfo.PropertyName);
				if ((object)property != null)
				{
					Type propertyType = property.PropertyType;
					if ((object)propertyType != null)
					{
						if ((object)propertyType == typeof(string))
						{
							text = "\"" + text + "\"";
						}
						else if ((object)propertyType == typeof(bool))
						{
							text = ((string.Compare(text, "false", StringComparison.OrdinalIgnoreCase) != 0) ? "True" : "False");
						}
						else if ((object)propertyType == typeof(Brush))
						{
							text = "runtime.Color(\"" + text + "\")";
						}
						else if ((object)propertyType == typeof(object))
						{
							text = "\"" + text + "\"";
						}
					}
				}
			}
		}
		string empty = string.Empty;
		XamlUnescapeChars(eventSetPropertyActionInfo.PropertyValue);
		empty += "from math import *\n";
		if (eventSetPropertyActionInfo.PropertyValueBehavior == PropertyValueBehaviors.Constant)
		{
			string text2 = empty;
			empty = text2 + "runtime.SetProperty(\"" + eventSetPropertyActionInfo.ControlName + "." + eventSetPropertyActionInfo.PropertyName + "\", (" + text + "))";
		}
		else if (eventSetPropertyActionInfo.PropertyValueBehavior == PropertyValueBehaviors.Property)
		{
			string text3 = empty;
			empty = text3 + "runtime.SetProperty(\"" + eventSetPropertyActionInfo.ControlName + "." + eventSetPropertyActionInfo.PropertyName + "\", runtime.GetProperty(\"" + text.TrimStart(new char[1] { ' ' }) + "\"))";
		}
		return empty;
	}

	private Type ParseAttachedProperty(FrameworkElement el, string name, out string propName)
	{
		string[] names = name.Split(new char[1] { '.' });
		BindingFlags bindingAttr = BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy;
		if (name.Contains("."))
		{
			for (DependencyObject val = (DependencyObject)(object)el; val != null; val = VisualTreeHelper.GetParent(val))
			{
				FieldInfo[] fields = ((object)val).GetType().GetFields(bindingAttr);
				Type type = null;
				FieldInfo[] array = fields;
				foreach (FieldInfo fieldInfo in array)
				{
					if (fieldInfo.Name == names[1] + "Property" && fieldInfo.DeclaringType.Name == names[0])
					{
						type = fieldInfo.DeclaringType;
						break;
					}
				}
				if ((object)type != null)
				{
					propName = names[1];
					return type;
				}
			}
			Type type2 = GetType().Assembly.GetExportedTypes().Find((Type t) => string.CompareOrdinal(t.Name, names[0]) == 0);
			if ((object)type2 != null)
			{
				FieldInfo fieldInfo2 = type2.GetFields(bindingAttr).Find((FieldInfo f) => string.CompareOrdinal(f.Name, names[1] + "Property") == 0);
				if ((object)fieldInfo2 != null)
				{
					propName = names[1];
					return type2;
				}
			}
		}
		propName = string.Empty;
		return null;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private string ConvertToXamlName(string name)
	{
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		for (int i = 0; i < name.Length; i++)
		{
			if (char.IsLetterOrDigit(name[i]) || name[i] == '_')
			{
				stringWriter.Write(name[i]);
			}
		}
		return stringWriter.ToString();
	}

	private void GetPropertyNameAndOwner(string name, out string propName, out FrameworkElement owner, out Type t)
	{
		propName = name;
		FrameworkElement val = _currentElement;
		t = ((object)val).GetType();
		if (Enumerable.Contains(name, '.'))
		{
			string[] array = name.Split(new char[1] { '.' });
			string text = ConvertToXamlName(array[0]);
			object obj = _root.FindName(text);
			val = (FrameworkElement)((obj is FrameworkElement) ? obj : null);
			if (val == null)
			{
				object obj2 = _currentElement.FindName(text);
				val = (FrameworkElement)((obj2 is FrameworkElement) ? obj2 : null);
			}
			if (val != null)
			{
				t = ((object)val).GetType();
				propName = array[1];
				if (array.Length > 2)
				{
					string text2 = array[1];
					for (int i = 2; i < array.Length; i++)
					{
						text2 = text2 + "." + array[i];
					}
					t = ParseAttachedProperty(val, text2, out propName);
				}
			}
			else
			{
				val = _currentElement;
				t = ParseAttachedProperty(val, name, out propName);
			}
		}
		owner = val;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private object ConvertValue(Type type, object value)
	{
		object[] customAttributes = type.GetCustomAttributes(typeof(TypeConverterAttribute), inherit: false);
		if (customAttributes.Any())
		{
			TypeConverterAttribute typeConverterAttribute = customAttributes[0] as TypeConverterAttribute;
			TypeConverter typeConverter = Activator.CreateInstance(type.Assembly.GetType(typeConverterAttribute.ConverterTypeName.Split(new char[1] { ',' })[0])) as TypeConverter;
			if (typeConverter.CanConvertFrom(value.GetType()))
			{
				return typeConverter.ConvertFrom(value);
			}
			return null;
		}
		return Convert.ChangeType(value, type, CultureInfo.CurrentCulture);
	}

	public void SetProperty(string name, object value)
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected Obj, but got Unknown
		string propName = null;
		Type t = null;
		FrameworkElement owner = null;
		GetPropertyNameAndOwner(name, out propName, out owner, out t);
		bool flag = true;
		if (owner != null && (object)t != null && !string.IsNullOrEmpty(propName))
		{
			flag = false;
			PropertyInfo property = t.GetProperty(propName, BindingFlags.Instance | BindingFlags.Public);
			if ((object)property != null)
			{
				if (!property.PropertyType.IsAssignableFrom(value.GetType()))
				{
					object value2 = ConvertValue(property.PropertyType, value);
					property.SetValue(owner, value2, null);
				}
				else
				{
					property.SetValue(owner, value, null);
				}
			}
			else
			{
				BindingFlags bindingAttr = BindingFlags.Static | BindingFlags.Public;
				FieldInfo field = t.GetField(propName + "Property", bindingAttr);
				if ((object)field != null)
				{
					DependencyProperty val = (DependencyProperty)field.GetValue(null);
					string name2 = "Get" + propName;
					MethodInfo method = field.DeclaringType.GetMethod(name2, bindingAttr);
					Type parameterType = method.ReturnParameter.ParameterType;
					if (!parameterType.IsAssignableFrom(value.GetType()))
					{
						object obj = ConvertValue(parameterType, value);
						((DependencyObject)owner).SetValue(val, obj);
					}
					else
					{
						((DependencyObject)owner).SetValue(val, value);
					}
				}
				else
				{
					flag = true;
				}
			}
		}
		if (flag)
		{
			if (owner == null)
			{
				_propertyError = ScriptErrors.MissingControlName;
			}
			else
			{
				_propertyError = ScriptErrors.MissingPropertyName;
			}
			_missingControlName = name;
			throw new ArgumentException("Bad input argument");
		}
	}

	public object GetProperty(string name)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected Obj, but got Unknown
		Type t = null;
		string propName = null;
		FrameworkElement owner = null;
		GetPropertyNameAndOwner(name, out propName, out owner, out t);
		if (owner != null && (object)t != null && !string.IsNullOrEmpty(propName))
		{
			PropertyInfo property = t.GetProperty(propName);
			if ((object)property != null)
			{
				return property.GetValue(owner, null);
			}
			FieldInfo field = t.GetField(propName + "Property", BindingFlags.Static | BindingFlags.Public);
			if ((object)field != null)
			{
				DependencyProperty val = (DependencyProperty)field.GetValue(null);
				return ((DependencyObject)owner).GetValue(val);
			}
			return null;
		}
		if (owner == null)
		{
			_propertyError = ScriptErrors.MissingControlName;
		}
		else
		{
			_propertyError = ScriptErrors.MissingPropertyName;
		}
		_missingControlName = name;
		throw new ArgumentException("Bad input argument");
	}

	public object Color(string name)
	{
		PropertyInfo property = typeof(System.Windows.Media.Brushes).GetProperty(name, BindingFlags.Static | BindingFlags.Public);
		if ((object)property != null)
		{
			return property.GetValue(null, null);
		}
		return System.Windows.Media.Brushes.Black;
	}

	public void StartAnimation(string name)
	{
		string text = name;
		FrameworkElement val = _currentElement;
		if (Enumerable.Contains(name, '.'))
		{
			string[] array = name.Split(new char[1] { '.' });
			object obj = ((FrameworkElement)_content).FindName(array[0]);
			val = (FrameworkElement)((obj is FrameworkElement) ? obj : null);
			text = array[1];
		}
		object obj2 = val.Resources[(object)text];
		Storyboard val2 = (Storyboard)((obj2 is Storyboard) ? obj2 : null);
		val2.Begin();
	}

	public void StopAnimation(string name)
	{
		string text = name;
		FrameworkElement val = _currentElement;
		if (Enumerable.Contains(name, '.'))
		{
			string[] array = name.Split(new char[1] { '.' });
			object obj = ((FrameworkElement)_content).FindName(array[0]);
			val = (FrameworkElement)((obj is FrameworkElement) ? obj : null);
			text = array[1];
		}
		object obj2 = val.Resources[(object)text];
		Storyboard val2 = (Storyboard)((obj2 is Storyboard) ? obj2 : null);
		val2.Stop();
	}

	private void RunAnimation(PanelEventTableEntry evtInfo)
	{
		if (string.IsNullOrEmpty(evtInfo.EventAnimationActionInfo.AnimationName))
		{
			return;
		}
		Storyboard controlStoryboard = null;
		Storyboard labelStoryboard = null;
		FindStoryboard(evtInfo.EventAnimationActionInfo, ref controlStoryboard, ref labelStoryboard);
		if (controlStoryboard == null)
		{
			return;
		}
		if (evtInfo.EventAnimationActionInfo.AnimOp == AnimationOperation.Start)
		{
			controlStoryboard.Begin();
			if (labelStoryboard != null)
			{
				labelStoryboard.Begin();
			}
			return;
		}
		if (evtInfo.EventAnimationActionInfo.AnimOp == AnimationOperation.Stop)
		{
			controlStoryboard.Stop();
			if (labelStoryboard != null)
			{
				labelStoryboard.Stop();
			}
			return;
		}
		throw new ArgumentException("Unknown animation operation");
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM001:EventHandlerMethodsArePrivateOrProtected", Justification = "TODO")]
	public void OnPanelLoaded(object sender, RoutedEventArgs e)
	{
		if (_runningVI != null)
		{
			_runningVI.ExecutionStopped += VIExecutionStopped;
		}
		foreach (PropertyChangedNotifier propertyNotifier in _propertyNotifiers)
		{
			propertyNotifier.Enabled = true;
		}
		((DependencyObject)Root).Dispatcher.BeginInvoke((Action)(() =>
		{
			foreach (PanelEventTableKey key in EventTable.Keys)
			{
				if (key.KeyType == EventInfoEventType.Loaded)
				{
					object obj = ((FrameworkElement)_content).FindName(key.KeyName);
					FrameworkElement val = (FrameworkElement)((obj is FrameworkElement) ? obj : null);
					if (val != null)
					{
						DoEventAction(val, EventInfoEventType.Loaded, string.Empty);
					}
				}
			}
		}));
	}

	private void AddPropertyChangedNotifier(FrameworkElement f, string propertyName)
	{
		PropertyChangedNotifier item = new PropertyChangedNotifier(this, f, propertyName);
		_propertyNotifiers.Add(item);
	}

	public void PropertyChanged(FrameworkElement element, string propertyName)
	{
		DoEventAction(element, EventInfoEventType.PropertyChanged, propertyName);
	}

	public static string XamlEscapeChars(string expression)
	{
		string text = string.Empty;
		if (expression != null)
		{
			text = expression.Replace("\n", "$nl;").Replace("\r", "$cr;").Replace(" ", "$sp;")
				.Replace("\t", "$ta;");
			if (text.Contains("{") || text.Contains("}"))
			{
				text = "{}" + text;
			}
		}
		return text;
	}

	public static string XamlUnescapeChars(string expression)
	{
		string text = string.Empty;
		if (expression != null)
		{
			text = expression.Replace("$nl;", "\n").Replace("$cr;", "\r").Replace("$sp;", " ")
				.Replace("$ta;", "\t");
			if (text.StartsWith("{}", StringComparison.Ordinal))
			{
				text = text.Substring(2);
			}
		}
		return text;
	}
}
