using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public class ResizeAdornerHelper : IResizeAdornerHelper, IAsyncTransactionCreator
{
	private readonly SnapMoveSizeHelper _snapHelper;

	private Point _moveOffset;

	private ICompletedTransaction _lastMoveTransaction;

	public static readonly string UserResizeTransaction = "ResizeTransaction";

	public FrameworkElement AdornedElement { get; private set; }

	public virtual ITransactionManager TransactionManager => DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)AdornedElement)?.TransactionManager;

	public ResizeAdornerHelper(FrameworkElement adornedElement)
	{
		AdornedElement = adornedElement;
		_snapHelper = new SnapMoveSizeHelper();
	}

	public virtual void StartDrag(ResizeDirection direction, Point currentPosition)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (TransactionManager != null)
		{
			IActiveTransaction activeTransaction = TransactionManager.BeginAsyncTransaction("Resize", this);
			activeTransaction.AddTag(new BasicTag(UserResizeTransaction));
		}
		_lastMoveTransaction = null;
		_snapHelper.BeginMoveSize(AdornedElement);
		_moveOffset = default;
		Rect currentRect = GetCurrentRect();
		switch (direction)
		{
		case ResizeDirection.BottomRight:
			_moveOffset.X = currentPosition.X - currentRect.Right;
			_moveOffset.Y = currentPosition.Y - currentRect.Bottom;
			break;
		case ResizeDirection.BottomLeft:
			_moveOffset.X = currentPosition.X - currentRect.Left;
			_moveOffset.Y = currentPosition.Y - currentRect.Bottom;
			break;
		case ResizeDirection.TopRight:
			_moveOffset.X = currentPosition.X - currentRect.Right;
			_moveOffset.Y = currentPosition.Y - currentRect.Top;
			break;
		case ResizeDirection.TopLeft:
			_moveOffset.X = currentPosition.X - currentRect.Left;
			_moveOffset.Y = currentPosition.Y - currentRect.Top;
			break;
		case ResizeDirection.Left:
			_moveOffset.X = currentPosition.X - currentRect.Left;
			_moveOffset.Y = 0.0;
			break;
		case ResizeDirection.Right:
			_moveOffset.X = currentPosition.X - currentRect.Right;
			_moveOffset.Y = 0.0;
			break;
		case ResizeDirection.Top:
			_moveOffset.X = 0.0;
			_moveOffset.Y = currentPosition.Y - currentRect.Top;
			break;
		case ResizeDirection.Bottom:
			_moveOffset.X = 0.0;
			_moveOffset.Y = currentPosition.Y - currentRect.Bottom;
			break;
		}
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	public virtual void DoDragDelta(Point mousePosition, ResizeDirection direction, Point currentPosition, double minWidth, double minHeight)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0525: Unknown result type (might be due to invalid IL or missing references)
		//IL_0572: Unknown result type (might be due to invalid IL or missing references)
		//IL_0575: Unknown result type (might be due to invalid IL or missing references)
		//IL_057a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0432: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0700: Unknown result type (might be due to invalid IL or missing references)
		//IL_0704: Unknown result type (might be due to invalid IL or missing references)
		//IL_0746: Unknown result type (might be due to invalid IL or missing references)
		//IL_0749: Unknown result type (might be due to invalid IL or missing references)
		//IL_074e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0768: Unknown result type (might be due to invalid IL or missing references)
		//IL_076a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0620: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0783: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0694: Unknown result type (might be due to invalid IL or missing references)
		//IL_0699: Unknown result type (might be due to invalid IL or missing references)
		//IL_069e: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0509: Unknown result type (might be due to invalid IL or missing references)
		//IL_050b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0500: Unknown result type (might be due to invalid IL or missing references)
		//IL_0505: Unknown result type (might be due to invalid IL or missing references)
		//IL_0866: Unknown result type (might be due to invalid IL or missing references)
		//IL_086b: Unknown result type (might be due to invalid IL or missing references)
		//IL_086f: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_084b: Unknown result type (might be due to invalid IL or missing references)
		//IL_084d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0823: Unknown result type (might be due to invalid IL or missing references)
		//IL_0842: Unknown result type (might be due to invalid IL or missing references)
		//IL_0847: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06da: Unknown result type (might be due to invalid IL or missing references)
		//IL_06df: Unknown result type (might be due to invalid IL or missing references)
		//IL_094b: Unknown result type (might be due to invalid IL or missing references)
		//IL_098e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0991: Unknown result type (might be due to invalid IL or missing references)
		//IL_0996: Unknown result type (might be due to invalid IL or missing references)
		//IL_0936: Unknown result type (might be due to invalid IL or missing references)
		//IL_0938: Unknown result type (might be due to invalid IL or missing references)
		//IL_090e: Unknown result type (might be due to invalid IL or missing references)
		//IL_092d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0932: Unknown result type (might be due to invalid IL or missing references)
		if (TransactionManager == null || TransactionManager.ActiveTransactionOwner != this)
		{
			return;
		}
		currentPosition.X -= _moveOffset.X;
		currentPosition.Y -= _moveOffset.Y;
		Rect rect = GetCurrentRect();
		if (direction == ResizeDirection.BottomRight)
		{
			Point delta = default;
			delta.X = currentPosition.X - rect.Right;
			delta.Y = currentPosition.Y - rect.Bottom;
			SizeMoveTypes type = SizeMoveTypes.SizeRight | SizeMoveTypes.SizeBottom;
			Point val = _snapHelper.SnapMoveSize(type, AdornedElement, delta, null);
			mousePosition.X += val.X - delta.X;
			mousePosition.Y += val.Y - delta.Y;
			ref Rect reference = ref rect;
			reference.Width += val.X;
			ref Rect reference2 = ref rect;
			reference2.Height += val.Y;
			if (KeyboardHelpers.IsShiftKeyDown())
			{
				rect = _snapHelper.SnapMaintainAspectRatio(rect, mousePosition, type, allowNegative: false, new Size(rect.Width - val.X, rect.Height - val.Y));
			}
		}
		else if (direction == ResizeDirection.BottomLeft)
		{
			Point delta2 = default;
			delta2.X = currentPosition.X - rect.Left;
			delta2.Y = currentPosition.Y - rect.Bottom;
			SizeMoveTypes type2 = SizeMoveTypes.SizeLeft | SizeMoveTypes.SizeBottom;
			Point val2 = _snapHelper.SnapMoveSize(type2, AdornedElement, delta2, null);
			mousePosition.X += val2.X - delta2.X;
			mousePosition.Y += val2.Y - delta2.Y;
			Rect val3;
			if (KeyboardHelpers.IsShiftKeyDown())
			{
				val3 = _snapHelper.SnapMaintainAspectRatio(rect, mousePosition, type2, allowNegative: false, new Size(rect.Width, rect.Height));
				val3.Width = Math.Max(val3.Width, minWidth);
				val3.Height = Math.Max(val3.Height, minHeight);
			}
			else
			{
				val3 = rect;
				val3.X = rect.Left + val2.X;
				val3.Width = rect.Width - val2.X;
				val3.Height = rect.Height + val2.Y;
			}
			Point val4 = rect.TopRight();
			if (!val4.Equals(val3.TopRight()))
			{
				val3 = val3.Offseted(rect.Right - val3.Right, rect.Top - val3.Top);
			}
			rect = val3;
		}
		else if (direction == ResizeDirection.TopRight)
		{
			Point delta3 = default;
			delta3.X = currentPosition.X - rect.Right;
			delta3.Y = currentPosition.Y - rect.Top;
			SizeMoveTypes type3 = SizeMoveTypes.SizeTop | SizeMoveTypes.SizeRight;
			Point val5 = _snapHelper.SnapMoveSize(type3, AdornedElement, delta3, null);
			mousePosition.X += val5.X - delta3.X;
			mousePosition.Y += val5.Y - delta3.Y;
			Rect val6;
			if (KeyboardHelpers.IsShiftKeyDown())
			{
				val6 = _snapHelper.SnapMaintainAspectRatio(rect, mousePosition, type3, allowNegative: false, new Size(rect.Width, rect.Height));
				val6.Width = Math.Max(val6.Width, minWidth);
				val6.Height = Math.Max(val6.Height, minHeight);
			}
			else
			{
				val6 = rect;
				double y = val6.Top + val5.Y;
				double height = val6.Height - val5.Y;
				val6.Y = y;
				val6.Height = height;
				val6.Width += val5.X;
			}
			Point val7 = rect.BottomLeft();
			if (!val7.Equals(val6.BottomLeft()))
			{
				val6 = val6.Offseted(rect.Left - val6.Left, rect.Bottom - val6.Bottom);
			}
			rect = val6;
		}
		else if (direction == ResizeDirection.TopLeft)
		{
			Point delta4 = default;
			delta4.X = currentPosition.X - rect.Left;
			delta4.Y = currentPosition.Y - rect.Top;
			SizeMoveTypes type4 = SizeMoveTypes.SizeLeft | SizeMoveTypes.SizeTop;
			Point val8 = _snapHelper.SnapMoveSize(type4, AdornedElement, delta4, null);
			mousePosition.X += val8.X - delta4.X;
			mousePosition.Y += val8.Y - delta4.Y;
			Rect val9;
			if (KeyboardHelpers.IsShiftKeyDown())
			{
				val9 = _snapHelper.SnapMaintainAspectRatio(rect, mousePosition, type4, allowNegative: false, new Size(rect.Width, rect.Height));
				val9.Width = Math.Max(val9.Width, minWidth);
				val9.Height = Math.Max(val9.Height, minHeight);
			}
			else
			{
				val9 = default;
				val9.X = rect.Left + val8.X;
				val9.Y = rect.Top + val8.Y;
				val9.Width = rect.Width - val8.X;
				val9.Height = rect.Height - val8.Y;
			}
			Point val10 = rect.BottomRight();
			if (!val10.Equals(val9.BottomRight()))
			{
				val9 = val9.Offseted(rect.Right - val9.Right, rect.Bottom - val9.Bottom);
			}
			rect = val9;
		}
		else if (direction == ResizeDirection.Right)
		{
			Rect val11 = rect;
			Point delta5 = default;
			delta5.X = currentPosition.X - rect.Right;
			delta5.Y = 0.0;
			SizeMoveTypes type5 = SizeMoveTypes.SizeRight;
			Point val12 = _snapHelper.SnapMoveSize(type5, AdornedElement, delta5, null);
			val11.Width += val12.X;
			rect = val11;
		}
		else if (direction == ResizeDirection.Left)
		{
			Point delta6 = default;
			delta6.X = currentPosition.X - rect.Left;
			delta6.Y = 0.0;
			SizeMoveTypes type6 = SizeMoveTypes.SizeLeft;
			Point val13 = _snapHelper.SnapMoveSize(type6, AdornedElement, delta6, null);
			Rect val14 = rect;
			val14.X = rect.Left + val13.X;
			val14.Width = rect.Width - val13.X;
			if (rect.Right != val14.Right)
			{
				val14 = val14.Offseted(rect.Right - val14.Right, 0.0);
			}
			rect = val14;
		}
		else if (direction == ResizeDirection.Top)
		{
			Rect val15 = rect;
			Point delta7 = default;
			delta7.X = 0.0;
			delta7.Y = currentPosition.Y - rect.Top;
			SizeMoveTypes type7 = SizeMoveTypes.SizeTop;
			Point val16 = _snapHelper.SnapMoveSize(type7, AdornedElement, delta7, null);
			double y2 = rect.Top + val16.Y;
			double height2 = rect.Height - val16.Y;
			val15.Y = y2;
			val15.Height = height2;
			if (rect.Bottom != val15.Bottom)
			{
				val15 = val15.Offseted(0.0, rect.Bottom - val15.Bottom);
			}
			rect = val15;
		}
		else if (direction == ResizeDirection.Bottom)
		{
			Point delta8 = default;
			delta8.X = 0.0;
			delta8.Y = currentPosition.Y - rect.Bottom;
			SizeMoveTypes type8 = SizeMoveTypes.SizeBottom;
			Point val17 = _snapHelper.SnapMoveSize(type8, AdornedElement, delta8, null);
			ref Rect reference3 = ref rect;
			reference3.Height += val17.Y;
		}
		using (TransactionManager.BeginAtomicAction())
		{
			_lastMoveTransaction = SizingRevertRecommitHelper.RevertRecommitAction(TransactionManager, rect, "Resize", (object data, Point val18, IActiveTransaction transaction) =>
			{
				//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
				if (rect.Width - val18.X >= 0.0 && rect.Height - val18.Y >= 0.0)
				{
					bool flag = direction == ResizeDirection.Left || direction == ResizeDirection.TopLeft || direction == ResizeDirection.BottomLeft;
					bool flag2 = direction == ResizeDirection.TopLeft || direction == ResizeDirection.Top || direction == ResizeDirection.TopRight;
					double num = (flag ? (rect.X + val18.X) : rect.X);
					double num2 = (flag2 ? (rect.Y + val18.Y) : rect.Y);
					SetNewRect(new Rect(num, num2, rect.Width - val18.X, rect.Height - val18.Y));
					return true;
				}
				return false;
			}, () =>
			{
				if (_lastMoveTransaction != null && _lastMoveTransaction.Status == TransactionResultStatus.Success)
				{
					ICompletedTransaction lastMoveTransaction = _lastMoveTransaction;
					_lastMoveTransaction.RevertCommittedNestedTransaction();
					_lastMoveTransaction = null;
					return lastMoveTransaction;
				}
				return (ICompletedTransaction)null;
			});
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public virtual Rect GetCurrentRect()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return DesignerNodeHelpers.GetElementRect((UIElement)(object)AdornedElement);
	}

	public virtual void SetNewRect(Rect newRect)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		DesignerNodeHelpers.SetElementRect(AdornedElement, newRect);
	}

	public void CompleteTransaction(bool cancel)
	{
		_snapHelper.Clear();
		if (TransactionManager != null && TransactionManager.ActiveTransactionOwner == this)
		{
			TransactionManager.EndAsyncTransaction(this, cancel: false);
		}
	}

	public TransactionTransferPolicy NewTransactionStarting(IAsyncTransactionCreator newTransaction)
	{
		return TransactionTransferPolicy.CommitCurrent;
	}
}
