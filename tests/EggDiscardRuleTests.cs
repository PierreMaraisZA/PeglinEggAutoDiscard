using PeglinEggAutoDiscard.Core;
using Xunit;

namespace PeglinEggAutoDiscard.Tests
{
    public class EggDiscardRuleTests
    {
        /// <summary>A breakable Egg, aimed, nothing in the way, one discard available.</summary>
        private static EggDiscardState Ready() => new EggDiscardState
        {
            Enabled = true,
            BattleActive = true,
            AwaitingShot = true,
            IsEgg = true,
            CanBeLost = true,
            OrbAvailable = true,
            Armed = true,
            AlreadyDiscarded = false,
            Blocked = false,
            DiscardsUsed = 0,
            MaxDiscards = 1,
        };

        [Fact]
        public void BreakableEggWithDiscardLeftIsDiscarded()
        {
            Assert.Equal(EggDiscardAction.Discard, EggDiscardRule.Decide(Ready()));
        }

        [Fact]
        public void DefaultStateDoesNothing()
        {
            Assert.Equal(EggDiscardAction.None, EggDiscardRule.Decide(default));
        }

        [Fact]
        public void DisabledDoesNothing()
        {
            EggDiscardState s = Ready();
            s.Enabled = false;
            Assert.Equal(EggDiscardAction.None, EggDiscardRule.Decide(s));
        }

        [Fact]
        public void OutsideBattleDoesNothing()
        {
            EggDiscardState s = Ready();
            s.BattleActive = false;
            Assert.Equal(EggDiscardAction.None, EggDiscardRule.Decide(s));
        }

        [Fact]
        public void OtherOrbsAreNeverDiscarded()
        {
            EggDiscardState s = Ready();
            s.IsEgg = false;
            Assert.Equal(EggDiscardAction.None, EggDiscardRule.Decide(s));
        }

        [Fact]
        public void EggThatCannotBeLostKeepsTheDiscard()
        {
            EggDiscardState s = Ready();
            s.CanBeLost = false;
            Assert.Equal(EggDiscardAction.None, EggDiscardRule.Decide(s));
        }

        [Fact]
        public void EggThatCannotBeLostDoesNotWarnWhenOutOfDiscards()
        {
            EggDiscardState s = Ready();
            s.CanBeLost = false;
            s.DiscardsUsed = 1;
            Assert.Equal(EggDiscardAction.None, EggDiscardRule.Decide(s));
        }

        [Fact]
        public void WaitsUntilTheBattleIsAwaitingAShot()
        {
            EggDiscardState s = Ready();
            s.AwaitingShot = false;
            Assert.Equal(EggDiscardAction.None, EggDiscardRule.Decide(s));
        }

        [Fact]
        public void FiredEggIsLeftAlone()
        {
            EggDiscardState s = Ready();
            s.OrbAvailable = false;
            Assert.Equal(EggDiscardAction.None, EggDiscardRule.Decide(s));
        }

        [Fact]
        public void WaitsWhileSomethingBlocksTheDiscard()
        {
            EggDiscardState s = Ready();
            s.Blocked = true;
            Assert.Equal(EggDiscardAction.None, EggDiscardRule.Decide(s));
        }

        [Fact]
        public void AllDiscardsUsedReportsNoDiscardLeft()
        {
            EggDiscardState s = Ready();
            s.DiscardsUsed = 1;
            Assert.Equal(EggDiscardAction.NoDiscardLeft, EggDiscardRule.Decide(s));
        }

        [Fact]
        public void NoDiscardLeftIsReportedEvenWhileBlocked()
        {
            EggDiscardState s = Ready();
            s.DiscardsUsed = 1;
            s.Blocked = true;
            Assert.Equal(EggDiscardAction.NoDiscardLeft, EggDiscardRule.Decide(s));
        }

        [Fact]
        public void NoDiscardRelicMeansZeroDiscards()
        {
            EggDiscardState s = Ready();
            s.MaxDiscards = 0;
            Assert.Equal(EggDiscardAction.NoDiscardLeft, EggDiscardRule.Decide(s));
        }

        [Fact]
        public void ExtraDiscardRelicAllowsASecondDiscard()
        {
            EggDiscardState s = Ready();
            s.DiscardsUsed = 1;
            s.MaxDiscards = 2;
            Assert.Equal(EggDiscardAction.Discard, EggDiscardRule.Decide(s));
        }

        [Fact]
        public void UsedCountAboveMaxStillCountsAsNoneLeft()
        {
            EggDiscardState s = Ready();
            s.DiscardsUsed = 3;
            s.MaxDiscards = 1;
            Assert.Equal(EggDiscardAction.NoDiscardLeft, EggDiscardRule.Decide(s));
        }

        [Fact]
        public void WaitsForTheDrawAnimationToFinish()
        {
            EggDiscardState s = Ready();
            s.Armed = false;
            Assert.Equal(EggDiscardAction.None, EggDiscardRule.Decide(s));
        }

        [Fact]
        public void SameEggIsNeverDiscardedTwice()
        {
            EggDiscardState s = Ready();
            s.AlreadyDiscarded = true;
            s.MaxDiscards = 2;
            Assert.Equal(EggDiscardAction.None, EggDiscardRule.Decide(s));
        }

        [Fact]
        public void NoWarningBeforeTheEggIsArmed()
        {
            EggDiscardState s = Ready();
            s.DiscardsUsed = 1;
            s.Armed = false;
            Assert.Equal(EggDiscardAction.None, EggDiscardRule.Decide(s));
        }

        [Fact]
        public void NoWarningWhileNotAwaitingAShot()
        {
            EggDiscardState s = Ready();
            s.DiscardsUsed = 1;
            s.AwaitingShot = false;
            Assert.Equal(EggDiscardAction.None, EggDiscardRule.Decide(s));
        }

        [Fact]
        public void NoWarningForAFiredEgg()
        {
            EggDiscardState s = Ready();
            s.DiscardsUsed = 1;
            s.OrbAvailable = false;
            Assert.Equal(EggDiscardAction.None, EggDiscardRule.Decide(s));
        }

        [Fact]
        public void DisabledGivesNoWarningEvenWithoutDiscards()
        {
            EggDiscardState s = Ready();
            s.Enabled = false;
            s.DiscardsUsed = 1;
            Assert.Equal(EggDiscardAction.None, EggDiscardRule.Decide(s));
        }

        [Fact]
        public void NegativeMaxIsTreatedAsNoneLeft()
        {
            EggDiscardState s = Ready();
            s.MaxDiscards = -1;
            Assert.Equal(EggDiscardAction.NoDiscardLeft, EggDiscardRule.Decide(s));
        }
    }

    public class OncePerKeyTests
    {
        [Fact]
        public void FirstSightOfAKeyIsTrue()
        {
            Assert.True(new OncePerKey().First(5));
        }

        [Fact]
        public void RepeatedKeyIsFalse()
        {
            OncePerKey once = new OncePerKey();
            once.First(5);
            Assert.False(once.First(5));
            Assert.False(once.First(5));
        }

        [Fact]
        public void NewKeyIsTrueAgain()
        {
            OncePerKey once = new OncePerKey();
            once.First(5);
            Assert.True(once.First(6));
        }

        [Fact]
        public void ReturningToAnEarlierKeyIsTrue()
        {
            OncePerKey once = new OncePerKey();
            once.First(5);
            once.First(6);
            Assert.True(once.First(5));
        }

        [Fact]
        public void SeenIsFalseBeforeAnyKey()
        {
            Assert.False(new OncePerKey().Seen(0));
        }

        [Fact]
        public void SeenTracksOnlyTheLastKey()
        {
            OncePerKey once = new OncePerKey();
            once.First(5);
            Assert.True(once.Seen(5));
            once.First(6);
            Assert.False(once.Seen(5));
            Assert.True(once.Seen(6));
        }

        [Fact]
        public void SeenDoesNotConsumeTheFirstCall()
        {
            OncePerKey once = new OncePerKey();
            Assert.False(once.Seen(7));
            Assert.True(once.First(7));
        }

        [Fact]
        public void ZeroAndNegativeKeysWork()
        {
            OncePerKey once = new OncePerKey();
            Assert.True(once.First(0));
            Assert.False(once.First(0));
            Assert.True(once.First(-1));
        }
    }
}
