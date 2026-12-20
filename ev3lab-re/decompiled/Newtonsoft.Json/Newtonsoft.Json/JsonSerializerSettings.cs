using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json;

public class JsonSerializerSettings
{
	internal const ReferenceLoopHandling DefaultReferenceLoopHandling = ReferenceLoopHandling.Error;

	internal const MissingMemberHandling DefaultMissingMemberHandling = MissingMemberHandling.Ignore;

	internal const NullValueHandling DefaultNullValueHandling = NullValueHandling.Include;

	internal const DefaultValueHandling DefaultDefaultValueHandling = DefaultValueHandling.Include;

	internal const ObjectCreationHandling DefaultObjectCreationHandling = ObjectCreationHandling.Auto;

	internal const PreserveReferencesHandling DefaultPreserveReferencesHandling = PreserveReferencesHandling.None;

	internal const ConstructorHandling DefaultConstructorHandling = ConstructorHandling.Default;

	internal const TypeNameHandling DefaultTypeNameHandling = TypeNameHandling.None;

	internal const FormatterAssemblyStyle DefaultTypeNameAssemblyFormat = FormatterAssemblyStyle.Simple;

	internal const Formatting DefaultFormatting = Formatting.None;

	internal const DateFormatHandling DefaultDateFormatHandling = DateFormatHandling.IsoDateFormat;

	internal const DateTimeZoneHandling DefaultDateTimeZoneHandling = DateTimeZoneHandling.RoundtripKind;

	internal const DateParseHandling DefaultDateParseHandling = DateParseHandling.DateTime;

	internal const bool DefaultCheckAdditionalContent = false;

	internal static readonly StreamingContext DefaultContext;

	internal static readonly CultureInfo DefaultCulture;

	internal Formatting? _formatting;

	internal DateFormatHandling? _dateFormatHandling;

	internal DateTimeZoneHandling? _dateTimeZoneHandling;

	internal DateParseHandling? _dateParseHandling;

	internal CultureInfo _culture;

	internal bool? _checkAdditionalContent;

	internal int? _maxDepth;

	internal bool _maxDepthSet;

	public ReferenceLoopHandling ReferenceLoopHandling { get; set; }

	public MissingMemberHandling MissingMemberHandling { get; set; }

	public ObjectCreationHandling ObjectCreationHandling { get; set; }

	public NullValueHandling NullValueHandling { get; set; }

	public DefaultValueHandling DefaultValueHandling { get; set; }

	public IList<JsonConverter> Converters { get; set; }

	public PreserveReferencesHandling PreserveReferencesHandling { get; set; }

	public TypeNameHandling TypeNameHandling { get; set; }

	public FormatterAssemblyStyle TypeNameAssemblyFormat { get; set; }

	public ConstructorHandling ConstructorHandling { get; set; }

	public IContractResolver ContractResolver { get; set; }

	public IReferenceResolver ReferenceResolver { get; set; }

	public ITraceWriter TraceWriter { get; set; }

	public SerializationBinder Binder { get; set; }

	public EventHandler<ErrorEventArgs> Error { get; set; }

	public StreamingContext Context { get; set; }

	public int? MaxDepth
	{
		get
		{
			return _maxDepth;
		}
		set
		{
			if (value <= 0)
			{
				throw new ArgumentException("Value must be positive.", "value");
			}
			_maxDepth = value;
			_maxDepthSet = true;
		}
	}

	public Formatting Formatting
	{
		get
		{
			return _formatting ?? Formatting.None;
		}
		set
		{
			_formatting = value;
		}
	}

	public DateFormatHandling DateFormatHandling
	{
		get
		{
			return _dateFormatHandling ?? DateFormatHandling.IsoDateFormat;
		}
		set
		{
			_dateFormatHandling = value;
		}
	}

	public DateTimeZoneHandling DateTimeZoneHandling
	{
		get
		{
			return _dateTimeZoneHandling ?? DateTimeZoneHandling.RoundtripKind;
		}
		set
		{
			_dateTimeZoneHandling = value;
		}
	}

	public DateParseHandling DateParseHandling
	{
		get
		{
			return _dateParseHandling ?? DateParseHandling.DateTime;
		}
		set
		{
			_dateParseHandling = value;
		}
	}

	public CultureInfo Culture
	{
		get
		{
			return _culture ?? DefaultCulture;
		}
		set
		{
			_culture = value;
		}
	}

	public bool CheckAdditionalContent
	{
		get
		{
			return _checkAdditionalContent ?? false;
		}
		set
		{
			_checkAdditionalContent = value;
		}
	}

	static JsonSerializerSettings()
	{
		DefaultContext = default;
		DefaultCulture = CultureInfo.InvariantCulture;
	}

	public JsonSerializerSettings()
	{
		ReferenceLoopHandling = ReferenceLoopHandling.Error;
		MissingMemberHandling = MissingMemberHandling.Ignore;
		ObjectCreationHandling = ObjectCreationHandling.Auto;
		NullValueHandling = NullValueHandling.Include;
		DefaultValueHandling = DefaultValueHandling.Include;
		PreserveReferencesHandling = PreserveReferencesHandling.None;
		TypeNameHandling = TypeNameHandling.None;
		TypeNameAssemblyFormat = FormatterAssemblyStyle.Simple;
		Context = DefaultContext;
		Converters = new List<JsonConverter>();
	}
}
