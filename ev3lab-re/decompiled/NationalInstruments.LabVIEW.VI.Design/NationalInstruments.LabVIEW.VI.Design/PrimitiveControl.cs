using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class PrimitiveControl : Grid, IElementPresentation
{
	private Primitive _primitive;

	private PrimitiveViewModel _viewModel;

	private bool _recreateContent;


	private string BackgroundTemplateName
	{
		get
		{
			switch (_primitive.Kind)
			{
			case PrimitiveKind.Add:
			case PrimitiveKind.Subtract:
			case PrimitiveKind.Multiply:
			case PrimitiveKind.Divide:
			case PrimitiveKind.ScaleByPowerOf2:
				return "Background_2In1Out_Triangle";
			case PrimitiveKind.And:
			case PrimitiveKind.NotAnd:
				return "Background_2In1Out_Bullet";
			case PrimitiveKind.Or:
			case PrimitiveKind.ExclusiveOr:
			case PrimitiveKind.NotOr:
			case PrimitiveKind.NotExclusiveOr:
				return "Background_2In1Out_Shield";
			case PrimitiveKind.Implies:
				return "Background_2In1Out_House";
			case PrimitiveKind.BooleanToInteger:
			case PrimitiveKind.NumberToBooleanArray:
			case PrimitiveKind.BooleanArrayToNumber:
			case PrimitiveKind.ToTimeStamp:
				return "Background_1In1Out_Bullet";
			case PrimitiveKind.Sign:
			case PrimitiveKind.AbsoluteValue:
			case PrimitiveKind.RoundToNearest:
			case PrimitiveKind.Increment:
			case PrimitiveKind.Decrement:
			case PrimitiveKind.Reciprocal:
			case PrimitiveKind.SquareRoot:
			case PrimitiveKind.Negate:
			case PrimitiveKind.RoundTowardNegativeInfinity:
			case PrimitiveKind.RoundTowardPositiveInfinity:
			case PrimitiveKind.IsEmptyStringPath:
			case PrimitiveKind.IsEqualTo0:
			case PrimitiveKind.IsGreaterOrEqualTo0:
			case PrimitiveKind.IsLessOrEqualTo0:
			case PrimitiveKind.IsNotEqualTo0:
			case PrimitiveKind.IsGreaterThan0:
			case PrimitiveKind.IsLessThan0:
			case PrimitiveKind.IsDecimalDigit:
			case PrimitiveKind.IsHexDigit:
			case PrimitiveKind.IsPrintable:
			case PrimitiveKind.IsWhiteSpace:
			case PrimitiveKind.LexicalClass:
			case PrimitiveKind.IsNotANumberOrPathOrRefnum:
			case PrimitiveKind.IsOctalDigit:
			case PrimitiveKind.ToByteInteger:
			case PrimitiveKind.ToWordInteger:
			case PrimitiveKind.ToLongInteger:
			case PrimitiveKind.ToUnsignedByteInteger:
			case PrimitiveKind.ToUnsignedWordInteger:
			case PrimitiveKind.ToUnsignedLongInteger:
			case PrimitiveKind.ToSinglePrecisionFloat:
			case PrimitiveKind.ToDoublePrecisionFloat:
			case PrimitiveKind.ToExtendedPrecisionFloat:
			case PrimitiveKind.ToSinglePrecisionComplex:
			case PrimitiveKind.ToDoublePrecisionComplex:
			case PrimitiveKind.ToExtendedPrecisionComplex:
			case PrimitiveKind.ToQuadInteger:
			case PrimitiveKind.ToUnsignedQuadInteger:
			case PrimitiveKind.ToUpperCase:
			case PrimitiveKind.ToLowerCase:
			case PrimitiveKind.AddArrayElements:
			case PrimitiveKind.MultiplyArrayElements:
			case PrimitiveKind.OrArrayElements:
			case PrimitiveKind.AndArrayElements:
			case PrimitiveKind.Square:
			case PrimitiveKind.IsEmptyArray:
				return "Background_1In1Out_Triangle";
			case PrimitiveKind.QuotientAndRemainder:
			case PrimitiveKind.Sort1DArray:
			case PrimitiveKind.TickCount:
			case PrimitiveKind.GetDateTimeInSeconds:
			case PrimitiveKind.DateTimeToSeconds:
			case PrimitiveKind.SecondsToDateTime:
			case PrimitiveKind.StringLength:
			case PrimitiveKind.GetDateTimeString:
			case PrimitiveKind.ArraySize:
			case PrimitiveKind.Reverse1DArray:
			case PrimitiveKind.Search1DArray:
			case PrimitiveKind.Interpolate1DArray:
			case PrimitiveKind.Split1DArray:
				return "Background_DefaultRectangle";
			case PrimitiveKind.Not:
			case PrimitiveKind.RandomNumber:
			case PrimitiveKind.StringSubset:
			case PrimitiveKind.FormatValue:
			case PrimitiveKind.Select:
			case PrimitiveKind.MatchPattern:
			case PrimitiveKind.SpreadsheetStringToArray:
			case PrimitiveKind.ArrayToSpreadsheetString:
			case PrimitiveKind.ReplaceSubstring:
			case PrimitiveKind.SearchAndReplaceString:
			case PrimitiveKind.FormatDateTimeString:
				return null;
			default:
				return "Background_DefaultRectangle";
			}
		}
	}

	public PrimitiveControl()
	{
		InitializeComponent();
	}

	private void RecreateContentIfNecessary()
	{
		DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
		if (_recreateContent && designer != null)
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Clear();
			FrameworkElement backgroundContent = GetBackgroundContent();
			FrameworkElement foregroundContent = GetForegroundContent();
			if (backgroundContent != null)
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add((UIElement)(object)backgroundContent);
			}
			if (foregroundContent != null)
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add((UIElement)(object)foregroundContent);
			}
			_recreateContent = false;
		}
	}

	public IElementViewModel BindToElement(DesignerEditControl editControl, Element element)
	{
		if (_viewModel == null)
		{
			_viewModel = new PrimitiveViewModel(this, element);
			((FrameworkElement)this).DataContext = _viewModel;
		}
		DesignerNodeProperties.SetModelElement((DependencyObject)(object)this, element);
		if (_primitive == null || _primitive.Kind != ((Primitive)element).Kind)
		{
			_recreateContent = true;
		}
		_primitive = (Primitive)element;
		return _viewModel;
	}

	public void InitializeElement(Element element)
	{
		RecreateContentIfNecessary();
	}

	public FrameworkElement GetBackgroundContent()
	{
		string text = BackgroundTemplateName;
		if (string.IsNullOrEmpty(text))
		{
			text = "Background" + _primitive.Kind;
		}
		object obj = ((FrameworkElement)(object)this).TryFindResource(text);
		DataTemplate val = (DataTemplate)((obj is DataTemplate) ? obj : null);
		if (val != null)
		{
			DependencyObject val2 = val.LoadContent();
			return (FrameworkElement)(object)((val2 is FrameworkElement) ? val2 : null);
		}
		return null;
	}

	public FrameworkElement GetForegroundContent()
	{
		object obj = ((FrameworkElement)(object)this).TryFindResource("Foreground_" + _primitive.Kind);
		DataTemplate val = (DataTemplate)((obj is DataTemplate) ? obj : null);
		if (val != null)
		{
			DependencyObject val2 = val.LoadContent();
			return (FrameworkElement)(object)((val2 is FrameworkElement) ? val2 : null);
		}
		return null;
	}

}
