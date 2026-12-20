using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Controls.Data;
using NationalInstruments.Data;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Rendering;

public sealed class RelativeDataCollection : BufferCollection<double>
{
	public static readonly RelativeDataCollection Empty = new RelativeDataCollection();

	public int Size
	{
		get
		{
			if (Count != 0)
			{
				return base[0].Size;
			}
			return 0;
		}
	}

	public RelativeDataCollection(params Buffer<double>[] data)
		: base(data)
	{
		Guard<Buffer<double>[]> guard = data.GuardParam("data").NotEmpty();
		Func<Buffer<double>, bool> condition = (Buffer<double> buffer) => buffer.Size != Size;
		guard.ElementSatisfies(data.IndexOf(condition), "All buffers must be of the same Size.", new object[0]);
	}

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "Collection encapsulates nested generic type.")]
	public RelativeDataCollection(IEnumerable<Buffer<double>> data)
		: base(data)
	{
		Guard<RelativeDataCollection> guard = this.GuardParam("data").NotEmpty();
		Func<Buffer<double>, bool> condition = (Buffer<double> buffer) => buffer.Size != Size;
		guard.ElementSatisfies(this.IndexOf(condition), "All buffers must be of the same Size.", new object[0]);
	}

	public override string ToString()
	{
		string text = base.ToString();
		if (!text.OrdinalStartsWith(GetType().Name))
		{
			return text;
		}
		return "{0}, Size={1}".FormatWithCurrentCulture(text, Size);
	}

	private RelativeDataCollection()
	{
	}
}
