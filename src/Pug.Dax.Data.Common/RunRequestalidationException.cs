using System;

namespace Pug.Dax.Data.Common;

public sealed class RunRequestValidationException : Exception
{
	public RunRequestValidationException(string message)
		: base(message)
	{
	}
}