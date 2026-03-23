using System.ComponentModel.DataAnnotations;

namespace Pug.Dax.Models;

public record DataSource
{
	[Required]
	public string Name
	{
		get;
#if NET6_0_OR_GREATER
		init;
#else
		set;
#endif
	}

	[Required]
	public string UriTemplate
	{
		get;
#if NET6_0_OR_GREATER
		init;
#else
		set;
#endif
	}

	[Required]
	public string AuthenticationScheme
	{
		get;
#if NET6_0_OR_GREATER
		init;
#else
		set;
#endif
	}
	
	[Required]
	public IDictionary<string, string> Credentials
	{
		get;
#if NET6_0_OR_GREATER
		init;
#else
		set;
#endif
	}
}