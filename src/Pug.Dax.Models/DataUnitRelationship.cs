namespace Pug.Dax.Models;

public record DataUnitRelationship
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
	
	public DataUnitDependency[] Dependencies
	{
		get;
#if NET6_0_OR_GREATER
		init;
#else
		set;
#endif
	}
}