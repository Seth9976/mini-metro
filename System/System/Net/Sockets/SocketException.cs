using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace System.Net.Sockets
{
	/// <summary>The exception that is thrown when a socket error occurs.</summary>
	// Token: 0x020005C6 RID: 1478
	[Serializable]
	public class SocketException : Win32Exception
	{
		// Token: 0x060027E7 RID: 10215
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern int WSAGetLastError_icall();

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Sockets.SocketException" /> class with the last operating system error code.</summary>
		// Token: 0x060027E8 RID: 10216 RVA: 0x0009E045 File Offset: 0x0009C245
		public SocketException()
			: base(SocketException.WSAGetLastError_icall())
		{
		}

		// Token: 0x060027E9 RID: 10217 RVA: 0x00074862 File Offset: 0x00072A62
		internal SocketException(int error, string message)
			: base(error, message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Sockets.SocketException" /> class with the specified error code.</summary>
		/// <param name="errorCode">The error code that indicates the error that occurred. </param>
		// Token: 0x060027EA RID: 10218 RVA: 0x00074859 File Offset: 0x00072A59
		public SocketException(int errorCode)
			: base(errorCode)
		{
		}

		// Token: 0x060027EB RID: 10219 RVA: 0x00074859 File Offset: 0x00072A59
		internal SocketException(SocketError socketError)
			: base((int)socketError)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Sockets.SocketException" /> class from the specified instances of the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> and <see cref="T:System.Runtime.Serialization.StreamingContext" /> classes.</summary>
		/// <param name="serializationInfo">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> instance that contains the information that is required to serialize the new <see cref="T:System.Net.Sockets.SocketException" /> instance. </param>
		/// <param name="streamingContext">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains the source of the serialized stream that is associated with the new <see cref="T:System.Net.Sockets.SocketException" /> instance. </param>
		// Token: 0x060027EC RID: 10220 RVA: 0x0007486C File Offset: 0x00072A6C
		protected SocketException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}

		/// <summary>Gets the error code that is associated with this exception.</summary>
		/// <returns>An integer error code that is associated with this exception.</returns>
		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x060027ED RID: 10221 RVA: 0x00074876 File Offset: 0x00072A76
		public override int ErrorCode
		{
			get
			{
				return base.NativeErrorCode;
			}
		}

		/// <summary>Gets the error message that is associated with this exception.</summary>
		/// <returns>A string that contains the error message. </returns>
		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x060027EE RID: 10222 RVA: 0x0009E052 File Offset: 0x0009C252
		public override string Message
		{
			get
			{
				if (this.m_EndPoint == null)
				{
					return base.Message;
				}
				return base.Message + " " + this.m_EndPoint.ToString();
			}
		}

		/// <summary>Gets the error code that is associated with this exception.</summary>
		/// <returns>An integer error code that is associated with this exception.</returns>
		// Token: 0x170008D8 RID: 2264
		// (get) Token: 0x060027EF RID: 10223 RVA: 0x00074876 File Offset: 0x00072A76
		public SocketError SocketErrorCode
		{
			get
			{
				return (SocketError)base.NativeErrorCode;
			}
		}

		// Token: 0x0400196B RID: 6507
		[NonSerialized]
		private EndPoint m_EndPoint;
	}
}
