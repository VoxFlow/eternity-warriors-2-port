public class MessageHook
{
	public delegate void MessageHandler(byte[] bytes);

	private static MessageHandler mMessageHandler;

	public static void ReceiveMessage(byte[] bytes)
	{
		if (mMessageHandler != null)
		{
			mMessageHandler(bytes);
		}
	}

	public static void SetMessageHandler(MessageHandler handler)
	{
		mMessageHandler = handler;
	}
}
