using System.Windows;

namespace NationalInstruments.SourceModel.Modeling;

public class BoundsChange<T> where T : class
{
	private T _target;

	private Rect _oldBounds;

	private Rect _newBounds;

	private PropertyTransactionItem _item;

	public PropertyTransactionItem TransactionItem => _item;

	public T TargetElement => _target;

	public Rect OldBounds
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _oldBounds;
		}
	}

	public Rect NewBounds
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _newBounds;
		}
	}

	public RectDifference Difference
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			return _oldBounds.Subtract(_newBounds);
		}
	}

	public bool IsMove
	{
		get
		{
			if (_oldBounds.X == _newBounds.X)
			{
				return _oldBounds.Y != _newBounds.Y;
			}
			return true;
		}
	}

	public bool IsResize
	{
		get
		{
			if (_oldBounds.Width == _newBounds.Width)
			{
				return _oldBounds.Height != _newBounds.Height;
			}
			return true;
		}
	}

	public BoundsChange(T target, Rect oldBounds, Rect newBounds, PropertyTransactionItem item)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		_target = target;
		_oldBounds = oldBounds;
		_newBounds = newBounds;
		_item = item;
	}
}
