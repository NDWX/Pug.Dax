namespace Pug.Dax.Models;

public record DataUnitDependency
{
	public string DataUnit
	{
		get;
#if NET6_0_OR_GREATER
		init;
#else
		set;
#endif
	}

	public IDictionary<string, string> ParameterMappings
	{
		get;
#if NET6_0_OR_GREATER
		init;
#else
		set;
#endif
	}
}