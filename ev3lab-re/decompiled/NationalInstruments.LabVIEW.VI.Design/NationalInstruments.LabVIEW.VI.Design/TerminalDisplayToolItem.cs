using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class TerminalDisplayToolItem : Grid, ITextEditable
{
	private static readonly Brush _mouseOverBrush = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)192, (byte)192, (byte)192));

	private ParameterCallDirection _type;

	private bool _dragging;

	private bool _highlighted;











	public ParameterCallDirection TerminalDisplayItemType
	{
		get
		{
			return _type;
		}
		set
		{
			((UIElement)_deleteVisual).Visibility = (Visibility)1;
			((UIElement)_leftDragVisual).Visibility = (Visibility)1;
			((UIElement)_rightDragVisual).Visibility = (Visibility)1;
			switch (value)
			{
			case ParameterCallDirection.Output:
				((UIElement)_leftRect).Visibility = (Visibility)0;
				((UIElement)_leftEllipse).Visibility = (Visibility)0;
				((UIElement)_rightRect).Visibility = (Visibility)1;
				((UIElement)_rightEllipse).Visibility = (Visibility)1;
				break;
			case ParameterCallDirection.Input:
				((UIElement)_leftRect).Visibility = (Visibility)1;
				((UIElement)_leftEllipse).Visibility = (Visibility)1;
				((UIElement)_rightRect).Visibility = (Visibility)0;
				((UIElement)_rightEllipse).Visibility = (Visibility)0;
				break;
			case ParameterCallDirection.None:
				((UIElement)_leftRect).Visibility = (Visibility)1;
				((UIElement)_leftEllipse).Visibility = (Visibility)1;
				((UIElement)_rightRect).Visibility = (Visibility)1;
				((UIElement)_rightEllipse).Visibility = (Visibility)1;
				if (Model != null && Model.CallDirection != ParameterCallDirection.None)
				{
					((UIElement)_deleteVisual).Visibility = (Visibility)0;
				}
				break;
			}
			_type = value;
			ShowOrHideMouseOver(Highlighted);
			AdornerManager.GetAdornerManager((DependencyObject)(object)this).RemoveItemAdorners((FrameworkElement)(object)this);
		}
	}

	public bool Dragging
	{
		get
		{
			return _dragging;
		}
		set
		{
			Highlighted = value;
			_dragging = value;
		}
	}

	public DataItem Model => ((FrameworkElement)this).DataContext as DataItem;

	private Path DragVisual
	{
		get
		{
			if (TerminalDisplayItemType != ParameterCallDirection.Input)
			{
				return _rightDragVisual;
			}
			return _leftDragVisual;
		}
	}

	public bool Highlighted
	{
		get
		{
			return _highlighted;
		}
		set
		{
			ShowOrHideMouseOver(value);
			_highlighted = value;
		}
	}

	public TerminalDisplayToolItem()
	{
		InitializeComponent();
		TerminalDisplayItemType = ParameterCallDirection.None;
		Dragging = false;
	}

	private void ShowOrHideMouseOver(bool show)
	{
		((UIElement)DragVisual).Visibility = (!show ? Visibility.Collapsed : Visibility.Visible);
		((Panel)_contentPanel).Background = (Brush)(show ? ((object)_mouseOverBrush) : ((object)Brushes.Transparent));
	}

	public bool CanEditText(FrameworkElement source)
	{
		return (object)source == _textName;
	}

	public void CustomizeTextBox(TextBox box)
	{
	}

	public FrameworkElement EditText(FrameworkElement source, TextEditorNavigation navigate)
	{
		return null;
	}

	public FrameworkElement EditText(FrameworkElement source)
	{
		return (FrameworkElement)(object)_textName;
	}

	public void FinishEdit(FrameworkElement source)
	{
	}

	public string GetText(FrameworkElement source)
	{
		return Model.Name.ToString();
	}

	public void SetText(FrameworkElement source, string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			Model.Name = QualifiedName.Empty;
		}
		else
		{
			Model.Name = new QualifiedName(value);
		}
	}

	[DebuggerNonUserCode]
	static TerminalDisplayToolItem()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
	}
}
