using NUnit.Framework;

namespace DesignPatterns.D23_Observer
{
    public class ObserverTests
    {
        [Test]
        public void ShortDip_StillGivesTheTrophy()
        {
            var boss = new Boss();
            var trophy = new TrophyTracker();
            trophy.Follow(boss);

            boss.Hit(80);
            boss.Heal(80);

            Assert.That(trophy.Earned, Is.True);
        }

        [Test]
        public void Unfollow_StopsNotifications()
        {
            var boss = new Boss();
            var bar = new HealthBar();
            var music = new MusicDirector();
            var trophy = new TrophyTracker();
            bar.Follow(boss);
            music.Follow(boss);
            trophy.Follow(boss);
            bar.Unfollow(boss);
            music.Unfollow(boss);
            trophy.Unfollow(boss);

            boss.Hit(90);

            Assert.That(bar.Shown, Is.EqualTo(Boss.MaxHealth));
            Assert.That(music.Track, Is.EqualTo("calm"));
            Assert.That(trophy.Earned, Is.False);
        }

        [Test]
        public void Naive_Polling_MissesAShortDip()
        {
            var boss = new Boss();
            var trophy = new NaiveTrophyTracker();
            trophy.Poll(boss);

            boss.Hit(80);
            boss.Heal(80);
            trophy.Poll(boss);

            Assert.That(trophy.Earned, Is.False);
        }
    }
}
