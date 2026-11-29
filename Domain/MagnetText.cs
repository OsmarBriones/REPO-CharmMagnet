using System.Globalization;

namespace CharmMagnet.Domain
{
	/// <summary>The sentence the player reads while holding the Magnet, built from the settings in force.</summary>
	internal static class MagnetText
	{
		internal static string Describe(float radiusMetres)
		{
			return $"In your pocket: hold a cart and small valuables within {radiusMetres.ToString("0.##", CultureInfo.InvariantCulture)} m jump into it.";
		}
	}
}
