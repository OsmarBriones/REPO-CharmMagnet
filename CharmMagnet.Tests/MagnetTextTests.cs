using CharmMagnet.Domain;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CharmMagnet.Tests;

[TestClass]
public class MagnetTextTests
{
	[TestMethod]
	public void Describe_NamesTheRadiusInForce()
	{
		Assert.AreEqual(
			"In your pocket: hold a cart and small valuables within 7.5 m jump into it.",
			MagnetText.Describe(7.5f));
	}
}
