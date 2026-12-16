
using System;
using UnityEngine;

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

    // Spin button
    public static event Action<bool> SpinButtonAvailabilityChanged;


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

    public static void RaiseSpinButtonAvailabilityChanged(bool available)
    {
        SpinButtonAvailabilityChanged?.Invoke(available);
    }
}
