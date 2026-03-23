namespace Pug.Dax.Models;

public record DataUnit
{
	public string Name
	{
		get;
#if NET6_0_OR_GREATER
		init;
#else
		set;
#endif
	}
	
	public string DataSource
	{
		get;
#if NET6_0_OR_GREATER
		init;
#else
		set;
#endif
	}
	
	public IDictionary<string, string> Parameters
	{
		get;
#if NET6_0_OR_GREATER
		init;
#else
		set;
#endif
	}
}