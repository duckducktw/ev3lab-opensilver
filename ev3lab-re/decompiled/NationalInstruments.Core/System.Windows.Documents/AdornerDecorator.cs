using System.Windows.Controls;
using System.Windows.Markup;

namespace System.Windows.Documents;

[ContentProperty("Child")]
public class AdornerDecorator : Control
{
	public static readonly DependencyProperty ContentProperty = DependencyProperty.Register("Child", typeof(FrameworkElement), typeof(AdornerDecorator), new PropertyMetadata((PropertyChangedCallback)ChildChanged));

	private AdornerLayer _adornerLayer;

	private Grid _contentGrid;

	private bool _loaded;

	public AdornerLayer AdornerLayer => _adornerLayer;

	public FrameworkElement Child
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (FrameworkElement)((DependencyObject)this).GetValue(ContentProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ContentProperty, (object)value);
		}
	}

	internal bool IsLoaded => _loaded;

	public AdornerDecorator()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		_adornerLayer = new AdornerLayer(this);
		string text = "<ControlTemplate xmlns='http://schemas.microsoft.com/client/2007' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'><Grid x:Name='_contentGrid' /></ControlTemplate>";
		((Control)this).Template = (ControlTemplate)XamlReader.Load(text);
		((FrameworkElement)this).Loaded += HandleLoaded;
		((FrameworkElement)this).Unloaded += HandleUnloaded;
	}

	public override void OnApplyTemplate()
	{
		FrameworkElement child = Child;
		Child = null;
		base.OnApplyTemplate();
		DependencyObject templateChild = base.GetTemplateChild("_contentGrid");
		_contentGrid = (Grid)(object)((templateChild is Grid) ? templateChild : null);
		Child = child;
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		_loaded = true;
	}

	private void HandleUnloaded(object sender, RoutedEventArgs e)
	{
		_loaded = false;
	}

	private static void ChildChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		((AdornerDecorator)(object)d).OnChildChanged((FrameworkElement)e.NewValue);
	}

	private void OnChildChanged(FrameworkElement newContent)
	{
		if (_contentGrid != null)
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_contentGrid).Children).Clear();
			if (newContent != null)
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)_contentGrid).Children).Add((UIElement)(object)newContent);
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)_contentGrid).Children).Add((UIElement)(object)_adornerLayer);
			}
			((UIElement)this).InvalidateMeasure();
		}
	}

	static AdornerDecorator()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
