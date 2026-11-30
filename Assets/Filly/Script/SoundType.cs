public enum SoundType
{
    None,
    Artillery_Shot,
    // [Ben] Filly, you forgot to change this one in Test.cs, it was crashing the main scene so I fixed it roughly
    // delete this + Test.cs when you don't need them anymore
    TestSound,
    // [Ben] My Jeep sounds, they're silent until you put clips in the SoundDatabase
    Jeep_Driving,
    Jeep_Explode,
    // [Ben] Tank and Turret shots, also silent until they have clips in the SoundDatabase
    Tank_Fire,
    Turret_Fire,
    Mech_Jump,
    Mech_Walk,
    Mech_Boost,
    Mech_Land,
    Mech_Dash,
    Mech_Hover,
    GatlingGun_Fire,
    LaserGun_Fire,
    Shotgun_Fire,
    Tank_Move,
    Radar_Beep,
    UI_ButtonClick,
    Artillery_Explosion,
    UI_ButtonHover,
    Objective_Explosion,
    AmmoBox,
    UI_SlotPopUp,
    UI_SlotSlide,
    Object_PingSound,
    UI_WinSound,
    UI_LoseSound,
    HealBox,
}