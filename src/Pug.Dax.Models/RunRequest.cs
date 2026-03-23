namespace Pug.Dax.Models;

public record RunRequest
{
	public DataSource[] DataSources
	{
		get;
#if NET6_0_OR_GREATER
		init;
#else
		set;
#endif
	}

	public DataUnit[] DataUnits
	{
		get;
#if NET6_0_OR_GREATER
		init;
#else
		set;
#endif
	}
	
	/// <summary>
	/// Describes dependencies between each DataUnit specified in DataUnits properties.
	/// </summary>
	public DataUnitRelationship[] DataUnitRelationships
	{
		get;
#if NET6_0_OR_GREATER
		init;
#else
		set;
#endif
	}
}