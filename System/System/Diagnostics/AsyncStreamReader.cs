using System;
using System.Collections;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace System.Diagnostics
{
	// Token: 0x020001B6 RID: 438
	internal class AsyncStreamReader : IDisposable
	{
		// Token: 0x06000A42 RID: 2626 RVA: 0x00032348 File Offset: 0x00030548
		internal AsyncStreamReader(Process process, Stream stream, UserCallBack callback, Encoding encoding)
			: this(process, stream, callback, encoding, 1024)
		{
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x0003235A File Offset: 0x0003055A
		internal AsyncStreamReader(Process process, Stream stream, UserCallBack callback, Encoding encoding, int bufferSize)
		{
			this.Init(process, stream, callback, encoding, bufferSize);
			this.messageQueue = new Queue();
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x00032388 File Offset: 0x00030588
		private void Init(Process process, Stream stream, UserCallBack callback, Encoding encoding, int bufferSize)
		{
			this.process = process;
			this.stream = stream;
			this.encoding = encoding;
			this.userCallBack = callback;
			this.decoder = encoding.GetDecoder();
			if (bufferSize < 128)
			{
				bufferSize = 128;
			}
			this.byteBuffer = new byte[bufferSize];
			this._maxCharsPerBuffer = encoding.GetMaxCharCount(bufferSize);
			this.charBuffer = new char[this._maxCharsPerBuffer];
			this.cancelOperation = false;
			this.eofEvent = new ManualResetEvent(false);
			this.sb = null;
			this.bLastCarriageReturn = false;
		}

		// Token: 0x06000A45 RID: 2629 RVA: 0x0003241D File Offset: 0x0003061D
		public virtual void Close()
		{
			this.Dispose(true);
		}

		// Token: 0x06000A46 RID: 2630 RVA: 0x00032426 File Offset: 0x00030626
		void IDisposable.Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000A47 RID: 2631 RVA: 0x00032438 File Offset: 0x00030638
		protected virtual void Dispose(bool disposing)
		{
			object obj = this.syncObject;
			lock (obj)
			{
				if (disposing && this.stream != null)
				{
					if (this.asyncReadResult != null && !this.asyncReadResult.IsCompleted && this.stream is FileStream)
					{
						SafeHandle safeFileHandle = ((FileStream)this.stream).SafeFileHandle;
						MonoIOError monoIOError;
						while (!this.asyncReadResult.IsCompleted && (MonoIO.Cancel(safeFileHandle, out monoIOError) || monoIOError != MonoIOError.ERROR_NOT_SUPPORTED))
						{
							this.asyncReadResult.AsyncWaitHandle.WaitOne(200);
						}
					}
					this.stream.Close();
				}
				if (this.stream != null)
				{
					this.stream = null;
					this.encoding = null;
					this.decoder = null;
					this.byteBuffer = null;
					this.charBuffer = null;
				}
				if (this.eofEvent != null)
				{
					this.eofEvent.Close();
					this.eofEvent = null;
				}
			}
		}

		// Token: 0x06000A48 RID: 2632 RVA: 0x00032534 File Offset: 0x00030734
		internal void BeginReadLine()
		{
			if (this.cancelOperation)
			{
				this.cancelOperation = false;
			}
			if (this.sb == null)
			{
				this.sb = new StringBuilder(1024);
				this.asyncReadResult = this.stream.BeginRead(this.byteBuffer, 0, this.byteBuffer.Length, new AsyncCallback(this.ReadBuffer), null);
				return;
			}
			this.FlushMessageQueue();
		}

		// Token: 0x06000A49 RID: 2633 RVA: 0x0003259C File Offset: 0x0003079C
		internal void CancelOperation()
		{
			this.cancelOperation = true;
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x000325A8 File Offset: 0x000307A8
		private void ReadBuffer(IAsyncResult ar)
		{
			int num;
			try
			{
				object obj = this.syncObject;
				lock (obj)
				{
					this.asyncReadResult = null;
					if (this.stream == null)
					{
						num = 0;
					}
					else
					{
						num = this.stream.EndRead(ar);
					}
				}
			}
			catch (IOException)
			{
				num = 0;
			}
			catch (OperationCanceledException)
			{
				num = 0;
			}
			for (;;)
			{
				object obj;
				if (num == 0)
				{
					Queue queue = this.messageQueue;
					lock (queue)
					{
						if (this.sb.Length != 0)
						{
							this.messageQueue.Enqueue(this.sb.ToString());
							this.sb.Length = 0;
						}
						this.messageQueue.Enqueue(null);
					}
					try
					{
						this.FlushMessageQueue();
						break;
					}
					finally
					{
						obj = this.syncObject;
						lock (obj)
						{
							if (this.eofEvent != null)
							{
								try
								{
									this.eofEvent.Set();
								}
								catch (ObjectDisposedException)
								{
								}
							}
						}
					}
				}
				obj = this.syncObject;
				lock (obj)
				{
					if (this.decoder == null)
					{
						num = 0;
						continue;
					}
					int chars = this.decoder.GetChars(this.byteBuffer, 0, num, this.charBuffer, 0);
					this.sb.Append(this.charBuffer, 0, chars);
				}
				this.GetLinesFromStringBuilder();
				obj = this.syncObject;
				lock (obj)
				{
					if (this.stream == null)
					{
						num = 0;
						continue;
					}
					this.asyncReadResult = this.stream.BeginRead(this.byteBuffer, 0, this.byteBuffer.Length, new AsyncCallback(this.ReadBuffer), null);
				}
				break;
			}
		}

		// Token: 0x06000A4B RID: 2635 RVA: 0x000327CC File Offset: 0x000309CC
		private void GetLinesFromStringBuilder()
		{
			int i = this.currentLinePos;
			int num = 0;
			int length = this.sb.Length;
			if (this.bLastCarriageReturn && length > 0 && this.sb[0] == '\n')
			{
				i = 1;
				num = 1;
				this.bLastCarriageReturn = false;
			}
			while (i < length)
			{
				char c = this.sb[i];
				if (c == '\r' || c == '\n')
				{
					string text = this.sb.ToString(num, i - num);
					num = i + 1;
					if (c == '\r' && num < length && this.sb[num] == '\n')
					{
						num++;
						i++;
					}
					Queue queue = this.messageQueue;
					lock (queue)
					{
						this.messageQueue.Enqueue(text);
					}
				}
				i++;
			}
			if (this.sb[length - 1] == '\r')
			{
				this.bLastCarriageReturn = true;
			}
			if (num < length)
			{
				if (num == 0)
				{
					this.currentLinePos = i;
				}
				else
				{
					this.sb.Remove(0, num);
					this.currentLinePos = 0;
				}
			}
			else
			{
				this.sb.Length = 0;
				this.currentLinePos = 0;
			}
			this.FlushMessageQueue();
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x00032914 File Offset: 0x00030B14
		private void FlushMessageQueue()
		{
			while (this.messageQueue.Count > 0)
			{
				Queue queue = this.messageQueue;
				lock (queue)
				{
					if (this.messageQueue.Count > 0)
					{
						string text = (string)this.messageQueue.Dequeue();
						if (!this.cancelOperation)
						{
							this.userCallBack(text);
						}
					}
					continue;
				}
				break;
			}
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x00032990 File Offset: 0x00030B90
		internal void WaitUtilEOF()
		{
			if (this.eofEvent != null)
			{
				this.eofEvent.WaitOne();
				this.eofEvent.Close();
				this.eofEvent = null;
			}
		}

		// Token: 0x04000785 RID: 1925
		private Stream stream;

		// Token: 0x04000786 RID: 1926
		private Encoding encoding;

		// Token: 0x04000787 RID: 1927
		private Decoder decoder;

		// Token: 0x04000788 RID: 1928
		private byte[] byteBuffer;

		// Token: 0x04000789 RID: 1929
		private char[] charBuffer;

		// Token: 0x0400078A RID: 1930
		private int _maxCharsPerBuffer;

		// Token: 0x0400078B RID: 1931
		private Process process;

		// Token: 0x0400078C RID: 1932
		private UserCallBack userCallBack;

		// Token: 0x0400078D RID: 1933
		private bool cancelOperation;

		// Token: 0x0400078E RID: 1934
		private ManualResetEvent eofEvent;

		// Token: 0x0400078F RID: 1935
		private Queue messageQueue;

		// Token: 0x04000790 RID: 1936
		private StringBuilder sb;

		// Token: 0x04000791 RID: 1937
		private bool bLastCarriageReturn;

		// Token: 0x04000792 RID: 1938
		private int currentLinePos;

		// Token: 0x04000793 RID: 1939
		private object syncObject = new object();

		// Token: 0x04000794 RID: 1940
		private IAsyncResult asyncReadResult;
	}
}
