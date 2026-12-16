
using System;
using UnityEngine;

public enum SpinUiSound
{
    Revive,
    GiveUp,
    Leave,
    GoBack,
    LastChancePanel
}

public readonly struct SpinRewardCollectionResult
{
    public readonly int index;
    public readonly RewardEntry reward;
    public readonly bool is_new;

    public SpinRewardCollectionResult(
        int index,
        RewardEntry reward,
        bool isNew)
    {
        this.index = index;
        this.reward = reward;
        is_new = isNew;
    }
}

public static class SpinEvents
{
    // Zone changes
    public static event Action<SpinWheelZoneType, spin_wheel_zone_reward_list, bool> ZoneChanged;

    // Spin result
    public static event Action<int> SpinLanded;
    public static event Action BombLanded;

    // Reward presentation
    public static event Action<RewardEntry, RectTransform> RewardPresentationRequested;
    public static event Action RewardPresentationCompleted;
    public static event Action<RectTransform> RewardEntryReady;

    // Spin button
    public static event Action<bool> SpinButtonAvailabilityChanged;

    // Economy
    public static event Action<RewardEntry> RewardCollectionRequested;
    public static event Action<SpinRewardCollectionResult> RewardCollected;
    public static event Action RewardsClaimRequested;
    public static event Action EconomyResetRequested;
    public static event Action RevivePurchaseRequested;
    public static event Action<bool> RevivePurchaseCompleted;
    public static event Func<int> ReviveCostRequested;

    // UI presentation
    public static event Action<SpinUiSound> UiSoundRequested;
    public static event Action LoseViewRequested;
    public static event Action GiveUpPopupRequested;
    public static event Action LeavePopupRequested;
    public static event Action LeavePopupClosed;
    public static event Action LastChancePopupClosed;
    public static event Action MinigameStarted;
    public static event Action MinigameExited;

    public static void RaiseZoneChanged(
        SpinWheelZoneType zoneType,
        spin_wheel_zone_reward_list rewards,
        bool isSilent)
    {
        ZoneChanged?.Invoke(zoneType, rewards, isSilent);
    }

    public static void RaiseSpinLanded(int landedIndex)
    {
        SpinLanded?.Invoke(landedIndex);
    }

    public static void RaiseBombLanded()
    {
        BombLanded?.Invoke();
    }

    public static void RaiseRewardPresentationRequested(
        RewardEntry reward,
        RectTransform target)
    {
        RewardPresentationRequested?.Invoke(reward, target);
    }

    public static void RaiseRewardPresentationCompleted()
    {
        RewardPresentationCompleted?.Invoke();
    }

    public static void RaiseRewardEntryReady(RectTransform target)
    {
        RewardEntryReady?.Invoke(target);
    }

    public static void RaiseSpinButtonAvailabilityChanged(bool available)
    {
        SpinButtonAvailabilityChanged?.Invoke(available);
    }

    // Economy
    public static void RaiseRewardCollectionRequested(RewardEntry reward)
    {
        RewardCollectionRequested?.Invoke(reward);
    }

    public static void RaiseRewardCollected(SpinRewardCollectionResult result)
    {
        RewardCollected?.Invoke(result);
    }

    public static void RaiseRewardsClaimRequested()
    {
        RewardsClaimRequested?.Invoke();
    }

    public static void RaiseEconomyResetRequested()
    {
        EconomyResetRequested?.Invoke();
    }

    public static void RaiseRevivePurchaseRequested()
    {
        RevivePurchaseRequested?.Invoke();
    }

    public static void RaiseRevivePurchaseCompleted(bool success)
    {
        RevivePurchaseCompleted?.Invoke(success);
    }

    public static int RequestReviveCost()
    {
        return ReviveCostRequested?.Invoke() ?? 0;
    }

    // UI presentation
    public static void RaiseUiSoundRequested(SpinUiSound sound)
    {
        UiSoundRequested?.Invoke(sound);
    }

    public static void RaiseLoseViewRequested()
    {
        LoseViewRequested?.Invoke();
    }

    public static void RaiseGiveUpPopupRequested()
    {
        GiveUpPopupRequested?.Invoke();
    }

    public static void RaiseLeavePopupRequested()
    {
        LeavePopupRequested?.Invoke();
    }

    public static void RaiseLeavePopupClosed()
    {
        LeavePopupClosed?.Invoke();
    }

    public static void RaiseLastChancePopupClosed()
    {
        LastChancePopupClosed?.Invoke();
    }

    public static void RaiseMinigameStarted()
    {
        MinigameStarted?.Invoke();
    }

    public static void RaiseMinigameExited()
    {
        MinigameExited?.Invoke();
    }
}
