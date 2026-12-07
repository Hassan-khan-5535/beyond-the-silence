using System;
using UnityEngine;
using UnityEngine.Audio;

namespace BeyondTheSilence.Player
{
    public enum HouseAudioBus { Master, Ambient, Music, Player, Interactions, Horror, UI }

    public enum HouseCue
    {
        WoodStep, TileStep, ConcreteStep, FlashlightOn, FlashlightOff, Damage, Death,
        DoorOpen, DoorClose, DoorLocked, KeyPickup, KeyUnlock, DrawerOpen, DrawerClose,
        FuseCover, FuseInsert, Breaker, PowerRestored, Keypad, PuzzleWrong, PuzzleRight,
        Battery, FirstAid, Paper, Exit, Pickup,
        DistantSteps, Whisper, Knock, Slam, DistantBreath, FloorCreak, MetalScrape,
        Stinger, Heartbeat, Presence, Chase
    }

    public sealed class HouseAudioLibrary : ScriptableObject
    {
        [Serializable]
        public struct Cue
        {
            public HouseCue name;
            public HouseAudioBus bus;
            [Range(0, 1)] public float gain;
            public AudioClip[] variants;
        }

        public TextAsset credits;
        public AudioMixer mixer;
        public AudioMixerGroup[] groups;
        public Cue[] cues;
        public AudioClip groundAir, upperAir, basementAir, rain, drips, mains, upstairsTimber, basementMetal;
        public AudioClip breathing, heartbeat, score;
    }
}
