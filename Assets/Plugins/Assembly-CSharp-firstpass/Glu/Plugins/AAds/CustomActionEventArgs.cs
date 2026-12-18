using System;

namespace Glu.Plugins.AAds
{
	public class CustomActionEventArgs : EventArgs
	{
		public string Method { get; private set; }

		public Uri Uri { get; private set; }

		public object Data { get; private set; }

		public CustomActionEventArgs(string method, Uri uri)
			: this(method, uri, null)
		{
		}

		public CustomActionEventArgs(string method, Uri uri, object data)
		{
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			Method = method;
			Uri = uri;
			Data = data;
		}
	}
}
