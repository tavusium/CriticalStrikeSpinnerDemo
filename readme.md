~~~~~ Revision 1 Update Notes ~~~~~


• (1. Gate Leave on not spinning and Safe/Super zone from one place; stop re-enabling it after every spin.)
    Demo Guides states:
        "Player can choose to leave when wheel is not spinning and when the zone is safe or at the super zone."

    I don't really understand that if the leave button should be enabled anytime, or only when the zone is safe/super.

    The revision statement says stop re-enabling it after every spin, so I decided that is will be only
    enabled in the beginning of a safe/super zone while not spinning.

• (2. Remove the free unlimited ad revive or give it a real, exhaustible cost. )
    Ads Revive Option Removed. 

• (3. Add zone-based reward scaling so risk zones stop reusing identical bronze rewards.)
    We have two options here: Pre-defined reward sets for each zone, 
    which are indefinitely many with a possible soft cap;
    or a multiplier that scales the rewards by the zone counter.

    I don't know which one do you want, but I would do the first option in production,
    with an ending, something like the 2nd super zone.
    Yet, I find this unnecessary for the demo. It can be done with just a list of reward data,
    defined in the editor using a ScriptableObject class.

    For the demo, I implemented a multiplier that scales the bronze rewards.

    Beauty of the resulting integers can be manipulated easily later as a design choice, if requested. 
    For example, 5454 -> 5450, 68 -> 65, 15213 -> 15200

    Again, Initial Reward List, Multipliers and the Calculation can be changed and optimized however you like.

• (4. Pay out or store every collected item on claim, using typed reward/currency definitions instead of "cash"/"gold" strings. )
    SpinRewardType<enum> added.
    Item data is updated accordingly in the editor.
    String IDs for item type checks replaced with a type-safe enum.

    Player Inventory is now represented in Player Currency Manager with a basic dictionary, with an add to inventory method.

    I'm not sure that if you expect me to show the current inventory somewhere, but this is not stated anywhere,
    so the inventory is just a data in the memory for now.

• (5. Derive slot count from the list and validate exactly one bomb per risk wheel in OnValidate.)
    Slot count is now derived from the list length.
    Bomb count and List integrity is checked in OnValidate of spin_minigame_manager.cs
    Since I'm forbidden to use Debug logs, and otherwise is not stated, the check does not do anything.

• (6. Split the two bidirectionally coupled god managers into rules, presentation and economy linked by a type-safe event bus.)

    Managers now split into Economy and Presentation via SpinEvents class, utilizing action-event-subsciptions
    ~Took a lot of time..~


• (7. Tie every tween to its owner with SetLink/Kill and pair every AddListener with RemoveListener.)
    Every Tween is Linked to its owner.
    Every AddListener has its RemoveListener, project-wide.


• (8. Destroy or recycle old round-counter items instead of growing the child list each round.)
    After the zone 13, left-most side counter content becomes invisible, hence destroy.
    ~cant believe i forgot to do this before~

• (9. Apply code standards: namespaces, PascalCase types, _camelCase privates, constants for magic numbers, no Debug.Log or commented-out code.)
    Tried applying these as much as all the places i find required.

• (10. Add a README, feature branch, tagged GitHub Release instead of committed APK, and 20:9/16:9/4:3 screenshots.)
    This is the readme file, i'm not sure what you want me to state here.
    I have this revision_1 branch now, branched from the previous assignment.
    A new release will be available.
    I've not changed any gameplay or UI features, so old screenshots and gameplay video are still relevant, can be 
    found in the drive.
