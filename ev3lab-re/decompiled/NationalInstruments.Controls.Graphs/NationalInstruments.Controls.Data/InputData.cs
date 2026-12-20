using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Data;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Data;

public abstract class InputData : IGraphChild
{
	private IWritableGraph _parent;

	public static readonly DependencyProperty DataIntervalProperty;

	protected IWritableGraph Parent => _parent;

	public abstract void AddData(Point relativeValue, PlotAreaMouseAction mouseAction);

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "In this case, this is a preferred approach.")]
	public abstract ReadOnlyCollection<IBuffer> GetData();

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "In this case, this is a preferred approach.")]
	public abstract ReadOnlyCollection<IBuffer> GetDecimatedData();

	public abstract void InitializeInputData(IBuffer xBuffer, IBuffer yBuffer);

	public abstract void Refresh();

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "By design")]
	void IGraphChild.RegisterParent(IGraphBase parent)
	{
		OnRegisterParent(parent);
	}

	protected virtual void OnRegisterParent(IGraphBase parent)
	{
		Guard<IWritableGraph> guard = parent.GuardParam("parent").NotNull().Is<IWritableGraph>();
		_parent.GuardValue("this").ParentNotRegistered();
		_parent = guard.Value;
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "By design")]
	void IGraphChild.Initialize()
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "By design")]
	void IGraphChild.UnregisterParent(IGraphBase parent)
	{
		OnUnregisterParent(parent);
	}

	protected virtual void OnUnregisterParent(IGraphBase parent)
	{
		parent.GuardParam("parent").NotNull();
		_parent.GuardValue("this").SameParentRegistered(parent as IWritableGraph);
		_parent = null;
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static InputData()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		DataIntervalProperty = DependencyProperty.RegisterAttached("DataInterval", typeof(object), typeof(InputData), new PropertyMetadata((object)null));
	}

	public static object GetDataInterval(DependencyObject element)
	{
		element.GuardParam<DependencyObject>("element").NotNull();
		return element.GetValue(DataIntervalProperty);
	}

	public static void SetDataInterval(DependencyObject element, object value)
	{
		element.GuardParam<DependencyObject>("element").NotNull();
		element.SetValue(DataIntervalProperty, value);
	}
}
