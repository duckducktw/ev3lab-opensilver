using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.PropertyEditing.Design;

public partial class DoubleCollectionEditor : UserControl
{
	public static readonly DependencyProperty DoubleCollectionValuesProperty = DependencyProperty.Register("DoubleCollectionValues", typeof(string), typeof(DoubleCollectionEditor), new PropertyMetadata((PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is DoubleCollectionEditor doubleCollectionEditor)
		{
			doubleCollectionEditor.HandleValueChanged();
		}
	})));



	public string DoubleCollectionValues
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(DoubleCollectionValuesProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DoubleCollectionValuesProperty, (object)value);
		}
	}

	public DoubleCollectionEditor()
	{
		InitializeComponent();
	}

	public void HandleValueChanged()
	{
		if (DoubleCollectionValues == null)
		{
			_DoubleCollectionValues.Text = string.Empty;
		}
		else
		{
			_DoubleCollectionValues.Text = DoubleCollectionValues;
		}
	}

	private void OnLostFocus(object sender, RoutedEventArgs e)
	{
		DoubleCollectionValues = _DoubleCollectionValues.Text;
	}

	private void OnAdd(object sender, RoutedEventArgs e)
	{
		string text = _DoubleCollectionValues.Text;
		double num = LastValue(text);
		string text2 = string.Format(CultureInfo.CurrentCulture, "{0:F2}", new object[1] { num + 1.0 });
		text = ((text.Length != 0 && text[text.Length - 1] != '\r' && text[text.Length - 1] != '\n') ? (text + Environment.NewLine + text2 + "\n") : (text + text2 + "\n"));
		_DoubleCollectionValues.Text = text;
		((Control)_DoubleCollectionValues).Focus();
	}

	private void OnRemove(object sender, RoutedEventArgs e)
	{
		string text = _DoubleCollectionValues.Text;
		string[] array = text.Split(new char[4] { ' ', '\t', '\r', '\n' });
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < array.Count() - 2; i++)
		{
			if (!string.IsNullOrEmpty(array[i]))
			{
				stringBuilder.Append(array[i] + "\n");
			}
		}
		_DoubleCollectionValues.Text = stringBuilder.ToString();
		((Control)_DoubleCollectionValues).Focus();
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private double LastValue(string doubleCollection)
	{
		string[] array = doubleCollection.Split(new char[0]);
		if (array.Length > 0)
		{
			string text = array[^1];
			if (string.IsNullOrEmpty(text) && array.Length > 1)
			{
				text = array[^2];
			}
			double result = 0.0;
			if (double.TryParse(text, out result))
			{
				return result;
			}
		}
		return 0.0;
	}

	[DebuggerNonUserCode]
	static DoubleCollectionEditor()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
	}
}
