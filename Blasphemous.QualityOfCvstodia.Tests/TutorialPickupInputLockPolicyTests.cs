using Blasphemous.QualityOfCvstodia.Components;
using System.Collections.Generic;
using Xunit;

namespace Blasphemous.QualityOfCvstodia.Tests;

public sealed class TutorialPickupInputLockPolicyTests
{
    public static IEnumerable<object[]> DecisionMatrix()
    {
        for (int bits = 0; bits < 32; bits++)
        {
            const int bypassBits = 1 | 8;
            bool modFixEnabled = (bits & 1) != 0;
            bool tutorialsEnabled = (bits & 2) != 0;
            bool callerRequestedBlocking = (bits & 4) != 0;
            bool hasPendingTutorial = (bits & 8) != 0;
            bool tutorialUnlocked = (bits & 16) != 0;
            bool expected = bits == bypassBits;

            yield return new object[]
            {
                modFixEnabled,
                tutorialsEnabled,
                callerRequestedBlocking,
                hasPendingTutorial,
                tutorialUnlocked,
                expected,
            };
        }
    }

    [Theory]
    [MemberData(nameof(DecisionMatrix))]
    public void ShouldBypass_UsesAllFiveInputs(
        bool modFixEnabled,
        bool tutorialsEnabled,
        bool callerRequestedBlocking,
        bool hasPendingTutorial,
        bool tutorialUnlocked,
        bool expected)
    {
        bool actual = TutorialPickupInputLockPolicy.ShouldBypass(
            modFixEnabled,
            tutorialsEnabled,
            callerRequestedBlocking,
            hasPendingTutorial,
            tutorialUnlocked);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void DecisionMatrix_CoversEveryBooleanCombination()
    {
        HashSet<string> combinations = new HashSet<string>();
        int bypassCount = 0;

        foreach (object[] row in DecisionMatrix())
        {
            Assert.Equal(6, row.Length);
            bool expected = (bool)row[5];
            if (expected)
            {
                bypassCount++;
            }

            combinations.Add(string.Join(",", row[0], row[1], row[2], row[3], row[4]));
        }

        Assert.Equal(32, combinations.Count);
        Assert.Equal(1, bypassCount);
    }

    [Theory]
    [InlineData(false, false, false, true, false)]
    [InlineData(true, false, true, true, false)]
    [InlineData(true, true, false, true, false)]
    [InlineData(true, false, false, false, false)]
    [InlineData(true, false, false, true, true)]
    public void ShouldBypass_RejectsSingleChangedCondition(
        bool modFixEnabled,
        bool tutorialsEnabled,
        bool callerRequestedBlocking,
        bool hasPendingTutorial,
        bool tutorialUnlocked)
    {
        Assert.False(
            TutorialPickupInputLockPolicy.ShouldBypass(
                modFixEnabled,
                tutorialsEnabled,
                callerRequestedBlocking,
                hasPendingTutorial,
                tutorialUnlocked));
    }
}
