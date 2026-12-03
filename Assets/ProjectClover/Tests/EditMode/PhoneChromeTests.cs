using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace ProjectClover.Tests
{
    public class PhoneChromeTests
    {
        [Test]
        public void PortraitPutsOfferCirclesOnTheRightAndTheAppBarOnTheBottom()
        {
            var safe = new Rect(0f, 40f, 400f, 800f);
            var place = CloverPhoneChrome.Place(400f, 880f, safe, 1f);

            Assert.That(place.Landscape, Is.False);
            Assert.That(place.Shop.center.x, Is.GreaterThan(200f));
            Assert.That(place.Bouquet.y, Is.GreaterThan(place.Shop.yMax));
            Assert.That(place.Picnic.y, Is.GreaterThan(place.Bouquet.yMax));
            Assert.That(place.Dock.width, Is.GreaterThan(place.Dock.height));
            Assert.That(place.Dock.y, Is.GreaterThan(880f * .75f));
            Assert.That(place.VillageTab.width, Is.GreaterThan(place.VillageTab.height));
            Assert.That(place.Shop.Overlaps(place.Dock), Is.False);
            Assert.That(place.Picnic.Overlaps(place.Talk), Is.False);
            Assert.That(place.Shop.Overlaps(place.Pause), Is.False);
            var speech = place.SpeechCard(280f, 108f, 14f);
            Assert.That(speech.Overlaps(place.Dock), Is.False);
            Assert.That(speech.Overlaps(place.Talk), Is.False);
            Assert.That(place.AcceptsWalkTouch(400f, 880f, new Vector2(40f, 880f - place.Dock.center.y)), Is.False);
            Assert.That(place.AcceptsWalkTouch(400f, 880f, new Vector2(40f, 880f - place.Dock.y + 30f)), Is.True);
        }

        [Test]
        public void LandscapeMovesTheCirclesLeftAndTheAppBarToTheRight()
        {
            var safe = new Rect(20f, 0f, 800f, 400f);
            var place = CloverPhoneChrome.Place(840f, 400f, safe, 1f);
            var stickLine = 400f * (1f - .36f);

            Assert.That(place.Landscape, Is.True);
            Assert.That(place.Shop.x, Is.LessThan(120f));
            Assert.That(place.Bouquet.y, Is.GreaterThan(place.Shop.yMax));
            Assert.That(place.Picnic.yMax, Is.LessThan(stickLine + 1f));
            Assert.That(place.Dock.height, Is.GreaterThan(place.Dock.width));
            Assert.That(place.Dock.x, Is.GreaterThan(600f));
            Assert.That(place.ShopTab.y, Is.GreaterThan(place.VillageTab.yMax - .5f));
            Assert.That(place.PacksTab.y, Is.GreaterThan(place.ShopTab.yMax - .5f));
            Assert.That(place.Dock.Overlaps(place.Talk), Is.False);
            Assert.That(place.Dock.Overlaps(place.Pause), Is.False);
            var speech = place.SpeechCard(400f, 80f, 14f);
            Assert.That(speech.Overlaps(place.Dock), Is.False);
            Assert.That(speech.Overlaps(place.Shop), Is.False);
            Assert.That(speech.Overlaps(place.Talk), Is.False);
            Assert.That(place.AcceptsWalkTouch(840f, 400f, new Vector2(place.Shop.center.x, 400f - place.Shop.center.y)), Is.False);
            Assert.That(place.AcceptsWalkTouch(840f, 400f, new Vector2(36f, 24f)), Is.True);
        }

        [Test]
        public void PlaceholdersNameTheShopAndTheTwoPacks()
        {
            Assert.That(CloverPhoneChrome.SheetBody("Shop"), Is.EqualTo("Not for sale yet."));
            Assert.That(CloverPhoneChrome.SheetBody("Bouquet"), Is.EqualTo("Not for sale yet."));
            Assert.That(CloverPhoneChrome.SheetBody("Picnic"), Is.EqualTo("Not for sale yet."));
            Assert.That(CloverPhoneChrome.SheetBody("Packs"), Is.EqualTo("Bouquet and Picnic are not for sale yet."));
        }

        [Test]
        public void PhoneFollowsPortraitAndBothLandscapes()
        {
            Assert.That(PlayerSettings.defaultInterfaceOrientation, Is.EqualTo(UIOrientation.AutoRotation));
            Assert.That(PlayerSettings.allowedAutorotateToPortrait, Is.True);
            Assert.That(PlayerSettings.allowedAutorotateToPortraitUpsideDown, Is.False);
            Assert.That(PlayerSettings.allowedAutorotateToLandscapeLeft, Is.True);
            Assert.That(PlayerSettings.allowedAutorotateToLandscapeRight, Is.True);
        }

        [Test]
        public void PortraitCameraFitsACottageAndLandscapeStaysClose()
        {
            var phone = CloverCameraFollow.GameplaySize(390f, 844f);
            var monitor = CloverCameraFollow.GameplaySize(1920f, 1080f);
            var rabbit = CloverCameraFollow.RabbitHeight;
            Assert.That(phone * 2f * (390f / 844f), Is.GreaterThan(4.6f), "A portrait phone has to show a cottage beside the rabbit.");
            Assert.That(rabbit / (phone * 2f), Is.InRange(.16f, .30f));
            Assert.That(monitor, Is.EqualTo(3.54f).Within(.05f));
            Assert.That(rabbit / (monitor * 2f), Is.InRange(.16f, .30f));
        }

        [Test]
        public void StorybookFontsAndQuestChimeAreImported()
        {
            Assert.That(Resources.Load<Font>("Fonts/Fredoka-SemiBold"), Is.Not.Null);
            Assert.That(Resources.Load<Font>("Fonts/Nunito-Regular"), Is.Not.Null);
            Assert.That(Resources.Load<AudioClip>("Audio/quest-chime"), Is.Not.Null);
        }
    }
}
