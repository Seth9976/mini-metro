using System;
using System.Security;

namespace System.Runtime.Versioning
{
	// Token: 0x020004AB RID: 1195
	internal static class MultitargetingHelpers
	{
		// Token: 0x060026A0 RID: 9888 RVA: 0x00099FBC File Offset: 0x000981BC
		internal static string GetAssemblyQualifiedName(Type type, Func<Type, string> converter)
		{
			string text = null;
			if (type != null)
			{
				if (converter != null)
				{
					try
					{
						text = converter(type);
					}
					catch (Exception ex)
					{
						if (MultitargetingHelpers.IsSecurityOrCriticalException(ex))
						{
							throw;
						}
					}
				}
				if (text == null)
				{
					text = type.AssemblyQualifiedName;
				}
			}
			return text;
		}

		// Token: 0x060026A1 RID: 9889 RVA: 0x0009A008 File Offset: 0x00098208
		private static bool IsCriticalException(Exception ex)
		{
			return ex is NullReferenceException || ex is StackOverflowException || ex is OutOfMemoryException || ex is IndexOutOfRangeException || ex is AccessViolationException;
		}

		// Token: 0x060026A2 RID: 9890 RVA: 0x0009A035 File Offset: 0x00098235
		private static bool IsSecurityOrCriticalException(Exception ex)
		{
			return ex is SecurityException || MultitargetingHelpers.IsCriticalException(ex);
		}
	}
}
