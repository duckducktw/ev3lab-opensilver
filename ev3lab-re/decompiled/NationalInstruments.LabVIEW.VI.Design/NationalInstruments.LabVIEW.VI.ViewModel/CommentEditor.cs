using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.ShellControls;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.ViewModel;

public class CommentEditor : ElementBoundsViewModel
{
	public CommentAttachStyle AttachStyle
	{
		get
		{
			return Comment.AttachStyle;
		}
		set
		{
			using IActiveTransaction activeTransaction = Comment.TransactionManager.BeginTransaction("Set Attach Style", TransactionPurpose.User);
			Execute((Comment model) =>
			{
				model.AttachStyle = value;
			});
			activeTransaction.Commit();
		}
	}

	public Comment Comment => (Comment)Element;

	public string Content
	{
		get
		{
			return Comment.Content;
		}
		set
		{
			using IActiveTransaction activeTransaction = Comment.TransactionManager.BeginTransaction("Set Content", TransactionPurpose.User);
			Execute((Comment model) =>
			{
				model.Content = value;
			});
			activeTransaction.Commit();
		}
	}

	public new double Height
	{
		get
		{
			if (Comment.SizeMode == CommentSizeMode.Auto)
			{
				return double.NaN;
			}
			return Comment.Height;
		}
	}

	public bool IsAttached => ConvertToDefault((bool?)GetProperty((Comment model) => model.IsAttached));

	public CommentSizeMode SizeMode
	{
		get
		{
			return Comment.SizeMode;
		}
		set
		{
			using IActiveTransaction activeTransaction = Comment.TransactionManager.BeginTransaction("Set Size Mode", TransactionPurpose.User);
			Execute((Comment model) =>
			{
				model.SizeMode = value;
			});
			activeTransaction.Commit();
		}
	}

	public new double Width
	{
		get
		{
			if (Comment.SizeMode == CommentSizeMode.Auto)
			{
				return double.NaN;
			}
			return Comment.Width;
		}
	}

	public CommentEditor(Comment model)
		: base(model)
	{
	}

	public CommentEditor(IEnumerable<Comment> models)
		: base(models.Cast<Element>())
	{
	}

	public override void AddCommandBindings(UIElement element)
	{
		base.AddCommandBindings(element);
		element.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.CommentAttachCommand, HandleAttach, HandleCanAttach));
		element.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.CommentPinCommand, HandlePin));
		element.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.CommentAttachStyle, CommandHelpers.HandleNoop));
		element.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.CommentSizeMode, CommandHelpers.HandleNoop));
	}

	public void Attach(DesignerEditControl editControl)
	{
		CommentAttachTool commentAttachTool = new CommentAttachTool(Comment);
		commentAttachTool.StartEdit(editControl);
	}

	public void PinOrUnpin()
	{
		using IActiveTransaction activeTransaction = Comment.TransactionManager.BeginTransaction("Set Size Mode", TransactionPurpose.User);
		Execute((Comment model) =>
		{
			model.PinOrUnpin();
		});
		activeTransaction.Commit();
	}

	public void SetActualSize(Size newSize)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (Comment.TransactionManager != null)
		{
			using (IActiveTransaction activeTransaction = Comment.TransactionManager.BeginTransaction("set actual size", TransactionPurpose.NonUser))
			{
				Comment.SetActualSize(newSize);
				activeTransaction.Commit();
			}
		}
	}

	protected override void ViewElementPropertyChanged(object sender, string propertyName)
	{
		base.ViewElementPropertyChanged(sender, propertyName);
		switch (propertyName)
		{
		case "SizeMode":
			NotifyPropertyChanged("Width");
			NotifyPropertyChanged("Height");
			NotifyPropertyChanged("SizeMode");
			break;
		case "AttachStyle":
		case "IsAttached":
		case "Content":
			NotifyPropertyChanged(propertyName);
			break;
		}
	}

	private void HandleAttach(object sender, ExecutedRoutedEventArgs e)
	{
		Attach(DesignerEditControl.GetActiveDesigner((DependencyObject)((sender is DependencyObject) ? sender : null)));
	}

	private void HandleCanAttach(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = IsSingleViewModel;
	}

	private void HandlePin(object sender, ExecutedRoutedEventArgs e)
	{
		PinOrUnpin();
	}
}
