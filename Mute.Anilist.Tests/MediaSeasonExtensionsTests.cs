using Mute.Anilist.Extensions;

namespace Mute.Anilist.Tests
{
    [TestClass]
    public sealed class MediaSeasonExtensionsTests
    {
        [TestMethod]
        public void DateTimeToSeason()
        {
            Assert.AreEqual(MediaSeason.Winter, new DateTime(2026, 1, 3).MediaSeason());
            Assert.AreEqual(MediaSeason.Winter, new DateTime(2026, 2, 13).MediaSeason());
            Assert.AreEqual(MediaSeason.Winter, new DateTime(2026, 3, 7).MediaSeason());
            
            Assert.AreEqual(MediaSeason.Spring, new DateTime(2026, 4, 4).MediaSeason());
            Assert.AreEqual(MediaSeason.Spring, new DateTime(2026, 5, 7).MediaSeason());
            Assert.AreEqual(MediaSeason.Spring, new DateTime(2026, 6, 17).MediaSeason());
            
            Assert.AreEqual(MediaSeason.Summer, new DateTime(2026, 7, 3).MediaSeason());
            Assert.AreEqual(MediaSeason.Summer, new DateTime(2026, 8, 3).MediaSeason());
            Assert.AreEqual(MediaSeason.Summer, new DateTime(2026, 9, 3).MediaSeason());
            
            Assert.AreEqual(MediaSeason.Fall, new DateTime(2026, 10, 3).MediaSeason());
            Assert.AreEqual(MediaSeason.Fall, new DateTime(2026, 11, 3).MediaSeason());
            Assert.AreEqual(MediaSeason.Fall, new DateTime(2026, 12, 3).MediaSeason());

        }
    }
}
