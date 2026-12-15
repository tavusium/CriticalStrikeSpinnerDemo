using UnityEngine;


public enum SpinRewardType
{
    Bomb,
    Cash,
    Gold,
    AviatorGlasses,
    BaseballCap,
    ChestBig,
    ChestBronze,
    ChestGold,
    ChestSilver,
    ChestSmall,
    ChestStandard,
    ChestSuper,
    GrenadeM26,
    GrenadeM67,
    Healthshot2Neurostim,
    Healthshot2Regenerator,
    HelmetPumpkin,
    MleBayonetEasternTime,
    MleBayonetSummerVice,
    Molotov,
    ShotgunTier1,
    MleTier2,
    ShotgunTier3,
    SMGTier3,
    SniperTier3,
    PointsPistol,
    PointsRifle,
    PointsShotgun,
    PointsSMG,
    PointsSniper,
    PointsSubmachine,
    PointsKnife,
    PointsArmor,
    PointsVest,
}


[CreateAssetMenu(fileName = "spin_award_item_data", menuName = "Scriptable Objects/spin_award_item_data")]
public class spin_reward_item_data : ScriptableObject
{
    public string item_id;
    public string display_name;
    public Sprite item_icon;
    public SpinRewardType reward_type;

}
