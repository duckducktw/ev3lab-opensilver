using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public abstract class TextEditor
{
	private string _currentText = string.Empty;

	private FrameworkElement _adornedElement;

	public string CurrentText
	{
		get
		{
			return _currentText;
		}
		set
		{
			if (value == null)
			{
				value = string.Empty;
			}
			if (value != _currentText)
			{
				_currentText = value;
				IActiveTransaction activeTransaction = BeginTransaction(string.Empty, TransactionPurpose.NonUser);
				EndTransaction(activeTransaction);
				if (activeTransaction == null)
				{
					ManuallySetText(value);
				}
			}
		}
	}

	protected Brush AdornedElementForeground { get; set; }

	protected bool AdornedElementForegroundSet { get; set; }

	public FrameworkElement AdornedElement
	{
		get
		{
			return _adornedElement;
		}
		private set
		{
			_adornedElement = value;
			Element = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)_adornedElement);
			string text = TextEditable.GetText(_adornedElement);
			if (text == null)
			{
				text = string.Empty;
			}
			_currentText = text;
		}
	}

	protected Element Element { get; set; }

	protected ITextEditable TextEditable { get; private set; }

	protected abstract string AdornedElementText { get; }

	protected TextEditor(ITextEditable textEditable, FrameworkElement adornedElement)
	{
		adornedElement.VerifyArgumentIsNotNull<FrameworkElement>("adornedElement");
		textEditable.VerifyArgumentIsNotNull("textEditable");
		TextEditable = textEditable;
		AdornedElement = adornedElement;
	}

	public virtual void BeginEdit()
	{
	}

	public virtual void FinishEdit()
	{
		if (TextEditable != null && Element.TransactionManager != null)
		{
			IActiveTransaction activeTransaction = Element.TransactionManager.BeginTransaction("finish edit", TransactionPurpose.NonUser);
			TextEditable.FinishEdit(AdornedElement);
			activeTransaction.Commit();
		}
	}

	public virtual void CustomizeTextBox(TextBox box)
	{
		((Control)box).Background = (Brush)(object)Brushes.Transparent;
		((Control)box).Foreground = AdornedElementForeground;
		box.Text = CurrentText;
		TextEditable.CustomizeTextBox(box);
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "TODO-Idon'tknowwhythiscannotbethebasetype")]
	public static TextEditor CreateTextEditor(ITextEditable editableText, FrameworkElement source)
	{
		TextEditor result = null;
		source = DesignerNodeHelpers.ModeledVisualFromElement(source);
		if (source is TextBlock)
		{
			result = new TextBlockTextEditor(editableText, (TextBlock)(object)((source is TextBlock) ? source : null));
		}
		else if (source is ContentControl)
		{
			result = new ContentControlTextEditor(editableText, (ContentControl)(object)((source is ContentControl) ? source : null));
		}
		else if (source is Selector)
		{
			result = new SelectorTextEditor(editableText, (Selector)(object)((source is Selector) ? source : null));
		}
		return result;
	}

	public virtual FrameworkElement EditNewElement(TextEditorNavigation dir)
	{
		if (TextEditable != null)
		{
			IActiveTransaction activeTransaction = Element.TransactionManager.BeginTransaction("edit new element", TransactionPurpose.NonUser);
			FrameworkElement val = TextEditable.EditText(AdornedElement, dir);
			activeTransaction.Commit();
			if (val != null)
			{
				return val;
			}
		}
		return null;
	}

	protected abstract void ManuallySetText(string value);

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	protected abstract string GetPropNameForElement();

	private IActiveTransaction BeginTransaction(string description, TransactionPurpose purpose)
	{
		IActiveTransaction result = null;
		ITransactionManager transactionManager = Element.TransactionManager;
		if (transactionManager != null)
		{
			result = transactionManager.BeginTransaction(description, purpose);
		}
		return result;
	}

	private void EndTransaction(IActiveTransaction transaction)
	{
		if (transaction != null)
		{
			if (TextEditable != null)
			{
				TextEditable.SetText(AdornedElement, CurrentText);
			}
			transaction.Commit();
		}
	}

	internal virtual void MeasureOverride(Grid layoutRoot)
	{
	}
}
