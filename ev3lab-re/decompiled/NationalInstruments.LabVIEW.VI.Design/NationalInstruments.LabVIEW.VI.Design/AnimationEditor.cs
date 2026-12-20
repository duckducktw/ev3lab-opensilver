using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using NationalInstruments.Controls;
using NationalInstruments.LabVIEW.FrontPanelRuntime;
using NationalInstruments.LabVIEW.VI.Designer.Internal;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class AnimationEditor : UserControl, IAnimationEditorInteractorTarget
{
	private List<string> _propertyNameList = new List<string>();

	private ComboBox _propertyListCombo;

	private Dictionary<FrameworkElement, FrameworkElement> _buttonLookup = new Dictionary<FrameworkElement, FrameworkElement>();

	private ObservableCollection<TimelineData> _timelines = new ObservableCollection<TimelineData>();

	private List<ThumbSelectedInfo> _timelineThumbSelections = new List<ThumbSelectedInfo>();

	private FrameworkElement _selectedElement;

	private AnimationEditorInteractor _interactor;

	private static string[] _repeatBehaviorNames = new string[4] { "1x", "2x", "3x", "Forever" };

	public static readonly DependencyProperty TriggerProperty = DependencyProperty.Register("Trigger", typeof(EventInfoEventType), typeof(AnimationEditor), (PropertyMetadata)null);

	public static readonly DependencyProperty AutoReverseProperty = DependencyProperty.Register("AutoReverse", typeof(bool), typeof(AnimationEditor), new PropertyMetadata((PropertyChangedCallback)OnAutoReverseChanged));

	public static readonly DependencyProperty RepeatBehaviorProperty = DependencyProperty.Register("RepeatBehavior", typeof(RepeatBehavior), typeof(AnimationEditor), new PropertyMetadata((PropertyChangedCallback)OnRepeatBehaviorChanged));

	public static readonly DependencyProperty StoryboardProperty = DependencyProperty.Register("Storyboard", typeof(Storyboard), typeof(AnimationEditor), (PropertyMetadata)null);

	public static readonly DependencyProperty PropertyTriggerProperty = DependencyProperty.Register("PropertyTrigger", typeof(string), typeof(AnimationEditor), (PropertyMetadata)null);









	internal AnimationEditorInteractor Interactor => _interactor;

	internal Dictionary<FrameworkElement, FrameworkElement> ButtonLookup => _buttonLookup;

	internal ObservableCollection<TimelineData> Timelines => _timelines;

	internal List<ThumbSelectedInfo> TimelineThumbSelections => _timelineThumbSelections;

	public EventInfoEventType Trigger
	{
		get
		{
			return (EventInfoEventType)((DependencyObject)this).GetValue(TriggerProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TriggerProperty, (object)value);
		}
	}

	public bool AutoReverse
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(AutoReverseProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(AutoReverseProperty, (object)value);
		}
	}

	public RepeatBehavior RepeatBehavior
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (RepeatBehavior)((DependencyObject)this).GetValue(RepeatBehaviorProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(RepeatBehaviorProperty, (object)value);
		}
	}

	public Storyboard Storyboard
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Storyboard)((DependencyObject)this).GetValue(StoryboardProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(StoryboardProperty, (object)value);
		}
	}

	public string PropertyTrigger
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(PropertyTriggerProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PropertyTriggerProperty, (object)value);
		}
	}

	FrameworkElement IAnimationEditorInteractorTarget.SelectedElement => _selectedElement;

	List<string> IAnimationEditorInteractorTarget.PropertyNameList => _propertyNameList;

	Dictionary<FrameworkElement, FrameworkElement> IAnimationEditorInteractorTarget.ButtonLookup => _buttonLookup;

	ObservableCollection<TimelineData> IAnimationEditorInteractorTarget.Timelines => _timelines;

	List<ThumbSelectedInfo> IAnimationEditorInteractorTarget.TimelineThumbSelections => _timelineThumbSelections;

	StackPanel IAnimationEditorInteractorTarget.PropertyList => PropertyList;

	public AnimationEditor()
	{
		InitializeComponent();
		_interactor = new AnimationEditorInteractor(this);
		TimelineViewer.TimelineSource = _timelines;
		TimelineViewer.TimelineDataChanged += TimelineDataChanged;
		TimelineViewer.TimelineDataSelectedEvent += TimelineDataSelected;
		TimelineViewer.TimelineViewerScrolled += TimelineViewerScrolled;
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected Obj, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected Obj, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected Obj, but got Unknown
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		_ = (Panel)sender;
		_selectedElement = ((GenericAnimation)((FrameworkElement)this).DataContext).SelectedElement;
		if (((PresentationFrameworkCollection<UIElement>)(object)((Panel)PropertyList).Children).Count != 0)
		{
			return;
		}
		UpdatePropertyList(_selectedElement);
		UpdatePropertyTriggerList(_selectedElement);
		DataTemplate val = (DataTemplate)((FrameworkElement)this).Resources[(object)"NewProperty"];
		FrameworkElement val2 = (FrameworkElement)val.LoadContent();
		if (val2 != null)
		{
			StackPanel val3 = (StackPanel)val2;
			object obj = ((FrameworkElement)val3).FindName("NewPropertyCombo");
			_propertyListCombo = (ComboBox)((obj is ComboBox) ? obj : null);
			if (_propertyListCombo != null)
			{
				((Selector)_propertyListCombo).SelectionChanged += ComboBoxSelectionChanged;
				((FrameworkElement)_propertyListCombo).DataContext = _propertyNameList;
				((Selector)_propertyListCombo).SelectedIndex = 0;
			}
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)PropertyList).Children).Add((UIElement)(object)val2);
		}
		if (Storyboard != null && Storyboard.Children != null)
		{
			foreach (Timeline item in (PresentationFrameworkCollection<Timeline>)(object)Storyboard.Children)
			{
				string propName = AddPropertyItem(item);
				RemoveProperty(propName);
			}
		}
		((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
		{
			TimelineViewer.ScrollOffset = ((GenericAnimation)((FrameworkElement)this).DataContext).ScrollOffset;
		}));
		FieldInfo[] fields = typeof(EventInfoEventType).GetFields(BindingFlags.Static | BindingFlags.Public);
		Collection<string> collection = new Collection<string>();
		XamlElement xamlElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)_selectedElement);
		int num = 0;
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			if (fieldInfo.Name == "VIStopped")
			{
				continue;
			}
			if (xamlElement.ReflectedType.IsSubclassOf(typeof(ButtonBase)))
			{
				if (fieldInfo.Name == "MouseLeftButtonDown" || fieldInfo.Name == "MouseLeftButtonUp")
				{
					continue;
				}
			}
			else if (fieldInfo.Name == "Click")
			{
				continue;
			}
			collection.Add(fieldInfo.Name);
			num++;
		}
		((ItemsControl)_triggerCombo).ItemsSource = collection;
		((Selector)_triggerCombo).SelectedIndex = AnimationTriggers.TriggerToItemIndex(xamlElement, Trigger);
		if (Trigger == EventInfoEventType.PropertyChanged)
		{
			((Control)_propertyTriggerCombo).IsEnabled = true;
			((Selector)_propertyTriggerCombo).SelectedIndex = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)_propertyTriggerCombo).Items).IndexOf((object)PropertyTrigger);
		}
		else
		{
			((Control)_propertyTriggerCombo).IsEnabled = false;
		}
		((ItemsControl)_repeatBehaviorCombo).ItemsSource = _repeatBehaviorNames;
		((Selector)_repeatBehaviorCombo).SelectedItem = (string)new RepeatBehaviorConverter().Convert(RepeatBehavior, typeof(RepeatBehavior), null, CultureInfo.CurrentCulture);
		((ToggleButton)_autoreverseCheck).IsChecked = AutoReverse;
	}

	private void UpdatePropertyList(FrameworkElement frameworkElement)
	{
		_propertyNameList.Add("Add Property");
		FrontPanelModelElement frontPanelModelElement = (FrontPanelModelElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)frameworkElement);
		IEnumerable<PropertyEntry> propertiesNoAnimations = frontPanelModelElement.GetPropertiesNoAnimations();
		foreach (PropertyEntry info in propertiesNoAnimations)
		{
			if ((object)info.PropertyType == typeof(double) && !info.IsReadOnly && !info.PropertyName.StartsWith("ControlStateProperties", StringComparison.Ordinal))
			{
				_propertyNameList.Add(info.PropertyName);
			}
			else if (((object)info.PropertyType == typeof(Brush) || (object)info.PropertyType == typeof(SolidColorBrush) || (object)info.PropertyType == typeof(LinearGradientBrush) || (object)info.PropertyType == typeof(RadialGradientBrush)) && !info.IsReadOnly && string.CompareOrdinal(info.DisplayName, "OpacityMask") != 0 && !(frontPanelModelElement is GrouperModelElement) && (typeof(Control).GetProperties().Any((PropertyInfo prop) => prop.Name == info.DisplayName) || typeof(Shape).GetProperties().Any((PropertyInfo prop) => prop.Name == info.DisplayName)))
			{
				_propertyNameList.Add(info.PropertyName);
			}
		}
		for (int num = 0; num < AnimationSpecialProperties.SpecialPropertyNames.Length; num++)
		{
			_propertyNameList.Add(AnimationSpecialProperties.SpecialPropertyNames[num]);
		}
		_propertyNameList.Sort();
	}

	private Brush GetColorValue(Timeline animation, int index)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		if (animation is ColorAnimation)
		{
			if (index != 0)
			{
				return (Brush)new SolidColorBrush(((ColorAnimation)animation).To.Value);
			}
			return (Brush)new SolidColorBrush(((ColorAnimation)animation).From.Value);
		}
		ColorKeyFrame val = ((PresentationFrameworkCollection<ColorKeyFrame>)(object)((ColorAnimationUsingKeyFrames)animation).KeyFrames)[index];
		return (Brush)new SolidColorBrush(val.Value);
	}

	private double GetDoubleValue(Timeline animation, int index)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (animation is DoubleAnimation)
		{
			if (index == 0)
			{
				return ((DoubleAnimation)animation).From.Value;
			}
			return ((DoubleAnimation)animation).To.Value;
		}
		DoubleKeyFrame val = ((PresentationFrameworkCollection<DoubleKeyFrame>)(object)((DoubleAnimationUsingKeyFrames)animation).KeyFrames)[index];
		return val.Value;
	}

	private string AddPropertyItem(Timeline animation)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		string result = string.Empty;
		int count = ((PresentationFrameworkCollection<UIElement>)(object)((Panel)PropertyList).Children).Count;
		DataTemplate val = (DataTemplate)((FrameworkElement)this).Resources[(object)"PropertyItem"];
		FrameworkElement val2 = (FrameworkElement)val.LoadContent();
		if (val2 != null)
		{
			object obj = val2.FindName("TargetPropertyName");
			TextBlock val3 = (TextBlock)((obj is TextBlock) ? obj : null);
			if (val3 != null)
			{
				val3.Text = AnimationSpecialProperties.PropertyPathToName(Storyboard.GetTargetProperty(animation).Path);
				result = val3.Text;
			}
			ConnectDeleteButton(val2);
			CreateTimeline(count - 1, animation);
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)PropertyList).Children).Insert(count - 1, (UIElement)(object)val2);
		}
		return result;
	}

	private void SetupDoubleAnimation(string propertyName, string targetName)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		DoubleAnimationUsingKeyFrames val = new DoubleAnimationUsingKeyFrames();
		if (Enumerable.Contains(AnimationSpecialProperties.SpecialPropertyNames, propertyName))
		{
			XamlElement xamlElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)_selectedElement);
			AnimationSpecialProperties.MaybeAddTransform(xamlElement, propertyName);
		}
		Storyboard.SetTargetProperty((Timeline)(object)val, new PropertyPath(AnimationSpecialProperties.NameToPropertyPath(_selectedElement, propertyName), new object[0]));
		Storyboard.SetTargetName((Timeline)(object)val, targetName);
		((Timeline)val).Duration = (new TimeSpan(0, 0, 0, 0, 200));
		LinearDoubleKeyFrame val2 = new LinearDoubleKeyFrame();
		((DoubleKeyFrame)val2).KeyTime = (new TimeSpan(0, 0, 0));
		try
		{
			((DoubleKeyFrame)val2).Value = (double)AnimationValueEditor.CaptureValue(_selectedElement, propertyName);
		}
		catch (ArgumentException)
		{
			((DoubleKeyFrame)val2).Value = 0.0;
		}
		((PresentationFrameworkCollection<DoubleKeyFrame>)(object)val.KeyFrames).Add((DoubleKeyFrame)(object)val2);
		LinearDoubleKeyFrame val3 = new LinearDoubleKeyFrame();
		((DoubleKeyFrame)val3).KeyTime = (new TimeSpan(0, 0, 0, 0, 200));
		try
		{
			((DoubleKeyFrame)val3).Value = (double)AnimationValueEditor.CaptureValue(_selectedElement, propertyName);
		}
		catch (ArgumentException)
		{
			((DoubleKeyFrame)val3).Value = 0.0;
		}
		((PresentationFrameworkCollection<DoubleKeyFrame>)(object)val.KeyFrames).Add((DoubleKeyFrame)(object)val3);
		((PresentationFrameworkCollection<Timeline>)(object)Storyboard.Children).Add((Timeline)(object)val);
		UpdateParentProperty();
		string propName = AddPropertyItem((Timeline)(object)val);
		RemoveProperty(propName);
	}

	private void SetupColorAnimation(string propertyName, string targetName)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Expected Obj, but got Unknown
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Expected Obj, but got Unknown
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Expected Obj, but got Unknown
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Expected Obj, but got Unknown
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Expected Obj, but got Unknown
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		ColorAnimationUsingKeyFrames val = new ColorAnimationUsingKeyFrames();
		XamlElement xamlElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)_selectedElement);
		object valueProperty = xamlElement.GetValueProperty(new PropertyIdentifier(propertyName));
		if (valueProperty == null)
		{
			using IActiveTransaction activeTransaction = xamlElement.TransactionManager.BeginTransaction("Make sure item has a color property", TransactionPurpose.User);
			xamlElement.SetValueProperty(new PropertyIdentifier(propertyName), (object)new SolidColorBrush(Colors.Transparent));
			activeTransaction.Commit();
		}
		string text2;
		if (_selectedElement is Shape)
		{
			string text = ((object)_selectedElement).GetType().ToString();
			string[] array = text.Split(new char[1] { '.' });
			text2 = "(" + array[^1] + "." + propertyName + ").(SolidColorBrush.Color)";
		}
		else if (xamlElement is GrouperModelElement)
		{
			string text3 = ((object)_selectedElement).GetType().ToString();
			string[] array2 = text3.Split(new char[1] { '.' });
			text2 = "(ni:" + array2[^1] + "." + propertyName + ").(SolidColorBrush.Color)";
		}
		else
		{
			StringBuilder stringBuilder = new StringBuilder("(FrameworkElement.");
			stringBuilder.Append(propertyName);
			stringBuilder.Append(").(SolidColorBrush.Color)");
			text2 = stringBuilder.ToString();
		}
		Storyboard.SetTargetProperty((Timeline)(object)val, new PropertyPath(text2, new object[0]));
		Storyboard.SetTargetName((Timeline)(object)val, targetName);
		((Timeline)val).Duration = (new TimeSpan(0, 0, 0, 0, 200));
		LinearColorKeyFrame val2 = new LinearColorKeyFrame();
		((ColorKeyFrame)val2).KeyTime = (new TimeSpan(0, 0, 0));
		try
		{
			Brush value = (Brush)AnimationValueEditor.CaptureValue(_selectedElement, propertyName);
			((ColorKeyFrame)val2).Value = AnimationValueEditor.GetColorFromBrush(value);
		}
		catch (ArgumentException)
		{
			((ColorKeyFrame)val2).Value = Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		}
		((PresentationFrameworkCollection<ColorKeyFrame>)(object)val.KeyFrames).Add((ColorKeyFrame)(object)val2);
		LinearColorKeyFrame val3 = new LinearColorKeyFrame();
		((ColorKeyFrame)val3).KeyTime = (new TimeSpan(0, 0, 0, 0, 200));
		try
		{
			Brush value2 = (Brush)AnimationValueEditor.CaptureValue(_selectedElement, propertyName);
			((ColorKeyFrame)val3).Value = AnimationValueEditor.GetColorFromBrush(value2);
		}
		catch (ArgumentException)
		{
			((ColorKeyFrame)val3).Value = Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		}
		((PresentationFrameworkCollection<ColorKeyFrame>)(object)val.KeyFrames).Add((ColorKeyFrame)(object)val3);
		((PresentationFrameworkCollection<Timeline>)(object)Storyboard.Children).Add((Timeline)(object)val);
		UpdateParentProperty();
		string propName = AddPropertyItem((Timeline)(object)val);
		RemoveProperty(propName);
	}

	private void ComboBoxSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ComboBox val = (ComboBox)sender;
		if (e.AddedItems.Count != 0)
		{
			string propertyName = (string)e.AddedItems[0];
			if (((Selector)val).SelectedIndex != 0)
			{
				_interactor.OnComboBoxSelectionChanged(val, propertyName);
			}
		}
	}

	private void RemoveProperty(string propName)
	{
		_propertyNameList.Remove(propName);
		((FrameworkElement)_propertyListCombo).DataContext = null;
		((FrameworkElement)_propertyListCombo).DataContext = _propertyNameList;
		((Selector)_propertyListCombo).SelectedIndex = 0;
	}

	private void ConnectDeleteButton(FrameworkElement frameworkElement)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		object obj = frameworkElement.FindName("DeleteButton");
		Divelements.SandRibbon.Button val = (Divelements.SandRibbon.Button)((obj is Divelements.SandRibbon.Button) ? obj : null);
		if (val != null)
		{
			
			_buttonLookup[(FrameworkElement)(object)val] = frameworkElement;
		}
	}

	private void OnDeleteProperty(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		Divelements.SandRibbon.Button deleteButton = (Divelements.SandRibbon.Button)sender;
		Interactor.OnDeleteProperty(deleteButton);
	}

	private TimelineData CreateTimeline(int propIndex, Timeline animation)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		TimelineData timelineData = new TimelineData();
		if (propIndex > 0)
		{
			timelineData.DesiredHeight = _timelines[propIndex - 1].DesiredHeight;
		}
		else
		{
			int count = ((PresentationFrameworkCollection<UIElement>)(object)((Panel)PropertyList).Children).Count;
			FrameworkElement val = (FrameworkElement)((PresentationFrameworkCollection<UIElement>)(object)((Panel)PropertyList).Children)[count - 1];
			((UIElement)val).Measure(new Size(double.MaxValue, double.MaxValue));
			Size desiredSize = ((UIElement)val).DesiredSize;
			timelineData.DesiredHeight = desiredSize.Height;
		}
		if (animation != null)
		{
			int num = (int)animation.BeginTime.Value.TotalMilliseconds;
			Duration duration = animation.Duration;
			int time = num + (int)duration.TimeSpan.TotalMilliseconds;
			if (animation is DoubleAnimation)
			{
				Collection<TimelineKeyFrameData> collection = new Collection<TimelineKeyFrameData>();
				TimelineKeyFrameData item = new TimelineKeyFrameData((int)animation.BeginTime.Value.TotalMilliseconds, ((DoubleAnimation)animation).From.Value.ToString("G5", CultureInfo.CurrentCulture));
				collection.Add(item);
				item = new TimelineKeyFrameData(time, ((DoubleAnimation)animation).To.Value.ToString("G5", CultureInfo.CurrentCulture));
				collection.Add(item);
				timelineData.SupportsKeyFrames = false;
				timelineData.KeyFrames = collection;
			}
			else if (animation is DoubleAnimationUsingKeyFrames)
			{
				int num2 = 0;
				Collection<TimelineKeyFrameData> collection2 = new Collection<TimelineKeyFrameData>();
				int count2 = ((PresentationFrameworkCollection<DoubleKeyFrame>)(object)((DoubleAnimationUsingKeyFrames)animation).KeyFrames).Count;
				for (int i = 0; i < count2; i++)
				{
					int num3 = 0;
					if (i == 0)
					{
						num2 = (int)animation.BeginTime.Value.TotalMilliseconds;
						num3 = num2;
					}
					else
					{
						int num4 = num2;
						KeyTime keyTime = ((PresentationFrameworkCollection<DoubleKeyFrame>)(object)((DoubleAnimationUsingKeyFrames)animation).KeyFrames)[i].KeyTime;
						num3 = num4 + (int)keyTime.TimeSpan.TotalMilliseconds;
					}
					TimelineKeyFrameData item2 = new TimelineKeyFrameData(num3, ((PresentationFrameworkCollection<DoubleKeyFrame>)(object)((DoubleAnimationUsingKeyFrames)animation).KeyFrames)[i].Value.ToString("G5", CultureInfo.CurrentCulture));
					collection2.Add(item2);
				}
				timelineData.SupportsKeyFrames = true;
				timelineData.KeyFrames = collection2;
			}
			else if (animation is ColorAnimation)
			{
				Collection<TimelineKeyFrameData> collection3 = new Collection<TimelineKeyFrameData>();
				TimelineKeyFrameData item3 = new TimelineKeyFrameData((int)animation.BeginTime.Value.TotalMilliseconds, ((ColorAnimation)animation).From);
				collection3.Add(item3);
				item3 = new TimelineKeyFrameData(time, ((ColorAnimation)animation).To);
				collection3.Add(item3);
				timelineData.SupportsKeyFrames = false;
				timelineData.KeyFrames = collection3;
			}
			else if (animation is ColorAnimationUsingKeyFrames)
			{
				int num5 = 0;
				Collection<TimelineKeyFrameData> collection4 = new Collection<TimelineKeyFrameData>();
				int count3 = ((PresentationFrameworkCollection<ColorKeyFrame>)(object)((ColorAnimationUsingKeyFrames)animation).KeyFrames).Count;
				for (int j = 0; j < count3; j++)
				{
					int num6 = 0;
					if (j == 0)
					{
						num5 = (int)animation.BeginTime.Value.TotalMilliseconds;
						num6 = num5;
					}
					else
					{
						int num7 = num5;
						KeyTime keyTime2 = ((PresentationFrameworkCollection<ColorKeyFrame>)(object)((ColorAnimationUsingKeyFrames)animation).KeyFrames)[j].KeyTime;
						num6 = num7 + (int)keyTime2.TimeSpan.TotalMilliseconds;
					}
					TimelineKeyFrameData item4 = new TimelineKeyFrameData(num6, ((PresentationFrameworkCollection<ColorKeyFrame>)(object)((ColorAnimationUsingKeyFrames)animation).KeyFrames)[j].Value);
					collection4.Add(item4);
				}
				timelineData.SupportsKeyFrames = true;
				timelineData.KeyFrames = collection4;
			}
		}
		_timelines.Insert(propIndex, timelineData);
		ThumbSelectedInfo thumbSelectedInfo = new ThumbSelectedInfo();
		thumbSelectedInfo.Animation = animation;
		_timelineThumbSelections.Insert(propIndex, thumbSelectedInfo);
		return timelineData;
	}

	private void TimelineDataSelected(object sender, TimelineDataSelectedEventArgs e)
	{
		int timelineIndex = e.TimelineIndex;
		ThumbSelectedInfo thumbSelectedInfo = _timelineThumbSelections[timelineIndex];
		thumbSelectedInfo.KeyframeIndex = e.KeyFrameIndex;
		thumbSelectedInfo.UpdateValue();
		TimelineData timelineData = (TimelineData)e.TimelineData;
		bool displayDeleteButton = e.KeyFrameIndex != 0 && e.KeyFrameIndex != timelineData.KeyFrames.Count - 1;
		AnimationValueEditor animationValueEditor = new AnimationValueEditor();
		animationValueEditor.EditValue(this, _selectedElement, thumbSelectedInfo, e.Thumb, displayDeleteButton, _timelines, Storyboard);
	}

	private void TimelineDataChanged(object sender, TimelineRangeChangedEventArgs e)
	{
		Interactor.TimelineDataChanged(e.TimelineIndex, e.NewRange);
	}

	public void UpdateParentProperty()
	{
		GenericAnimation genericAnimation = (GenericAnimation)((FrameworkElement)this).DataContext;
		Storyboard storyboard = genericAnimation.Storyboard;
		genericAnimation.Storyboard = null;
		genericAnimation.Storyboard = storyboard;
	}

	private void TriggerChanged(object sender, SelectionChangedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		int selectedIndex = ((Selector)(ComboBox)sender).SelectedIndex;
		XamlElement selectedElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)_selectedElement);
		EventInfoEventType eventInfoEventType = AnimationTriggers.TriggerIndexToEvent(selectedElement, selectedIndex);
		if (Trigger != eventInfoEventType)
		{
			Trigger = eventInfoEventType;
			UpdateParentProperty();
			((Control)_propertyTriggerCombo).IsEnabled = eventInfoEventType == EventInfoEventType.PropertyChanged;
		}
	}

	private void PropertyTriggerChanged(object sender, SelectionChangedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		string text = (string)((Selector)(ComboBox)sender).SelectedItem;
		if (PropertyTrigger == null || string.Compare(PropertyTrigger, text, StringComparison.Ordinal) != 0)
		{
			PropertyTrigger = text;
			UpdateParentProperty();
		}
	}

	private void UpdatePropertyTriggerList(FrameworkElement frameworkElement)
	{
		List<string> list = new List<string>();
		FrontPanelModelElement frontPanelModelElement = (FrontPanelModelElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)frameworkElement);
		IEnumerable<PropertyEntry> propertiesNoAnimations = frontPanelModelElement.GetPropertiesNoAnimations();
		foreach (PropertyEntry item in propertiesNoAnimations)
		{
			if (item.Browsable == EditorBrowsableState.Always && !item.IsReadOnly && string.Compare(item.PropertyName, 0, "ControlMapInfo", 0, 14, StringComparison.Ordinal) != 0 && string.Compare(item.PropertyName, 0, "DesignerNodeProperties", 0, 22, StringComparison.Ordinal) != 0 && string.Compare(item.PropertyName, 0, "AnimationProperties", 0, 19, StringComparison.Ordinal) != 0 && string.Compare(item.PropertyName, 0, "EventProperties", 0, 15, StringComparison.Ordinal) != 0)
			{
				list.Add(item.PropertyName);
			}
		}
		list.Sort();
		foreach (string item2 in list)
		{
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)_propertyTriggerCombo).Items).Add((object)item2);
		}
	}

	private void RepeatBehaviorChanged(object sender, SelectionChangedEventArgs e)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		RepeatBehavior = (RepeatBehavior)new RepeatBehaviorConverter().ConvertBack(e.AddedItems[0], typeof(RepeatBehavior), null, CultureInfo.CurrentCulture);
	}

	private void AutoReverseChecked(object sender, RoutedEventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		AutoReverse = ((ToggleButton)(CheckBox)sender).IsChecked.Value;
	}

	private void AutoReverseUnchecked(object sender, RoutedEventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		AutoReverse = ((ToggleButton)(CheckBox)sender).IsChecked.Value;
	}

	private void TimelineViewerScrolled(object sender, PropertyChangedEventArgs e)
	{
		((GenericAnimation)((FrameworkElement)this).DataContext).ScrollOffset = TimelineViewer.ScrollOffset;
	}

	private void OnStartClick(object sender, RoutedEventArgs e)
	{
		Interactor.OnStartClick();
	}

	private void SetProperty(XamlElement xamlElement, string propertyNameIn, object value)
	{
		string text = AnimationSpecialProperties.PropertyPathToName(propertyNameIn);
		if (AnimationSpecialProperties.IsSpecialProperty(text))
		{
			AnimationSpecialProperties.SetSpecialPropertyValue(xamlElement, text, value);
		}
		else if (text.Contains("."))
		{
			string text2 = text;
			if (text.StartsWith("(", StringComparison.CurrentCulture) && text.EndsWith(")", StringComparison.CurrentCulture))
			{
				text2 = text2.Substring(1, text2.Length - 2);
			}
			string[] array = text2.Split(new char[1] { '.' });
			XamlElement xamlElement2 = xamlElement;
			BindingFlags bindingAttr = BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy;
			while (xamlElement2 != null)
			{
				FieldInfo[] fields = xamlElement2.ReflectedType.GetFields(bindingAttr);
				Type type = null;
				FieldInfo[] array2 = fields;
				foreach (FieldInfo fieldInfo in array2)
				{
					if (fieldInfo.Name == array[1] + "Property")
					{
						type = fieldInfo.DeclaringType;
						break;
					}
				}
				if ((object)type != null)
				{
					xamlElement.SetValueProperty(new PropertyIdentifier(array[1], type), value, useTransactions: false);
					break;
				}
				xamlElement2 = xamlElement2.Parent as XamlElement;
			}
		}
		else
		{
			xamlElement.SetValueProperty(new PropertyIdentifier(text), value, useTransactions: false);
		}
	}

	private void OnEndClick(object sender, RoutedEventArgs e)
	{
		_interactor.OnEndClick();
	}

	private object GetFromValue(Timeline animation)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected Obj, but got Unknown
		if (animation is DoubleAnimation)
		{
			return ((DoubleAnimation)animation).From;
		}
		if (animation is DoubleAnimationUsingKeyFrames)
		{
			return ((PresentationFrameworkCollection<DoubleKeyFrame>)(object)((DoubleAnimationUsingKeyFrames)animation).KeyFrames)[0].Value;
		}
		if (animation is ColorAnimation)
		{
			Color value = ((ColorAnimation)animation).From.Value;
			return (object)new SolidColorBrush(value);
		}
		if (animation is ColorAnimationUsingKeyFrames)
		{
			Color value2 = ((PresentationFrameworkCollection<ColorKeyFrame>)(object)((ColorAnimationUsingKeyFrames)animation).KeyFrames)[0].Value;
			return (object)new SolidColorBrush(value2);
		}
		return null;
	}

	private object GetToValue(Timeline animation)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected Obj, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected Obj, but got Unknown
		if (animation is DoubleAnimation)
		{
			return ((DoubleAnimation)animation).To;
		}
		if (animation is DoubleAnimationUsingKeyFrames)
		{
			int count = ((PresentationFrameworkCollection<DoubleKeyFrame>)(object)((DoubleAnimationUsingKeyFrames)animation).KeyFrames).Count;
			return ((PresentationFrameworkCollection<DoubleKeyFrame>)(object)((DoubleAnimationUsingKeyFrames)animation).KeyFrames)[count - 1].Value;
		}
		if (animation is ColorAnimation)
		{
			Color value = ((ColorAnimation)animation).To.Value;
			return (object)new SolidColorBrush(value);
		}
		if (animation is ColorAnimationUsingKeyFrames)
		{
			int count2 = ((PresentationFrameworkCollection<ColorKeyFrame>)(object)((ColorAnimationUsingKeyFrames)animation).KeyFrames).Count;
			Color value2 = ((PresentationFrameworkCollection<ColorKeyFrame>)(object)((ColorAnimationUsingKeyFrames)animation).KeyFrames)[count2 - 1].Value;
			return (object)new SolidColorBrush(value2);
		}
		return null;
	}

	private static void OnAutoReverseChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		AnimationEditor animationEditor = (AnimationEditor)sender;
		animationEditor.AutoReverseChanged();
	}

	public void AutoReverseChanged()
	{
		if (Storyboard != null)
		{
			((Timeline)Storyboard).AutoReverse = AutoReverse;
			UpdateParentProperty();
		}
	}

	private static void OnRepeatBehaviorChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		AnimationEditor animationEditor = (AnimationEditor)sender;
		animationEditor.RepeatBehaviorPropertyChanged();
	}

	public void RepeatBehaviorPropertyChanged()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (Storyboard != null)
		{
			((Timeline)Storyboard).RepeatBehavior = RepeatBehavior;
			UpdateParentProperty();
		}
	}

	void IAnimationEditorInteractorTarget.SetProperty(XamlElement xamlElement, string propertyNameIn, object value)
	{
		SetProperty(xamlElement, propertyNameIn, value);
	}

	object IAnimationEditorInteractorTarget.GetToValue(Timeline animation)
	{
		return GetToValue(animation);
	}

	void IAnimationEditorInteractorTarget.SetupDoubleAnimation(string propertyName, string targetName)
	{
		SetupDoubleAnimation(propertyName, targetName);
	}

	void IAnimationEditorInteractorTarget.SetupColorAnimation(string propertyName, string targetName)
	{
		SetupColorAnimation(propertyName, targetName);
	}

	void IAnimationEditorInteractorTarget.UpdateParentProperty()
	{
		UpdateParentProperty();
	}

	void IAnimationEditorInteractorTarget.UpdatePropertyList(FrameworkElement frameworkElement)
	{
		UpdatePropertyList(frameworkElement);
	}

	string IAnimationEditorInteractorTarget.AddPropertyItem(Timeline animation)
	{
		return AddPropertyItem(animation);
	}

	void IAnimationEditorInteractorTarget.RemoveProperty(string propName)
	{
		RemoveProperty(propName);
	}

	object IAnimationEditorInteractorTarget.GetFromValue(Timeline animation)
	{
		return GetFromValue(animation);
	}

	[DebuggerNonUserCode]
	static AnimationEditor()
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected Obj, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected Obj, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected Obj, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected Obj, but got Unknown
	}
}
