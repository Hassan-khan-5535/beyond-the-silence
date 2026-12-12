using System;
using UnityEngine;

namespace BeyondTheSilence.Player
{
    [DefaultExecutionOrder(120)]
    public sealed class HouseAudio : MonoBehaviour
    {
        private const int VoiceCount = 10;
        private const float Silence = .0005f;
        private static readonly string[] VolumeParameters =
        {
            "MasterVolume", "AmbientVolume", "MusicVolume", "PlayerVolume",
            "InteractionsVolume", "HorrorVolume", "UIVolume"
        };
        private static HouseAudio current;

        [SerializeField] private HouseAudioLibrary library;
        [SerializeField] private PlayerController player;
        [SerializeField] private HouseObjectives house;

        private readonly AudioSource[] voices = new AudioSource[VoiceCount];
        private readonly AudioLowPassFilter[] filters = new AudioLowPassFilter[VoiceCount];
        private readonly double[] ending = new double[VoiceCount];
        private readonly int[] priorities = new int[VoiceCount];
        private readonly int[] voiceTokens = new int[VoiceCount];
        private int nextVoiceToken;
        private readonly float[] gains = new float[7];
        private readonly float[] targets = new float[7];
        private readonly System.Random variations = new();
        private HouseAudioLibrary.Cue[] cues;
        private int[] lastVariant;
        private Bed[] beds;
        private Bed breathing, pulse;
        private PlayerVitals vitals;
        private Transform listener;
        private bool backgrounded, focusLost, suspended, ready, exiting;
        private float movementEffort, movementUntil, musicTension, suspensePulse, scareDucking, nextOcclusion;
        public bool ReturningToMenu => exiting;
        private readonly RaycastHit[] occlusionHits = new RaycastHit[10];

        private sealed class Bed
        {
            public AudioSource Source;
            public AudioLowPassFilter Filter;
            public float Target, Cutoff = 22000f, Transmission = 1f;
        }

        public event Action<HouseCue> CuePlayed;
        internal string Credits => library.credits.text;
        internal static HouseAudio For(Component owner) => current && current.gameObject.scene == owner.gameObject.scene ? current : null;

        private void Awake()
        {
            current = this;
            listener = player.GetComponentInChildren<AudioListener>().transform;
            vitals = player.GetComponent<PlayerVitals>();

            int cueCount = Enum.GetValues(typeof(HouseCue)).Length;
            cues = new HouseAudioLibrary.Cue[cueCount];
            lastVariant = new int[cueCount];
            Array.Fill(lastVariant, -1);
            foreach (var cue in library.cues)
                cues[(int)cue.name] = cue;

            for (int index = 0; index < VoiceCount; index++)
            {
                voices[index] = Source("One-shot " + index, HouseAudioBus.Interactions);
                filters[index] = voices[index].gameObject.AddComponent<AudioLowPassFilter>();
                filters[index].enabled = false;
            }

            breathing = Loop("Breathing", library.breathing, HouseAudioBus.Player);
            pulse = Loop("Pulse", library.heartbeat, HouseAudioBus.Player);
            beds = new[]
            {
                Loop("Ground floor air",library.groundAir,HouseAudioBus.Ambient),
                Loop("Upstairs air",library.upperAir,HouseAudioBus.Ambient),
                Loop("Basement air",library.basementAir,HouseAudioBus.Ambient),
                Loop("Rain at west window",library.rain,HouseAudioBus.Ambient,new Vector3(-7.65f,1.68f,1.6f),7),
                Loop("Rain at upstairs windows",library.rain,HouseAudioBus.Ambient,new Vector3(-.40f,5.18f,.39f),8),
                Loop("Basement pipe drips",library.drips,HouseAudioBus.Ambient,new Vector3(-2.65f,.6f,21.0f),9),
                Loop("Energized hall fixture",library.mains,HouseAudioBus.Ambient,new Vector3(0,2.72f,10.6f),5),
                Loop("Attic timber",library.upstairsTimber,HouseAudioBus.Ambient,new Vector3(-5.6f,5.95f,6.1f),10),
                Loop("Utility metal",library.basementMetal,HouseAudioBus.Ambient,new Vector3(6.5f,-.5f,21.1f),10),
                breathing,
                pulse,
                Loop("Tension score",library.score,HouseAudioBus.Music)
            };

            player.Footstep += OnStep;
            for (int index = 0; index < gains.Length; index++)
                gains[index] = targets[index] = Mathf.Clamp01(PlayerPrefs.GetFloat(Preference((HouseAudioBus)index), 1));
        }

        private void Start()
        {
            ready = true;
            ApplyMixer();
        }

        private void OnDestroy()
        {
            if (player) player.Footstep -= OnStep;
            if (current == this) current = null;
        }

        private static string Preference(HouseAudioBus bus) => "bts.audio." + bus;
        public float GetVolume(HouseAudioBus bus) => targets[(int)bus];

        public void SetVolume(HouseAudioBus bus, float value)
        {
            float gain = float.IsNaN(value) ? 0 : Mathf.Clamp01(value);
            targets[(int)bus] = gain;
            PlayerPrefs.SetFloat(Preference(bus), gain);
        }

        public void SaveVolumes() => PlayerPrefs.Save();
        public void SetMusicTension(float tension) => musicTension = Mathf.Clamp01(tension);
        internal void SetSuspensePulse(float intensity) => suspensePulse = Mathf.Clamp01(intensity);
        internal void SetScareDucking(float strength) => scareDucking = Mathf.Clamp01(strength);

        public bool PlayHorror(HouseCue cue, Vector3 position)
        {
            if (cue < HouseCue.DistantSteps || cue > HouseCue.Chase) return false;
            return Play(cue, position, true);
        }

        internal int PlayDirectedHorror(HouseCue cue, Vector3 position, float volume)
        {
            Play(cue, position, true, volume, 1, out int token, directed: true);
            return token;
        }

        internal void MoveDirectedHorror(int token, Vector3 position)
        {
            if (token == 0) return;
            int slot = Array.IndexOf(voiceTokens, token);
            if (slot >= 0 && voices[slot]) voices[slot].transform.position = position;
        }

        internal bool IsDirectedAudible(int token)
        {
            int slot = token == 0 ? -1 : Array.IndexOf(voiceTokens, token);
            if (slot < 0) return false;
            var source = voices[slot];
            if (!source || !listener || !source.isPlaying) return false;
            float attenuation = 1 - Mathf.InverseLerp(source.minDistance, source.maxDistance,
                Vector3.Distance(source.transform.position, listener.position));
            return source.volume * attenuation * gains[(int)HouseAudioBus.Horror] *
                gains[(int)HouseAudioBus.Master] >= .16f;
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        internal string DescribeDirectedHorror(int token)
        {
            int slot = token == 0 ? -1 : Array.IndexOf(voiceTokens, token);
            return slot < 0 ? "voice unavailable" :
                $"voice={slot}, source={voices[slot].volume:F2}, occluded={filters[slot].enabled}, " +
                $"Horror={GetVolume(HouseAudioBus.Horror):P0}, Master={GetVolume(HouseAudioBus.Master):P0}";
        }
#endif

        internal void StopDirectedHorror(int token)
        {
            if (token == 0) return;
            int slot = Array.IndexOf(voiceTokens, token);
            if (slot < 0) return;
            if (voices[slot]) voices[slot].Stop();
            ending[slot] = 0;
            voiceTokens[slot] = 0;
        }

        internal static void World(Component owner, HouseCue cue, Vector3 position)
        {
            if (current && current.gameObject.scene == owner.gameObject.scene)
                current.Play(cue, position, true);
        }

        internal static void World(Component owner, HouseCue cue) => World(owner, cue, owner.transform.position);

        internal static void Local(Component owner, HouseCue cue)
        {
            if (current && current.gameObject.scene == owner.gameObject.scene)
                current.Play(cue, default, false);
        }

        private AudioSource Source(string label, HouseAudioBus bus)
        {
            var emitter = new GameObject(label);
            emitter.transform.SetParent(transform, false);
            var source = emitter.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.dopplerLevel = 0;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.minDistance = 1.15f;
            source.outputAudioMixerGroup = library.groups[(int)bus];
            return source;
        }

        private Bed Loop(string label, AudioClip clip, HouseAudioBus bus, Vector3? position = null, float range = 1)
        {
            var source = Source(label, bus);
            source.clip = clip;
            source.loop = true;
            source.volume = 0;
            source.priority = bus == HouseAudioBus.Ambient ? 185 : 145;
            source.spatialBlend = position.HasValue ? 1 : 0;
            source.maxDistance = range;
            if (position.HasValue) source.transform.position = position.Value;
            var filter = position.HasValue ? source.gameObject.AddComponent<AudioLowPassFilter>() : null;
            return new Bed { Source = source, Filter = filter };
        }

        private void OnStep(PlayerStep step)
        {
            movementUntil = Time.time + 1.2f;
            movementEffort = step.Gait == PlayerGait.Sprint ? 1f : step.Gait == PlayerGait.Crouch ? .20f : .48f;
            float gain = step.Gait == PlayerGait.Crouch ? .40f : step.Gait == PlayerGait.Sprint ? 1.24f : .83f;
            float pitch = step.Gait == PlayerGait.Crouch ? .94f : step.Gait == PlayerGait.Sprint ? 1.075f : 1f;
            Play(StepSurface(step.Position), step.Position, true, gain, pitch);
        }

        public static HouseCue StepSurface(Vector3 point)
        {
            if (point.z >= 12.3f && point.y < 1f) return HouseCue.ConcreteStep;
            if (point.y >= 3.35f)
                return point.x > -8.9f && point.x < -3.6f && point.z > 7.45f ? HouseCue.TileStep : HouseCue.WoodStep;
            return HouseCue.WoodStep;
        }

        private bool Play(HouseCue name, Vector3 position, bool positional, float volume = 1, float pitch = 1) =>
            Play(name, position, positional, volume, pitch, out _);

        private bool Play(HouseCue name, Vector3 position, bool positional, float volume, float pitch, out int token,
            bool directed = false)
        {
            token = 0;
            if (!ready || suspended || backgrounded || focusLost || exiting ||
                player.Input.IsPaused || Time.timeScale == 0f) return false;

            int cueIndex = (int)name;
            var cue = cues[cueIndex];
            if (cue.variants == null || cue.variants.Length == 0) return false;

            bool step = name <= HouseCue.ConcreteStep;
            var bus = directed ? HouseAudioBus.Horror : cue.bus;
            int priority = directed ? 65 : step ? 155 : bus == HouseAudioBus.Horror ? 120 : 75;
            double now = AudioSettings.dspTime;
            int slot = SelectVoice(now, priority);
            if (slot < 0) return false;

            int count = cue.variants.Length;
            int variant = variations.Next(count > 1 && lastVariant[cueIndex] >= 0 ? count - 1 : count);
            if (count > 1 && lastVariant[cueIndex] >= 0 && variant >= lastVariant[cueIndex]) variant++;
            lastVariant[cueIndex] = variant;

            var source = voices[slot];
            source.Stop();
            source.clip = cue.variants[variant];
            source.outputAudioMixerGroup = library.groups[(int)bus];
            source.spatialBlend = positional ? 1f : 0f;
            source.transform.position = position;
            source.priority = priorities[slot] = priority;
            source.minDistance = directed ? 3.75f : 1.15f;
            source.maxDistance = directed ? 24f : bus == HouseAudioBus.Horror ? 20f : 8f;
            source.pitch = pitch * (float)(.955 + variations.NextDouble() * .09);
            bool muffled = positional && !step && Obstructed(position);
            filters[slot].enabled = muffled;
            if (muffled) filters[slot].cutoffFrequency = directed ? 2850 : 1450;
            float transmission = muffled ? (directed ? .82f : .57f) : 1f;
            source.volume = Mathf.Clamp01(volume * cue.gain * transmission);
            ending[slot] = now + source.clip.length / source.pitch;
            token = voiceTokens[slot] = ++nextVoiceToken;
            source.Play();
            CuePlayed?.Invoke(name);
            return true;
        }

        private int SelectVoice(double now, int priority)
        {
            int candidate = -1;
            for (int index = 0; index < voices.Length; index++)
            {
                if (ending[index] <= now || !voices[index].isPlaying) return index;
                if (priorities[index] < priority) continue;
                if (candidate < 0 || priorities[index] > priorities[candidate] ||
                    (priorities[index] == priorities[candidate] && ending[index] < ending[candidate]))
                    candidate = index;
            }
            return candidate;
        }

        private bool Obstructed(Vector3 position)
        {
            Vector3 direction = position - listener.position;
            float distance = direction.magnitude;
            if (distance < .75f) return false;
            int count = Physics.RaycastNonAlloc(listener.position, direction / distance, occlusionHits,
                distance - .22f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            for (int index = 0; index < count; index++)
                if (!occlusionHits[index].collider.transform.IsChildOf(player.transform))
                    return true;
            return false;
        }

        private void LateUpdate()
        {
            Suspend(backgrounded || focusLost || player.Input.IsPaused || Time.timeScale == 0f);
            float dt = Time.unscaledDeltaTime;
            bool volumeChanged = false;
            for (int i = 0; i < gains.Length; i++)
            {
                if (Mathf.Approximately(gains[i], targets[i])) continue;
                gains[i] = Mathf.MoveTowards(gains[i], targets[i], 3f * dt);
                volumeChanged = true;
            }
            if (volumeChanged) ApplyMixer();
            if (suspended) return;

            float upper = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(1.25f, 3.3f, player.transform.position.y));
            float basement = player.transform.position.z > 12
                ? Mathf.SmoothStep(0, 1, Mathf.InverseLerp(-.15f, -2f, player.transform.position.y)) : 0;
            float ground = Mathf.Max(0, 1 - upper - basement);
            float effort = Time.time < movementUntil ? movementEffort : 0;
            float fatigue = vitals ? Mathf.InverseLerp(75f, 10f, vitals.Stamina) : 0;
            bool alive = !vitals || !vitals.IsDead;

            beds[0].Target = .28f * ground;
            beds[1].Target = .25f * upper;
            beds[2].Target = .25f * basement;
            beds[3].Target = .23f * ground;
            beds[4].Target = .20f * upper;
            beds[5].Target = .28f * basement;
            beds[6].Target = house.PowerRestored ? .13f * ground : 0;
            beds[7].Target = .19f * upper;
            beds[8].Target = .19f * basement;
            breathing.Target = alive ? .18f * effort + .42f * fatigue : 0;
            pulse.Target = alive ? Mathf.Max(.48f * fatigue, .36f * suspensePulse) : 0;
            beds[11].Target = .19f * Mathf.Max(musicTension, .22f * basement);

            bool updateOcclusion = Time.unscaledTime >= nextOcclusion;
            if (updateOcclusion) nextOcclusion = Time.unscaledTime + .24f;
            for (int i = 0; i < beds.Length; i++)
            {
                var bed = beds[i];
                if (updateOcclusion && bed.Filter && bed.Target > Silence)
                {
                    Vector3 pos = bed.Source.transform.position;
                    bool blocked = Obstructed(pos);
                    bed.Cutoff = blocked ? 1250f : 22000f;
                    bed.Transmission = blocked ? .42f : 1f;
                    if ((pos - listener.position).sqrMagnitude > bed.Source.maxDistance * bed.Source.maxDistance)
                        bed.Transmission = 0f;
                }
                if (bed.Filter && bed.Target > Silence)
                    bed.Filter.cutoffFrequency = Mathf.MoveTowards(bed.Filter.cutoffFrequency, bed.Cutoff, 65000f * dt);
                float goal = exiting ? 0 : bed.Target * bed.Transmission;
                if (i < 9) goal *= 1 - .36f * scareDucking;
                float fadeRate = bed == breathing || bed == pulse ? .8f : .30f;
                bed.Source.volume = Mathf.MoveTowards(bed.Source.volume, goal, fadeRate * dt);
                if (goal > Silence && !bed.Source.isPlaying && bed.Source.clip)
                    bed.Source.Play();
                else if (goal <= Silence && bed.Source.volume <= Silence && bed.Source.isPlaying)
                    bed.Source.Stop();
            }
        }

        private void ApplyMixer()
        {
            for (int i = 0; i < gains.Length; i++)
                library.mixer.SetFloat(VolumeParameters[i],
                    gains[i] <= .0001f ? -80f : 20f * Mathf.Log10(gains[i]));
        }

        private void Suspend(bool state)
        {
            if (!ready || state == suspended) return;
            suspended = state;
            foreach (var bed in beds)
            {
                if (state)
                {
                    bed.Source.Pause();
                    bed.Source.volume = 0;
                }
                else bed.Source.UnPause();
            }
            for (int i = 0; i < voices.Length; i++)
            {
                if (!state) continue;
                voices[i].Stop();
                ending[i] = 0;
            }
        }

        public void BeginReturnToMenu()
        {
            exiting = true;
            foreach (var voice in voices) voice.Stop();
            foreach (var bed in beds) bed.Source.Stop();
            SaveVolumes();
        }

        private void OnApplicationPause(bool paused)
        {
            backgrounded = paused;
            if (paused) SaveVolumes();
            Suspend(paused || focusLost || player.Input.IsPaused || Time.timeScale == 0f);
        }

        private void OnApplicationFocus(bool focused)
        {
#if !UNITY_EDITOR
            focusLost = !focused;
            Suspend(focusLost || backgrounded || player.Input.IsPaused || Time.timeScale == 0f);
#endif
        }
    }
}
