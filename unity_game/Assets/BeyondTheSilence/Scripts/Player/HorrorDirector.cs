using System;
using UnityEngine;

namespace BeyondTheSilence.Player
{
    [DefaultExecutionOrder(118)]
    public sealed class HorrorDirector : MonoBehaviour
    {
        [Serializable]
        private sealed class Site
        {
            public HorrorEventKind kind;
            public int floor;
            public Transform point;
            public Transform visual;
            public float direction = 1f;
            [NonSerialized] public HorrorVisual pose;
            [NonSerialized] public HingedHouseDoor door;
            [NonSerialized] public MeshRenderer fixture;
            [NonSerialized] public float readyAt;
            [NonSerialized] public bool unsafePlacement;

            public Vector3 Position
            {
                get
                {
                    if (door) return door.SoundPosition;
                    return point.position;
                }
            }
        }

        [SerializeField] private HouseObjectives house;
        [SerializeField] private PlayerController player;
        [SerializeField] private HouseAudio audioSystem;
        [SerializeField] private HouseLampLens hallLens;
        [SerializeField] private Site[] sites;
        [SerializeField] private bool reducedFlashing;
        private readonly Site[] eligible = new Site[HorrorSchedule.EventCount];
        private readonly float[] scores = new float[HorrorSchedule.EventCount];
        private readonly RaycastHit[] sightHits = new RaycastHit[12];
        private Camera view;
        private PlayerInteraction interaction;
        private PlayerVitals vitals;
        private HorrorSchedule schedule;
        private Site active;
        private Vector3 footstepsStart, footstepsEnd;
        private float elapsed, startedAt, duration, intensity, poweredAt = float.PositiveInfinity;
        private float previousLightIntensity, nextScan, enemyPresence;
        private bool previousLightEnabled, changedLens, backgrounded, chasing, footstepsAnswer, lastNaturalWasVisual;
        private bool activePreview, witnessed, doorLanded;
        private float activeEscalation, visibleSeconds, audibleSeconds, nextWitnessSample;
        private bool focusLost = false;
        private Material previousLensMaterial;
        private Material previousFixtureMaterial;
        private int cueToken, answerToken, chaseToken;

        [Flags]
        private enum Rejection
        {
            None = 0, MissingSite = 1, TooNear = 2, OutOfRange = 4, DifferentFloor = 8,
            NoPower = 16, ReducedFlashing = 32, OffCamera = 64, BehindGeometry = 128,
            DoorInUse = 256, PowerSettling = 512, RecentEvent = 1024, DoorBlocked = 2048,
            DoorClosed = 4096, UnsafePlacement = 8192
        }

        public HorrorEventKind? ActiveEvent => active?.kind;
        public DifficultyProfile Difficulty => house.Difficulty;
        public bool ReducedFlashing
        {
            get => reducedFlashing;
            set
            {
                reducedFlashing = value;
                if (value && active != null && IsLighting(active.kind)) Finish(true);
            }
        }

        public event Action<HorrorEventKind> EventStarted;
        public event Action<HorrorEventKind, bool> EventEnded;

        private void Awake()
        {
            view = player.GetComponentInChildren<Camera>();
            interaction = view.GetComponent<PlayerInteraction>();
            vitals = player.GetComponent<PlayerVitals>();
            foreach (var site in sites)
            {
                if (!site.visual || site.kind == HorrorEventKind.Silhouette) continue;
                if (IsLighting(site.kind))
                {
                    site.fixture = site.visual.GetComponent<MeshRenderer>();
                    continue;
                }
                site.door = site.visual.GetComponent<HingedHouseDoor>();
                if (!site.door) site.pose = new HorrorVisual(site.visual, transform);
            }
        }

        private void Start()
        {
            schedule = new HorrorSchedule(house.RunSeed, Difficulty);
            foreach (var site in sites)
            {
                if (site.kind != HorrorEventKind.Silhouette || !site.visual) continue;
                Vector3 feet = site.visual.position;
                site.unsafePlacement = !TryGroundSilhouette(feet, out var grounded);
                for (int corner = 0; site.unsafePlacement && corner < 8; corner++)
                {
                    var offset = Quaternion.Euler(0, 45 * corner, 0) * Vector3.forward * .45f;
                    site.unsafePlacement = !TryGroundSilhouette(feet + offset, out grounded);
                }
                if (!site.unsafePlacement)
                {
                    site.visual.position = grounded;
                    site.point.position += grounded - feet;
                }
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                if (site.unsafePlacement) Trace($"excluded silhouette site={site.point.name} feet={feet} reason=UnsafePlacement");
#endif
            }
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Trace($"initialized sites={sites.Length} firstDue={schedule.NextTime:F1}s drain={Difficulty.batteryConsumption:F2} " +
                $"batteries={Difficulty.spareBatteries} firstAid={Difficulty.firstAidKits}");
#endif
#if UNITY_ANDROID && DEVELOPMENT_BUILD && !UNITY_EDITOR
            QueueAndroidPreview();
#endif
        }

        private static bool TryGroundSilhouette(Vector3 feet, out Vector3 grounded)
        {
            grounded = feet;
            if (!Physics.Raycast(feet + Vector3.up * .23f, Vector3.down, out var floor, .44f,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) || floor.normal.y < .8f)
                return false;
            grounded.y = floor.point.y + .015f;
            return !Physics.CheckCapsule(grounded + Vector3.up * .25f, grounded + Vector3.up * 1.56f, .18f,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        }

        private void OnDisable()
        {
            Interrupt();
        }

        private void OnApplicationPause(bool paused)
        {
            backgrounded = paused;
            if (paused) Interrupt();
        }

        private void OnApplicationFocus(bool focused)
        {
#if !UNITY_EDITOR
            focusLost = !focused;
            if (!focused) Interrupt();
#endif
        }

        public void SetEnemyPresence(float presence) => enemyPresence = Mathf.Clamp01(presence);

        public void SetChaseActive(bool isChasing, Vector3 origin)
        {
            if (chasing == isChasing) return;
            chasing = isChasing;
            if (chasing)
            {
                Interrupt();
                if (CanRun()) chaseToken = audioSystem.PlayDirectedHorror(HouseCue.Chase, origin, 1);
            }
            else
            {
                audioSystem.StopDirectedHorror(chaseToken);
                chaseToken = 0;
                schedule?.Recover(elapsed);
            }
        }

        private bool CanRun() => isActiveAndEnabled && !backgrounded && !focusLost && !house.Completed &&
            !vitals.IsDead && player.isActiveAndEnabled && !player.Input.IsPaused && !player.Input.Inspecting &&
            !interaction.WorldInteractionBlocked && !interaction.InventoryOpen && !audioSystem.ReturningToMenu &&
            Time.timeScale > 0;

        private void Update()
        {
            if (!CanRun())
            {
                Interrupt();
                return;
            }
            elapsed += Time.deltaTime;
            if (house.PowerRestored && float.IsPositiveInfinity(poweredAt)) poweredAt = elapsed;
            int floor = Floor(player.transform.position.y);
            float escalation = Mathf.Clamp01(
                (house.FuseInstalled ? .12f : 0) + (house.PowerRestored ? .22f : 0) +
                (interaction.Inventory.Contains(HouseObjectives.DiaryId) ? .21f : 0) +
                (house.DrawerUnlocked ? .09f : 0) + (house.HasPage ? .09f : 0) +
                Mathf.Min(.27f, elapsed / 760f));
            float approach = Mathf.InverseLerp(7, 0, schedule.NextTime - elapsed);
            audioSystem.SetMusicTension(chasing ? 1 : Mathf.Max(enemyPresence * .65f,
                escalation * .33f + (floor < 0 ? .27f : 0) + (active != null ? .41f : .15f * approach)));
            audioSystem.SetSuspensePulse(chasing ? 1 : Mathf.Max(enemyPresence * .65f,
                active != null ? .68f * intensity : .12f * approach));
            audioSystem.SetScareDucking(active != null ? .75f : 0);
            if (chasing) return;
            if (house.ExitUnlocked)
            {
                Finish(true);
                return;
            }

            if (active != null)
            {
                bool approachingProp = !active.door && IsVisible(active.kind) && active.floor == floor &&
                    (active.Position - view.transform.position).sqrMagnitude < 2.25f;
                if (active.door && (active.door.ScareMotion == HingedHouseDoor.ScareResult.Blocked ||
                    !active.door.isActiveAndEnabled) || approachingProp)
                    Finish(true, approachingProp ? "player approached visual" : "door sweep blocked or player took control");
                else
                {
                    if (active.door && !doorLanded && active.door.ScareMotion == HingedHouseDoor.ScareResult.Arrived)
                    {
                        doorLanded = true;
                        if (active.kind == HorrorEventKind.DoorSlam)
                            answerToken = audioSystem.PlayDirectedHorror(HouseCue.Slam, active.Position, 1.78f * intensity);
                    }
                    ApplyPose(Mathf.Clamp01((elapsed - startedAt) / duration));
                    ObserveEffect(floor);
                    if (elapsed - startedAt >= duration)
                        Finish(!witnessed || (active.door && !doorLanded),
                            active.door && !doorLanded ? "door did not arrive" : "no meaningful sight or playback exposure");
                }
                return;
            }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (pendingPreview.HasValue && TryRunQueuedPreview(floor)) return;
            if (!AutomaticScares) return;
#endif
            if (elapsed < schedule.NextTime || elapsed < nextScan)
                return;
            nextScan = elapsed + .6f;
            int mask = FindEligible(floor, out var rejection);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            lastRejection = rejection;
#endif
            bool seekVisual = !lastNaturalWasVisual;
            int ready = schedule.ReadyEvents(elapsed, mask);
            if (seekVisual && ready != 0 && (ready & HorrorSchedule.VisibleEvents) == 0 && elapsed < schedule.NextTime + 1.75f)
                return;
            while (schedule.TrySelect(elapsed, mask, escalation, floor < 0, out var kind, seekVisual))
            {
                if (ScheduleEvent(eligible[(int)kind], escalation, false)) return;
                mask = FindEligible(floor, out var retryReasons);
                rejection |= retryReasons | Rejection.DoorBlocked;
            }
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            {
                lastRejection = mask != 0 ? rejection | Rejection.RecentEvent : rejection;
                scansWithoutEvent++;
                if (elapsed >= nextRejectLog)
                {
                    nextRejectLog = elapsed + 12;
                    Trace($"deferred floor={floor} eligible=0x{mask:X} reason={lastRejection}");
                }
            }
#endif
        }

        private int FindEligible(int floor, out Rejection rejected)
        {
            Array.Clear(eligible, 0, eligible.Length);
            rejected = Rejection.None;
            int mask = 0;
            foreach (var site in sites)
            {
                var reason = GetRejection(site, floor);
                if (elapsed < site.readyAt) reason |= Rejection.RecentEvent;
                rejected |= reason;
                if (reason != Rejection.None) continue;
                int index = (int)site.kind;
                float distance = Vector3.Distance(view.transform.position, site.Position);
                float preferredDistance = IsVisible(site.kind) ? 4.5f : (site.kind == HorrorEventKind.Whisper ? 3.5f : 6);
                float score = -Mathf.Abs(distance - preferredDistance);
                if (site.floor == floor) score += 3;
                if (site.kind == HorrorEventKind.DistantFootsteps &&
                    Vector3.Dot(view.transform.forward, site.Position - view.transform.position) < 0) score += 2;
                score += Mathf.Sin(site.Position.x * 2.9f + site.Position.z * 1.7f + elapsed * .31f) * 1.4f;
                if (eligible[index] != null && scores[index] >= score) continue;
                eligible[index] = site;
                scores[index] = score;
                mask |= 1 << index;
            }
            return mask;
        }

        private Rejection GetRejection(Site site, int floor, bool manual = false)
        {
            if (!site.point) return Rejection.MissingSite;
            if (site.unsafePlacement) return Rejection.UnsafePlacement;
            var displacement = site.Position - view.transform.position;
            float distance = displacement.magnitude;
            if (distance <= (IsVisible(site.kind) ? 2.15f : 1.35f)) return Rejection.TooNear;
            if (IsLighting(site.kind))
            {
                if (reducedFlashing) return Rejection.ReducedFlashing;
                if (!house.PowerRestored || !house.PoweredLight.enabled) return Rejection.NoPower;
                if (!manual && elapsed - poweredAt < 5) return Rejection.PowerSettling;
                if (floor != site.floor) return Rejection.DifferentFloor;
                if (distance > 10.75f) return Rejection.OutOfRange;
                return SightRejection(displacement, distance, site.point, checkFrame: site.fixture);
            }
            if (IsVisible(site.kind))
            {
                if (floor != site.floor) return Rejection.DifferentFloor;
                if (distance > 10.75f) return Rejection.OutOfRange;
                if (site.door && !site.door.CanScareStart(site.kind == HorrorEventKind.DoorMovement))
                    return site.kind == HorrorEventKind.DoorSlam && site.door.IsClosed ? Rejection.DoorClosed : Rejection.DoorInUse;
                if (!site.door && (site.kind == HorrorEventKind.Silhouette ? !site.visual : site.pose?.Available != true))
                    return Rejection.MissingSite;
                return SightRejection(displacement, distance, site.visual,
                    checkFrame: site.kind != HorrorEventKind.DoorSlam || distance > 5.5f);
            }
            if (site.kind == HorrorEventKind.MetalDisturbance)
            {
                if (floor > 0) return Rejection.DifferentFloor;
                return distance <= (floor < 0 ? 13 : 9) ? Rejection.None : Rejection.OutOfRange;
            }
            if (site.kind == HorrorEventKind.Whisper)
            {
                if (!manual && floor != site.floor) return Rejection.DifferentFloor;
                return distance <= (manual ? 14 : 9) ? Rejection.None : Rejection.OutOfRange;
            }
            if (Mathf.Abs(floor - site.floor) > 1) return Rejection.DifferentFloor;
            return distance <= (site.floor == floor ? 12.5f : 7.5f) ? Rejection.None : Rejection.OutOfRange;
        }

        private Rejection SightRejection(Vector3 displacement, float distance, Transform target, bool checkFrame)
        {
            var direction = displacement / distance;
            if (checkFrame)
            {
                Vector3 viewport = view.WorldToViewportPoint(view.transform.position + displacement);
                if (viewport.z <= 0 || viewport.x < .025f || viewport.x > .975f || viewport.y < .025f || viewport.y > .975f)
                    return Rejection.OffCamera;
            }
            int count = Physics.RaycastNonAlloc(view.transform.position, direction, sightHits, distance - .10f,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            if (count == sightHits.Length) return Rejection.BehindGeometry;
            for (int i = 0; i < count; i++)
            {
                var hit = sightHits[i].collider.transform;
                if (!hit.IsChildOf(player.transform) && !hit.IsChildOf(target)) return Rejection.BehindGeometry;
            }
            return Rejection.None;
        }

        private bool ScheduleEvent(Site site, float escalation, bool manual, bool alreadyScheduled = false)
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (!alreadyScheduled) scheduled++;
#endif
            if (site.door && !site.door.TryScareMove(site.kind == HorrorEventKind.DoorMovement))
            {
                site.readyAt = elapsed + 3.5f;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                rejectedStarts++;
                var reason = site.kind == HorrorEventKind.DoorSlam && site.door.IsClosed ? Rejection.DoorClosed : Rejection.DoorBlocked;
                Trace($"rejected {site.kind} site={site.point.name} floor={site.floor} reason={reason}");
#endif
                return false;
            }
            audioSystem.StopDirectedHorror(cueToken);
            audioSystem.StopDirectedHorror(answerToken);
            cueToken = 0;
            answerToken = 0;
            active = site;
            activePreview = manual;
            activeEscalation = escalation;
            witnessed = doorLanded = false;
            visibleSeconds = audibleSeconds = 0;
            nextWitnessSample = elapsed;
            startedAt = elapsed;
            intensity = Mathf.Clamp(Difficulty.eventIntensity * Mathf.Lerp(.94f, 1.10f, escalation), .4f, 1.58f);
            (HouseCue cue, float seconds) = site.kind switch
            {
                HorrorEventKind.DoorSlam => (HouseCue.FloorCreak, 1.16f),
                HorrorEventKind.DoorMovement => (HouseCue.DoorOpen, 2.85f),
                HorrorEventKind.Knock => (HouseCue.Knock, 2.8f),
                HorrorEventKind.DistantFootsteps => (HouseCue.DistantSteps, 4.6f),
                HorrorEventKind.Whisper => (HouseCue.Whisper, 3.2f),
                HorrorEventKind.Flicker => (HouseCue.Breaker, 1.75f),
                HorrorEventKind.Blackout => (HouseCue.Breaker, 3.6f),
                HorrorEventKind.MovingDecoration => (HouseCue.FloorCreak, 2.25f),
                HorrorEventKind.MetalDisturbance => (HouseCue.MetalScrape, 3.6f),
                _ => (HouseCue.Presence, 1.95f)
            };
            duration = seconds * Mathf.Clamp(intensity, .8f, 1.2f);
            if (site.fixture)
                previousFixtureMaterial = site.fixture.sharedMaterial;
            else if (IsLighting(site.kind))
            {
                var light = house.PoweredLight;
                previousLightEnabled = light.enabled;
                previousLightIntensity = light.intensity;
                changedLens = hallLens && site.kind == HorrorEventKind.Blackout;
                if (changedLens) previousLensMaterial = hallLens.Material;
            }
            site.pose?.Begin();
            if (site.kind == HorrorEventKind.Silhouette) site.visual.gameObject.SetActive(true);
            if (site.kind == HorrorEventKind.DistantFootsteps) PrepareFootsteps(site.Position);
            ApplyPose(0);
            float gain = site.kind == HorrorEventKind.DoorSlam ? .96f : 1.65f;
            cueToken = audioSystem.PlayDirectedHorror(cue, site.Position, gain * intensity);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            triggered++;
            mostRecent = site.kind;
            Trace($"triggered {site.kind} source={(manual ? "preview" : "route")} site={site.point.name} " +
                $"floor={site.floor} distance={Vector3.Distance(view.transform.position, site.Position):F1}m " +
                $"intensity={intensity:F2} {audioSystem.DescribeDirectedHorror(cueToken)}");
#endif
            EventStarted?.Invoke(site.kind);
            return true;
        }

        private void ObserveEffect(int floor)
        {
            if (witnessed || elapsed < nextWitnessSample) return;
            nextWitnessSample = elapsed + .20f;
            if (IsVisible(active.kind) || IsLighting(active.kind))
            {
                var displacement = active.Position - view.transform.position;
                float distance = displacement.magnitude;
                bool light = IsLighting(active.kind);
                if (active.floor == floor && distance > 1.35f && distance < 11.5f &&
                    SightRejection(displacement, distance, active.visual ? active.visual : active.point, !light || active.fixture) == Rejection.None)
                    visibleSeconds += .20f;
            }
            int primary = active.kind == HorrorEventKind.DoorSlam ? answerToken : cueToken;
            if (audioSystem.IsDirectedAudible(primary) || audioSystem.IsDirectedAudible(answerToken)) audibleSeconds += .20f;
            bool requiresSight = active.kind is HorrorEventKind.MovingDecoration or HorrorEventKind.Silhouette
                || IsLighting(active.kind);
            witnessed = visibleSeconds >= .40f || (!requiresSight && audibleSeconds >= .40f);
        }

        private void ApplyPose(float t)
        {
            switch (active.kind)
            {
                case HorrorEventKind.MovingDecoration:
                    float rock = Mathf.Sin(Mathf.PI * t);
                    active.pose.Pose(22 * intensity * rock, active.visual.right * (.105f * rock));
                    break;
                case HorrorEventKind.DistantFootsteps:
                    audioSystem.MoveDirectedHorror(cueToken, Vector3.Lerp(footstepsStart, footstepsEnd, t));
                    if (t >= .48f && !footstepsAnswer)
                    {
                        footstepsAnswer = true;
                        answerToken = audioSystem.PlayDirectedHorror(HouseCue.DistantSteps, footstepsEnd, 1.8f * intensity);
                    }
                    break;
                case HorrorEventKind.Flicker:
                    if (active.fixture)
                    {
                        var material = t > .18f && t < .68f ? hallLens.LitMaterial : previousFixtureMaterial;
                        if (active.fixture.sharedMaterial != material) active.fixture.sharedMaterial = material;
                        break;
                    }
                    house.PoweredLight.intensity = previousLightIntensity *
                        (1 - Mathf.Clamp(.86f * intensity, .52f, .93f)
                            * Mathf.SmoothStep(0, 1, Mathf.Min(t * 4, (1 - t) * 3.3f)));
                    break;
                case HorrorEventKind.Blackout:
                    float fade = Mathf.SmoothStep(0, 1, Mathf.Min(t * 6, (1 - t) * 6));
                    house.PoweredLight.intensity = previousLightIntensity * (1 - fade);
                    if (changedLens)
                    {
                        if (fade >= .98f) hallLens.SetLit(false);
                        else hallLens.Material = previousLensMaterial;
                    }
                    break;
            }
        }

        private void PrepareFootsteps(Vector3 start)
        {
            footstepsAnswer = false;
            footstepsStart = start;
            var toward = view.transform.position - start;
            toward.y = 0;
            float travel = Mathf.Clamp(toward.magnitude - 2.2f, 0, 2.65f);
            var direction = toward.normalized;
            if (travel > 0 && Physics.Raycast(start + Vector3.up * .17f, direction, out var hit, travel,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                travel = Mathf.Max(0, hit.distance - .2f);
            footstepsEnd = start + direction * travel;
        }

        private void Finish(bool cancelled, string reason = "interrupted")
        {
            if (active == null) return;
            var site = active;
            active = null;
            if (!activePreview && witnessed && (!site.door || doorLanded))
            {
                schedule.Complete(site.kind, startedAt, activeEscalation);
                lastNaturalWasVisual = (HorrorSchedule.VisibleEvents & (1 << (int)site.kind)) != 0;
                site.readyAt = elapsed + Mathf.Max(28, Difficulty.maximumCooldown * 1.3f);
            }
            if (cancelled)
            {
                site.readyAt = Mathf.Max(site.readyAt, elapsed + 8f);
                if (site.door) site.door.CancelScareMove();
                if (audioSystem)
                {
                    audioSystem.StopDirectedHorror(cueToken);
                    audioSystem.StopDirectedHorror(answerToken);
                }
                cueToken = 0;
                answerToken = 0;
                schedule?.Recover(elapsed);
            }
            site.pose?.Restore();
            if (site.kind == HorrorEventKind.Silhouette && site.visual) site.visual.gameObject.SetActive(false);
            if (site.fixture)
                site.fixture.sharedMaterial = previousFixtureMaterial;
            else if (IsLighting(site.kind) && house && house.PoweredLight)
            {
                house.PoweredLight.intensity = previousLightIntensity;
                house.PoweredLight.enabled = previousLightEnabled && house.PowerRestored;
                if (changedLens && hallLens) hallLens.Material = previousLensMaterial;
                changedLens = false;
            }
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (cancelled) cancelledCount++;
            else completed++;
            Trace($"{(cancelled ? "cancelled" : "completed")} {site.kind} site={site.point.name} floor={site.floor} " +
                $"source={(activePreview ? "preview" : "route")} witnessed={witnessed} " +
                $"duration={elapsed - startedAt:F1}s nextDue={schedule.NextTime:F1}s {(cancelled ? reason : "finished")}");
#endif
            EventEnded?.Invoke(site.kind, cancelled);
        }

        private void Interrupt()
        {
            Finish(true);
            if (!audioSystem) return;
            audioSystem.StopDirectedHorror(cueToken);
            audioSystem.StopDirectedHorror(answerToken);
            cueToken = 0;
            answerToken = 0;
            audioSystem.StopDirectedHorror(chaseToken);
            chaseToken = 0;
            audioSystem.SetMusicTension(0);
            audioSystem.SetSuspensePulse(0);
            audioSystem.SetScareDucking(0);
        }

        private static int Floor(float y) => y < -1 ? -1 : y > 2.8f ? 1 : 0;
        private static bool IsLighting(HorrorEventKind kind) => kind is HorrorEventKind.Flicker or HorrorEventKind.Blackout;
        private static bool IsVisible(HorrorEventKind kind) => kind is HorrorEventKind.DoorSlam or
            HorrorEventKind.DoorMovement or HorrorEventKind.MovingDecoration or HorrorEventKind.Silhouette;

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private int scheduled, triggered, completed, cancelledCount, scansWithoutEvent, rejectedStarts;
        private float nextRejectLog, previewDeadline, nextPreviewScan;
        private HorrorEventKind? mostRecent, pendingPreview;
        private Rejection lastRejection;
        private string previewStatus = "No cue queued.";
        public bool AutomaticScares { get; set; } = true;

        internal string GetDiagnostics()
        {
            string state = schedule == null ? "Initializing" :
                active != null ? "Playing " + active.kind : house.ExitUnlocked ? "Escape open" : "Ready";
            float cooldown = schedule == null ? 0 : Mathf.Max(0, schedule.NextTime - elapsed);
            return $"Director {state}   |   Cooldown {cooldown:F1}s\n" +
                $"Scheduled {scheduled}   Triggered {triggered}   Completed {completed}   Cancelled {cancelledCount}\n" +
                $"Last {mostRecent?.ToString() ?? "none"}   |   Rejected {rejectedStarts}   |   No eligible draw {scansWithoutEvent}\n" +
                $"Last rejected sites: {lastRejection}\n" +
                $"Flashlight {interaction.Flashlight.BatteryConsumption:F2}×   Batteries {Difficulty.spareBatteries}   First aid {Difficulty.firstAidKits}\n" +
                $"Horror {audioSystem.GetVolume(HouseAudioBus.Horror):P0}   Master {audioSystem.GetVolume(HouseAudioBus.Master):P0}\n" +
                previewStatus;
        }

        internal void QueuePreview(HorrorEventKind kind)
        {
            scheduled++;
            pendingPreview = kind;
            nextPreviewScan = elapsed + 1.65f;
            previewDeadline = nextPreviewScan + 11;
            previewStatus = $"Queued {kind}. Tap Resume to test.";
            Trace($"queued preview {kind}");
        }

        private bool TryRunQueuedPreview(int floor)
        {
            if (elapsed < nextPreviewScan) return true;
            nextPreviewScan = elapsed + .33f;
            var kind = pendingPreview.Value;
            Site match = FindPreview(kind, floor, true, out var rejection);
            if (match == null && elapsed < previewDeadline)
            {
                previewStatus = $"Waiting for {kind}: {rejection}.";
                return true;
            }
            pendingPreview = null;
            if (match == null)
            {
                previewStatus = $"Could not stage {kind}: {rejection}.";
                Trace($"preview rejected {kind} floor={floor} reason={rejection}");
                return false;
            }
            previewStatus = $"Preview played: {kind} at {match.point.name}.";
            if (!ScheduleEvent(match, 1, true, alreadyScheduled: true))
                previewStatus = $"Could not move {match.point.name}: door sweep occupied.";
            return true;
        }

        private Site FindPreview(HorrorEventKind kind, int floor, bool requireView, out Rejection rejection)
        {
            rejection = Rejection.None;
            Site closest = null;
            float minDistance = float.PositiveInfinity;
            foreach (var site in sites)
            {
                if (site.kind != kind || !site.point) continue;
                if (!requireView)
                {
                    if (!site.door || site.door.CanScareStart(kind == HorrorEventKind.DoorMovement)) return site;
                    continue;
                }
                var reason = GetRejection(site, floor, manual: true);
                rejection |= reason;
                if (reason != Rejection.None) continue;
                float distance = (view.transform.position - site.Position).sqrMagnitude;
                if (distance >= minDistance) continue;
                closest = site;
                minDistance = distance;
            }
            return closest;
        }

        public bool Preview(HorrorEventKind kind, bool requireView = true)
        {
            if (active != null || chasing || !CanRun() ||
                IsLighting(kind) && (reducedFlashing || !house.PowerRestored || !house.PoweredLight.enabled))
                return false;
            Site candidate = FindPreview(kind, Floor(player.transform.position.y), requireView, out _);
            if (candidate == null) return false;
            return ScheduleEvent(candidate, 1, true);
        }

        public bool PreviewRoomDoor(HingedHouseDoor door, bool open)
        {
            if (active != null || !CanRun()) return false;
            var kind = open ? HorrorEventKind.DoorMovement : HorrorEventKind.DoorSlam;
            foreach (var site in sites)
                if (site.kind == kind && site.door == door) return ScheduleEvent(site, 1, true);
            return false;
        }

        public bool PreviewAt(HorrorEventKind kind, string label, bool requireView = true)
        {
            if (active != null || !CanRun() ||
                IsLighting(kind) && (reducedFlashing || !house.PowerRestored || !house.PoweredLight.enabled))
                return false;
            foreach (var site in sites)
                if (site.kind == kind && site.point.name == label &&
                    (!requireView || GetRejection(site, Floor(player.transform.position.y), true) == Rejection.None))
                    return ScheduleEvent(site, 1, true);
            return false;
        }

        private void Trace(string detail)
        {
            if (house)
                Debug.Log($"[BTS] Horror seed={house.RunSeed} profile={Difficulty.Difficulty} t={elapsed:F1}s {detail}");
        }
#endif

#if UNITY_ANDROID && DEVELOPMENT_BUILD && !UNITY_EDITOR
        private void QueueAndroidPreview()
        {
            const string key = "bts.horror.preview";
            using var unity = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            using var activity = unity.GetStatic<AndroidJavaObject>("currentActivity");
            using var intent = activity?.Call<AndroidJavaObject>("getIntent");
            if (intent == null) return;
            string request = intent.Call<string>("getStringExtra", key);
            if (Enum.TryParse(request, true, out HorrorEventKind kind) && Enum.IsDefined(typeof(HorrorEventKind), kind))
            {
                intent.Call("removeExtra", key);
                QueuePreview(kind);
            }
        }
#endif
    }
}
