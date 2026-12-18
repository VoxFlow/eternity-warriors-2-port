namespace Glu.MobileAppTracking
{
	public class MobileAppTrackingLogger : Logger
	{
		public static void Debug(string format, params object[] args)
		{
			string message = string.Format(format, args);
			Logger.log(LOG_TYPE.MobileAppTracking, message, false);
		}
	}
}
