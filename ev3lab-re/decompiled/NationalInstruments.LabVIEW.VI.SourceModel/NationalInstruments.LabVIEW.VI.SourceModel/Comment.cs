using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.LabVIEW.VI.SourceModel.Rules;
using NationalInstruments.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class Comment : Content, IViewElement, IRelativeViewElement, IComment
{
	private ViewElementHelper<Comment> _viewElement;

	private string _content = string.Empty;

	private CommentSizeMode _sizeMode = CommentSizeMode.User;

	private CommentAttachStyle _attachStyle;

	private IViewElement _attachedTo;

	private Size _unpinnedSize = default;

	private CommentSizeMode _unpinnedSizeMode = CommentSizeMode.User;

	private static readonly Size _defaultMinSize = new Size(25.0, 20.0);

	private static readonly Size _defaultInitialSize = new Size(100.0, 80.0);

	private static readonly Size _collapsedMinSize = new Size(14.0, 14.0);

	public static readonly Point UnattachedPoint = new Point(double.PositiveInfinity, double.PositiveInfinity);

	private Point _attachedToPoint = UnattachedPoint;

	private string _attachedToPath;

	private string _template;

	public string Content
	{
		get
		{
			return _content;
		}
		set
		{
			if (value != _content)
			{
				TransactionRecruiter.EnlistPropertyItem(this, "Content", _content, value, (string val, TransactionItemCallbackReason _) =>
				{
					_content = val;
				}, TransactionHints.Visual);
				_content = value;
			}
		}
	}

	public CommentSizeMode SizeMode
	{
		get
		{
			return _sizeMode;
		}
		set
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			if (value == _sizeMode)
			{
				return;
			}
			if (value == CommentSizeMode.Collapsed)
			{
				_unpinnedSizeMode = SizeMode;
				_unpinnedSize = new Size(Width, Height);
				_viewElement.MinimumSize = _collapsedMinSize;
				SetActualSize(_collapsedMinSize);
				if (AttachStyle == CommentAttachStyle.Relative)
				{
					if (Left < AttachedTo.Left)
					{
						double left = AttachedTo.Left;
						Size collapsedMinSize = _collapsedMinSize;
						Left = left - collapsedMinSize.Width;
					}
					if (Top < AttachedTo.Top)
					{
						double top = AttachedTo.Top;
						Size collapsedMinSize2 = _collapsedMinSize;
						Top = top - collapsedMinSize2.Height;
					}
				}
			}
			else if (_sizeMode == CommentSizeMode.Collapsed)
			{
				_viewElement.MinimumSize = _defaultMinSize;
				SetActualSize(_unpinnedSize);
				if (AttachStyle == CommentAttachStyle.Relative)
				{
					double left2 = Left;
					double left3 = AttachedTo.Left;
					Size collapsedMinSize3 = _collapsedMinSize;
					if (left2 == left3 - collapsedMinSize3.Width)
					{
						Left = AttachedTo.Left - Width;
					}
					double top2 = Top;
					double top3 = AttachedTo.Top;
					Size collapsedMinSize4 = _collapsedMinSize;
					if (top2 == top3 - collapsedMinSize4.Height)
					{
						Top = AttachedTo.Top - Height;
					}
				}
			}
			TransactionRecruiter.EnlistPropertyItem(this, "SizeMode", _sizeMode, value, (CommentSizeMode val, TransactionItemCallbackReason _) =>
			{
				_sizeMode = val;
			}, TransactionHints.Visual);
			_sizeMode = value;
		}
	}

	public CommentAttachStyle AttachStyle
	{
		get
		{
			return _attachStyle;
		}
		set
		{
			if (value != _attachStyle)
			{
				TransactionRecruiter.EnlistPropertyItem(this, "AttachStyle", _attachStyle, value, (CommentAttachStyle val, TransactionItemCallbackReason _) =>
				{
					_attachStyle = val;
				}, TransactionHints.Visual);
				if (_attachStyle == CommentAttachStyle.Free || value == CommentAttachStyle.Free)
				{
					TransactionRecruiter.EnlistPropertyChanged(this, "IsAttached");
				}
				_attachStyle = value;
				if (_attachStyle == CommentAttachStyle.Free)
				{
					AttachedTo = null;
				}
			}
		}
	}

	public Diagram Diagram => Parent as Diagram;

	public IViewElement AttachedTo
	{
		get
		{
			return _attachedTo;
		}
		set
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			if (value == _attachedTo)
			{
				return;
			}
			TransactionRecruiter.EnlistPropertyItem(this, "AttachedTo", _attachedTo, value, (IViewElement val, TransactionItemCallbackReason _) =>
			{
				_attachedTo = val;
			}, TransactionHints.Visual);
			if (_attachedTo != null)
			{
				RuleRegistrar.UnregisterInstanceRule(this, typeof(AttachedCommentInstanceRule), (Element)_attachedTo);
			}
			_attachedTo = value;
			if (_attachedTo != null)
			{
				AttachedToPoint = UnattachedPoint;
				RuleRegistrar.RegisterInstanceRule(this, typeof(AttachedCommentInstanceRule), (Element)_attachedTo);
				if (AttachStyle == CommentAttachStyle.Free)
				{
					AttachStyle = CommentAttachStyle.Reference;
				}
			}
			else
			{
				AttachStyle = CommentAttachStyle.Free;
			}
		}
	}

	public Rect AttachedToBounds
	{
		get
		{
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			if (AttachedTo != null)
			{
				return IViewElementHelper.TransformRect(rect: new Rect(0.0, 0.0, AttachedTo.Width, AttachedTo.Height), thisViewModel: AttachedTo, toViewModel: this);
			}
			return Rect.Empty;
		}
	}

	public Point AttachedToPoint
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _attachedToPoint;
		}
		set
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			if (!(value != _attachedToPoint))
			{
				return;
			}
			TransactionRecruiter.EnlistPropertyItem(this, "AttachedToPoint", _attachedToPoint, value, (Point val, TransactionItemCallbackReason _) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				_attachedToPoint = val;
			}, TransactionHints.Visual);
			_attachedToPoint = value;
			if (_attachedToPoint != UnattachedPoint)
			{
				AttachedTo = null;
				if (AttachStyle == CommentAttachStyle.Free)
				{
					AttachStyle = CommentAttachStyle.Reference;
				}
			}
		}
	}

	internal string AttachedToPath
	{
		get
		{
			return _attachedToPath;
		}
		set
		{
			_attachedToPath = value;
		}
	}

	public bool AutoAttach
	{
		get
		{
			if (AttachStyle != CommentAttachStyle.Free)
			{
				return AttachStyle == CommentAttachStyle.Relative;
			}
			return true;
		}
	}

	public CommentSizeMode UnpinnedSizeMode
	{
		get
		{
			return _unpinnedSizeMode;
		}
		set
		{
			_unpinnedSizeMode = value;
		}
	}

	public Size UnpinnedSize
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _unpinnedSize;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			_unpinnedSize = value;
		}
	}

	public bool IsAttached => AttachStyle != CommentAttachStyle.Free;

	public Element LogicalModel => this;

	public double Left
	{
		get
		{
			return _viewElement.Left;
		}
		set
		{
			UpdateBounds((double left) =>
			{
				_viewElement.Left = left;
			}, value);
		}
	}

	public double Top
	{
		get
		{
			return _viewElement.Top;
		}
		set
		{
			UpdateBounds((double top) =>
			{
				_viewElement.Top = top;
			}, value);
		}
	}

	public double Width
	{
		get
		{
			return _viewElement.Width;
		}
		set
		{
			UserUpdateBounds((double w) =>
			{
				_viewElement.Width = w;
			}, value);
		}
	}

	public double Height
	{
		get
		{
			return _viewElement.Height;
		}
		set
		{
			UserUpdateBounds((double h) =>
			{
				_viewElement.Height = h;
			}, value);
		}
	}

	public Rect Bounds
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return _viewElement.Bounds;
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			UserUpdateBounds((Rect b) =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				_viewElement.Bounds = b;
			}, value);
		}
	}

	public Size MinimumSize
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return _viewElement.MinimumSize;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			_viewElement.MinimumSize = value;
		}
	}

	public double Angle
	{
		get
		{
			return _viewElement.Angle;
		}
		set
		{
			_viewElement.Angle = value;
		}
	}

	public double Scale
	{
		get
		{
			return _viewElement.Scale;
		}
		set
		{
			_viewElement.Scale = value;
		}
	}

	public Transform Transform => _viewElement.Transform;

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "value", Justification = "TODO")]
	public bool Selectable
	{
		get
		{
			return true;
		}
		set
		{
		}
	}

	public bool FavorChildSelection => false;

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "value", Justification = "TODO")]
	public bool Resizable
	{
		get
		{
			return true;
		}
		set
		{
		}
	}

	public bool Reparentable => true;

	public string Template
	{
		get
		{
			return _template;
		}
		set
		{
			if (_template != value)
			{
				string template = _template;
				_template = value;
				TransactionRecruiter.EnlistPropertyItem(this, "Template", template, _template, (string val, TransactionItemCallbackReason _) =>
				{
					_template = val;
				}, TransactionHints.Visual);
			}
		}
	}

	public Comment()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		_viewElement = new ViewElementHelper<Comment>(this);
		_viewElement.MinimumSize = _defaultMinSize;
		ViewElementHelper<Comment> viewElement = _viewElement;
		Size defaultInitialSize = _defaultInitialSize;
		viewElement.Width = defaultInitialSize.Width;
		ViewElementHelper<Comment> viewElement2 = _viewElement;
		Size defaultInitialSize2 = _defaultInitialSize;
		viewElement2.Height = defaultInitialSize2.Height;
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitComment(this);
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.After)
			{
				base.AcceptVisitor(visitor);
			}
		}
		else
		{
			base.AcceptVisitor(visitor);
		}
	}

	public void PinOrUnpin()
	{
		if (SizeMode == CommentSizeMode.Collapsed)
		{
			SizeMode = _unpinnedSizeMode;
		}
		else
		{
			SizeMode = CommentSizeMode.Collapsed;
		}
	}

	public void SetActualSize(Size size)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		Rect bounds = new Rect(Left, Top, size.Width, size.Height);
		if (AttachStyle == CommentAttachStyle.Relative && AttachedTo != null)
		{
			double num = Width - size.Width;
			double num2 = Height - size.Height;
			if (Left < AttachedTo.Left)
			{
				bounds.X += num;
			}
			if (Top < AttachedTo.Top)
			{
				bounds.Y += num2;
			}
		}
		_viewElement.Bounds = bounds;
	}

	public virtual bool CheckView(ValidationContext context)
	{
		return _viewElement.CheckView(context);
	}

	public virtual void EnsureView(ValidationContext context)
	{
		_viewElement.EnsureView(context);
		EnsureView();
	}

	public virtual void EnsureView()
	{
	}

	public IEnumerable<IViewElement> HitTest(Rect r)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return _viewElement.HitTest(r);
	}

	private void UpdateBounds<T>(Action<T> updater, T value)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		_ = _viewElement.Bounds;
		updater(value);
	}

	private void UserUpdateBounds<T>(Action<T> updater, T value)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Rect bounds = _viewElement.Bounds;
		UpdateBounds(updater, value);
		if (bounds != _viewElement.Bounds)
		{
			SizeMode = CommentSizeMode.User;
		}
	}

	protected override void OnDeleting()
	{
		base.OnDeleting();
		AttachedTo = null;
	}

	public override void OnPropertyChanged(string propertyName)
	{
		base.OnPropertyChanged(propertyName);
		_viewElement.OnPropertyChanged(propertyName);
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "AttachedTo", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "AttachStyle", Justification = "TODO")]
	public override void EnsureModel(ValidationContext context)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		base.EnsureModel(context);
		if (AttachStyle == CommentAttachStyle.Free)
		{
			context.Assert(AttachedTo == null, "If AttachStyle is free, it cannot have AttachedTo");
			return;
		}
		context.Assert(AttachedTo != null || AttachedToPoint != UnattachedPoint, "If AttachStyle is not free, it must have AttachedTo");
		context.Assert(!(AttachedTo is Comment), "Comment cannot be attached to another comment. This can create recursive loops.");
	}

	protected override void OnFirstAttach(ContentState oldState)
	{
		base.OnFirstAttach(oldState);
		if (!string.IsNullOrEmpty(_attachedToPath) && Parent is Diagram diagram)
		{
			Connectable connectableWithPath = diagram.RootDiagram.GetConnectableWithPath(_attachedToPath);
			AttachedTo = connectableWithPath as IViewElement;
			_attachedToPath = string.Empty;
		}
	}

	protected override void OnParse(ContentState oldState)
	{
		base.OnParse(oldState);
	}

	internal void AttachedToBoundsChanged()
	{
		TransactionRecruiter.EnlistPropertyChanged(this, "AttachedToBounds");
	}

	public virtual IViewElement RelativeTo()
	{
		return AttachedTo;
	}

	static Comment()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
	}
}
