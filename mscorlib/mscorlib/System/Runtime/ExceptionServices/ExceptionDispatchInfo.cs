using System;
using System.Diagnostics;
using Unity;

namespace System.Runtime.ExceptionServices
{
	/// <summary>Represents an exception whose state is captured at a certain point in code. </summary>
	// Token: 0x0200056F RID: 1391
	public sealed class ExceptionDispatchInfo
	{
		// Token: 0x06002B31 RID: 11057 RVA: 0x000AA054 File Offset: 0x000A8254
		private ExceptionDispatchInfo(Exception exception)
		{
			this.m_Exception = exception;
			StackTrace[] captured_traces = exception.captured_traces;
			int num = ((captured_traces == null) ? 0 : captured_traces.Length);
			StackTrace[] array = new StackTrace[num + 1];
			if (num != 0)
			{
				Array.Copy(captured_traces, 0, array, 0, num);
			}
			array[num] = new StackTrace(exception, 0, true);
			this.m_stackTrace = array;
		}

		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x06002B32 RID: 11058 RVA: 0x000AA0A7 File Offset: 0x000A82A7
		internal object BinaryStackTraceArray
		{
			get
			{
				return this.m_stackTrace;
			}
		}

		/// <summary>Creates an <see cref="T:System.Runtime.ExceptionServices.ExceptionDispatchInfo" /> object that represents the specified exception at the current point in code. </summary>
		/// <returns>An object that represents the specified exception at the current point in code. </returns>
		/// <param name="source">The exception whose state is captured, and which is represented by the returned object. </param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="source" /> is null. </exception>
		// Token: 0x06002B33 RID: 11059 RVA: 0x000AA0AF File Offset: 0x000A82AF
		public static ExceptionDispatchInfo Capture(Exception source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source", Environment.GetResourceString("Object cannot be null."));
			}
			return new ExceptionDispatchInfo(source);
		}

		/// <summary>Gets the exception that is represented by the current instance. </summary>
		/// <returns>The exception that is represented by the current instance. </returns>
		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x06002B34 RID: 11060 RVA: 0x000AA0CF File Offset: 0x000A82CF
		public Exception SourceException
		{
			get
			{
				return this.m_Exception;
			}
		}

		/// <summary>Throws the exception that is represented by the current <see cref="T:System.Runtime.ExceptionServices.ExceptionDispatchInfo" /> object, after restoring the state that was saved when the exception was captured. </summary>
		// Token: 0x06002B35 RID: 11061 RVA: 0x000AA0D7 File Offset: 0x000A82D7
		[StackTraceHidden]
		public void Throw()
		{
			this.m_Exception.RestoreExceptionDispatchInfo(this);
			throw this.m_Exception;
		}

		// Token: 0x06002B36 RID: 11062 RVA: 0x0001128F File Offset: 0x0000F48F
		[StackTraceHidden]
		public static void Throw(Exception source)
		{
			ExceptionDispatchInfo.Capture(source).Throw();
		}

		// Token: 0x06002B37 RID: 11063 RVA: 0x00017FA9 File Offset: 0x000161A9
		internal ExceptionDispatchInfo()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x0400168A RID: 5770
		private Exception m_Exception;

		// Token: 0x0400168B RID: 5771
		private object m_stackTrace;
	}
}
