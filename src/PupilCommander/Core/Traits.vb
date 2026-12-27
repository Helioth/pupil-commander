' What a brute can win when it reaches a new level. The values follow the tables of Labrute.Inventory.dll, and the names
' are the ones of the pictures and boxes of the search engine and of the offline predictor.

Public Enum Speciality
    HerculeanStrength
    FelineAgility
    BoltOfLightning
    Vitality
    Immortal
    MasterOfArms
    MartialArts
    SixthSense
    Pugnacious
    TornadoOfBlows
    Shield
    Armour
    ToughenedSkin
    Untouchable
    Sabotage
    Impact
    StrongArm
    Implacable
    Survival
    Thief
    FierceBrute
    TragicPotion
    Net
    Bomb
    Hammer
    CryOfTheDamned
    Hypnosis
    Deluge
End Enum

Public Enum Pet
    FirstDog
    SecondDog
    ThirdDog
    Wolf
    Bear
End Enum

''' <remarks>The missing values, 0 and 12, are the fists of the brute and the fangs of its pets.</remarks>
Public Enum Weapon
    Knife = 1
    Broadsword
    Lance
    Baton
    Trident
    Hatchet
    Sabre
    StoneHammer
    Sword
    Fan
    NinjaStars
    Bumps = 13
    IronMace
    MammothBone
    Flail
    Whip
    Sai
    Leek
    CoffeeCup
    FryingPan
    PiouPiouz
    Halberd
    Trombone
    Keyboard
    NoodleBowl
    TennisRacket
End Enum

''' <summary>The points of a brute.</summary>
Public Enum PointKind
    Health = 1
    Strength
    Agility
    Speed
End Enum

''' <summary>The totals of a brute.</summary>
Public Enum TotalKind
    Pets
    Specialities
    PetsAndSpecialities
    Weapons
    ''' <summary>Strength, agility and speed together.</summary>
    Points
End Enum
