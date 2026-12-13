using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace OopsieClocksie
{
    public enum RunState { Title, Intro, Running, Dead, Paused, Won, Teleporting, Outro, EndingTransition }
    public enum SoundCue { Jump, Death, Checkpoint, Warning, Smash, Win, Soul, Step }

    [DefaultExecutionOrder(-100)]
    public sealed class ClocksieGame : MonoBehaviour
    {
        public ClocklingController player;
        public Camera worldCamera;
        public Transform god;
        public SpriteRenderer alarm;
        public Sprite brokenClock;
        public Texture2D font;
        public RunState State { get; private set; } = RunState.Title;
        public int Deaths { get; private set; }
        public int ChapterDeaths { get; private set; }
        public OutroSequence Ending { get; private set; }
        public WorldSign[] Signs { get; private set; }
        public int Chronons { get; private set; }
        public const int CoinPoints = 100;
        public int ClearBonus { get; private set; }
        public int Score => Chronons * CoinPoints + ClearBonus;
        public int BestScore => ChapterBestScore(LevelNumber);
        public float CoinFeedbackAge { get; private set; } = -1;
        public Vector2 CoinFeedbackPosition { get; private set; }
        public static int ChapterBestScore(int number) => PlayerPrefs.GetInt("Clocksie.BestScore." + number, 0);
        public static int ChapterBestCoins(int number) => PlayerPrefs.GetInt("Clocksie.BestCoins." + number, 0);
        public static int SavedScore { get { int total = 0; for (int i = 1; i <= ClockChapter.Count; i++) total += ChapterBestScore(i); return total; } }
        public static int SavedCoins { get { int total = 0; for (int i = 1; i <= ClockChapter.Count; i++) total += ChapterBestCoins(i); return total; } }
        public bool BorrowedTime { get; private set; }
        public float RewindAge { get; private set; } = -1;
        public Vector2 RewindOrigin { get; private set; }
        public Vector2 RewindTarget { get; private set; }
        public Color PlayerTint => invulnerability>0 ? Color.Lerp(Color.white,PixelArt.Mint,Mathf.PingPong(Time.unscaledTime*12,1)) : player.ClockMode != JumpClock.None ? player.ClockTint : BorrowedTime ? Color.Lerp(Color.white,PixelArt.Mint,.25f) : Color.white;
        public int CheckpointIndex { get; private set; }
        public float AttemptTime { get; private set; }
        public string DeathReason { get; private set; } = "";
        public float RetryCharge { get; private set; }
        float retrySpark;
        bool retryLatched;
        public bool Muted { get; private set; }
        public bool ReducedMotion { get; private set; }
        public float BgmVolume { get; private set; } = .5f;
        public float SfxVolume { get; private set; } = .8f;
        public RenderTexture View { get; private set; }
        public OpeningSequence Opening { get; private set; }
        public float StateTime { get; private set; }
        public float Flash { get; private set; }
        public Color FlashColor { get; private set; }
        public float ImpactElapsed { get; private set; } = -1;
        public Vector3 ImpactPosition { get; private set; }
        public float RespawnDuration { get; private set; } = 1.6f;
        public float RebirthAge { get; private set; } = -1;
        public Vector2 RespawnPoint => spawn;
        public SpriteRenderer Soul { get; private set; }
        public int LevelNumber => chapter != null ? chapter.number : 1;
        public float FinishX => chapter != null ? chapter.finishX : 121;
        public float Progress => Mathf.Clamp01((player.transform.position.x - 3) / (FinishX - 3));
        Vector2 spawn = new Vector2(3, 1);
        ClockChapter chapter;
        static int pendingEntry;
        ClockworkEnemy[] enemies;
        SpikeTrap[] traps;
        DeceptiveTrap[] sceneryTraps;
        ChronoBlock[] rewardBlocks;
        TimeParadox[] paradoxes;
        TemporalTile[] agingTiles;
        ScriptedEncounter[] encounters;
        GodAttackWave[] godWaves;
        WorldCoin[] worldCoins;
        GagTrap[] gags;
        LadderZone[] ladders;
        GagChamber[] chambers;
        float invulnerability;
        float shake;
        AudioSource sound;
        GameMusic music;
        WorldAtmosphere atmosphere;
        readonly Dictionary<SoundCue, AudioClip> sounds = new Dictionary<SoundCue, AudioClip>();
        Sprite fleckSprite;
        Sprite[] bodyFragments;
        readonly List<Texture2D> generatedTextures = new List<Texture2D>();
        Vector3 deathOrigin;
        bool soulLaunched, haloStarted;
        float soulTrail;
        sealed class Fleck { public Transform transform; public SpriteRenderer renderer; public Vector2 velocity; public float life, spin; }
        readonly List<Fleck> flecks = new List<Fleck>();

        void Awake()
        {
            Time.timeScale = 1;
            Application.targetFrameRate = Application.platform == RuntimePlatform.WebGLPlayer ? -1 : 60;
            Deaths = PlayerPrefs.GetInt("Clocksie.CampaignDeaths", 0);
            chapter = GetComponent<ClockChapter>();
            enemies = FindObjectsByType<ClockworkEnemy>(FindObjectsSortMode.None);
            traps = FindObjectsByType<SpikeTrap>(FindObjectsSortMode.None);
            sceneryTraps = FindObjectsByType<DeceptiveTrap>(FindObjectsSortMode.None);
            rewardBlocks = FindObjectsByType<ChronoBlock>(FindObjectsSortMode.None);
            paradoxes = FindObjectsByType<TimeParadox>(FindObjectsSortMode.None);
            agingTiles = FindObjectsByType<TemporalTile>(FindObjectsSortMode.None);
            encounters = FindObjectsByType<ScriptedEncounter>(FindObjectsSortMode.None);
            godWaves = FindObjectsByType<GodAttackWave>(FindObjectsSortMode.None);
            worldCoins = FindObjectsByType<WorldCoin>(FindObjectsSortMode.None);
            gags = FindObjectsByType<GagTrap>(FindObjectsSortMode.None);
            Signs = FindObjectsByType<WorldSign>(FindObjectsSortMode.None);
            ladders = FindObjectsByType<LadderZone>(FindObjectsSortMode.None);
            chambers = FindObjectsByType<GagChamber>(FindObjectsSortMode.None);
            Muted = PlayerPrefs.GetInt("Clocksie.Muted", 0) == 1;
            ReducedMotion = PlayerPrefs.GetInt("Clocksie.ReducedMotion", 0) == 1;
            BgmVolume = Mathf.Clamp01(PlayerPrefs.GetFloat("Clocksie.BgmVolume", .5f));
            SfxVolume = Mathf.Clamp01(PlayerPrefs.GetFloat("Clocksie.SfxVolume", .8f));
            View = new RenderTexture(640, 360, 24) { filterMode = FilterMode.Point, antiAliasing = 1, name = "640x360 Pixel View" };
            worldCamera.targetTexture = View; worldCamera.aspect = 16f / 9;
            if (god != null) god.gameObject.SetActive(false);
            if (alarm != null) alarm.gameObject.SetActive(false);
            sound = gameObject.AddComponent<AudioSource>(); sound.volume = .22f;
            foreach (SoundCue cue in System.Enum.GetValues(typeof(SoundCue))) sounds[cue] = MakeSound(cue);
            fleckSprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 1, 1), Vector2.one * .5f, 16);
            for (int i = 0; i < 48; i++)
            {
                var go = new GameObject("Pixel fleck"); go.transform.SetParent(transform); var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = fleckSprite; sr.sharedMaterial = player.GetComponent<SpriteRenderer>().sharedMaterial; sr.sortingOrder = 20; sr.enabled = false; flecks.Add(new Fleck { transform = go.transform, renderer = sr });
            }
            CreateDeathArt();
            music = new GameMusic(gameObject); atmosphere = new WorldAtmosphere();
            Opening = GetComponent<OpeningSequence>();
            if (Opening == null) Opening = gameObject.AddComponent<OpeningSequence>();
            Ending = GetComponent<OutroSequence>();
            if (Ending == null) Ending = gameObject.AddComponent<OutroSequence>();
        }
        void Start()
        {
            player.ResetAt(spawn); worldCamera.transform.position = new Vector3(16, 6.5f, -10);
            int entry = pendingEntry; pendingEntry = 0;
            if (entry == 1) Opening.BeginIntro();
            else if (entry == 2 || LevelNumber > 1) Opening.ArriveInLevel();
        }
        void Update()
        {
            StateTime += Time.unscaledDeltaTime;
            if (CoinFeedbackAge >= 0 && State == RunState.Running) { CoinFeedbackAge += Time.deltaTime; if (CoinFeedbackAge > .8f) CoinFeedbackAge = -1; }
            if(State==RunState.Running)invulnerability=Mathf.Max(0,invulnerability-Time.deltaTime);
            if(RewindAge>=0){RewindAge+=Time.deltaTime;if(RewindAge>.45f)RewindAge=-1;}
            sound.volume = .22f * SfxVolume; music.Tick(this); atmosphere.Tick(Time.unscaledTime);
            if (RebirthAge >= 0) { RebirthAge += Time.unscaledDeltaTime; if (RebirthAge > .7f) RebirthAge = -1; }
            Flash = Mathf.Max(0, Flash - Time.unscaledDeltaTime * 2.5f);
            if (ImpactElapsed >= 0) { ImpactElapsed += Time.unscaledDeltaTime; if (ImpactElapsed > .13f) ImpactElapsed = -1; }
            var k = Keyboard.current; var pad = Gamepad.current;
            bool accept = (k != null && (k.enterKey.wasPressedThisFrame || k.spaceKey.wasPressedThisFrame)) || (pad != null && pad.buttonSouth.wasPressedThisFrame);
            bool pause = (k != null && k.escapeKey.wasPressedThisFrame) || (pad != null && pad.startButton.wasPressedThisFrame);
            if (k != null && k.mKey.wasPressedThisFrame) ToggleMute();
            if (State == RunState.Won && accept) Opening.ReturnToMenu();
            else if ((State == RunState.Running || State == RunState.Paused) && pause && Opening.Page == MenuPage.Main) TogglePause();
            if (k == null || !k.rKey.isPressed) retryLatched = false;
            if (State == RunState.Running && k != null && k.rKey.isPressed && !retryLatched)
            {
                if (RetryCharge == 0) PlaySound(SoundCue.Warning);
                RetryCharge += Time.unscaledDeltaTime; retrySpark += Time.unscaledDeltaTime;
                if (retrySpark >= .09f) { retrySpark = 0; Burst(player.Body.position, PixelArt.Red, 2); }
                if (RetryCharge >= 1)
                {
                    retryLatched = true;
                    Burst(player.Body.position, PixelArt.Red, 30);
                    Die("RETRY");
                }
            }
            else { RetryCharge = 0; retrySpark = 0; }
            if (State == RunState.Dead)
            {
                AnimateSoul();
                if (StateTime >= RespawnDuration || (StateTime > .4f && k != null && k.rKey.wasPressedThisFrame)) Retry();
            }
            if (State == RunState.EndingTransition && StateTime >= .65f)
            {
                player.GetComponent<SpriteRenderer>().enabled = false;
                if (god != null) god.gameObject.SetActive(false);
                Ending.Begin(Deaths); SetState(RunState.Outro);
            }
            if (State == RunState.Running) AttemptTime += Time.deltaTime;
            if (State == RunState.Teleporting)
            {
                if (StateTime > .35f) player.GetComponent<SpriteRenderer>().enabled = false;
                if (StateTime > 1.35f) { LoadChapter(LevelNumber + 1, true); return; }
            }
            foreach (var f in flecks)
            {
                if (f.life <= 0) continue;
                f.life -= Time.deltaTime; f.velocity += Vector2.down * (12 * Time.deltaTime);
                f.transform.position += (Vector3)(f.velocity * Time.deltaTime); f.renderer.enabled = f.life > 0;
                if (f.spin != 0) f.transform.Rotate(0, 0, f.spin * Time.deltaTime);
            }
        }
        void LateUpdate()
        {
            float targetX = State == RunState.Title || State == RunState.Intro ? 16 : Mathf.Clamp(player.transform.position.x + 8, 16, FinishX - 9);
            var chamber = ChamberAt(player.Body.position);
            if (State == RunState.Running && chamber != null) targetX = Mathf.Clamp(player.Body.position.x + 8, chamber.area.xMin + 20, chamber.area.xMax - 20);
            if (State == RunState.Dead) targetX = Mathf.Clamp(Soul.enabled ? Soul.transform.position.x : deathOrigin.x, 7, FinishX + 1);
            float x = Mathf.Lerp(worldCamera.transform.position.x, targetX, 1 - Mathf.Exp(-7 * Time.unscaledDeltaTime));
            shake = Mathf.Max(0, shake - Time.unscaledDeltaTime);
            Vector2 jitter = ReducedMotion ? Vector2.zero : new Vector2(Mathf.Sin(StateTime * 87), Mathf.Cos(StateTime * 71)) * shake * .18f;
            float focusY = State == RunState.Dead ? Mathf.Clamp((Soul.enabled ? Soul.transform.position.y : deathOrigin.y) + 1.2f, 3.2f, 8) : 6.5f;
            if (State == RunState.Running && chamber != null) focusY = Mathf.Clamp(player.Body.position.y + 4, chamber.floor + 6.5f, -1);
            if (State == RunState.Dead && deathOrigin.y < -3) focusY = Mathf.Clamp((Soul.enabled ? Soul.transform.position.y : deathOrigin.y) + 1.2f, -22, 8);
            float y = Mathf.Lerp(worldCamera.transform.position.y, focusY, 1 - Mathf.Exp(-7 * Time.unscaledDeltaTime));
            worldCamera.orthographicSize = Mathf.Lerp(worldCamera.orthographicSize, State == RunState.Dead ? 7.6f : 11.25f, 1 - Mathf.Exp(-9 * Time.unscaledDeltaTime));
            worldCamera.transform.position = new Vector3(Mathf.Round((x + jitter.x) * 16) / 16, Mathf.Round((y + jitter.y) * 16) / 16, -10);
        }
        void SetState(RunState state) { State = state; StateTime = 0; RetryCharge = retrySpark = 0; Time.timeScale = state == RunState.Paused ? 0 : 1; }
        public void Begin() => Opening.BeginIntro();
        public void EnterIntro() => SetState(RunState.Intro);
        public void StartGameplay() => SetState(RunState.Running);
        public void ReturnToMenu() { Ending?.Stop(); SetState(RunState.Title); player.Body.linearVelocity = Vector2.zero; }
        public void PrepareNewRun()
        {
            ChapterDeaths = 0; CheckpointIndex = 0; AttemptTime = 0; Flash = 0; ImpactElapsed = -1; RebirthAge = -1; shake = 0; spawn = new Vector2(3, 1);
            foreach (var gag in gags) gag.enabled = true; foreach (var wave in godWaves) wave.enabled = true;
            Chronons=0;BorrowedTime=false;invulnerability=0;RewindAge=-1;
            ClearBonus = 0; CoinFeedbackAge = -1;
            Soul.enabled = false;
            player.ResetAt(spawn); player.GetComponent<SpriteRenderer>().enabled = true;
            foreach (var enemy in enemies) enemy.ResetActor(); foreach (var trap in traps) trap.ResetActor();
            foreach (var trap in sceneryTraps) trap.ResetRun();
            foreach(var block in rewardBlocks)block.ResetBlock();
            foreach(var paradox in paradoxes)paradox.ResetAttempt();foreach(var tile in agingTiles)tile.ResetTile();
            ResetCourseObjects();
            foreach (var f in flecks) { f.life = 0; f.renderer.enabled = false; }
        }
        public void TogglePause()
        { if (State == RunState.Running) { Opening.Back(); SetState(RunState.Paused); } else if (State == RunState.Paused) SetState(RunState.Running); }
        public void ToggleMute() { Muted = !Muted; PlayerPrefs.SetInt("Clocksie.Muted", Muted ? 1 : 0); }
        public float MovementRate(Vector2 position)
        {
            foreach (var trap in sceneryTraps) { float rate = trap.MovementRate(position); if (rate != 1) return rate; }
            return 1;
        }
        public void PlayerAction(EncounterTrigger action, Vector2 position)
        {
            foreach (var encounter in encounters) encounter.TryTrigger(action, position);
            foreach (var gag in gags) gag.TryTrigger((GagCue)action, position);
        }
        public void BlockBumped(Vector2 position) { foreach (var gag in gags) gag.TryTrigger(GagCue.Block, position); }
        public bool OnLadder(Vector2 position) { foreach (var ladder in ladders) if (ladder.Contains(position)) return true; return false; }
        public float FakeDeathAge { get { foreach (var gag in gags) if (gag.kind == GagKind.FakeDeath && gag.Triggered && !gag.Finished) return gag.Age; return -1; } }
        public float FalseExitFade { get { float fade = 0; foreach (var gag in gags) fade = Mathf.Max(fade, gag.PortalFade); return fade; } }
        public GagChamber ChamberAt(Vector2 position) { foreach (var chamber in chambers) if (chamber.Contains(position)) return chamber; return null; }
        public void ResetCampaignDeaths() { Deaths = 0; PlayerPrefs.SetInt("Clocksie.CampaignDeaths", 0); PlayerPrefs.Save(); }
        void ResetCourseObjects()
        {
            foreach (var encounter in encounters) encounter.ResetAttempt();
            foreach (var wave in godWaves) wave.ResetAttempt();
            foreach (var coin in worldCoins) coin.ResetCoin();
            foreach (var gag in gags) gag.ResetAttempt();
            foreach (var sign in Signs) sign.ResetSign();
            Physics2D.SyncTransforms();
        }
        public void ToggleMotion() { ReducedMotion = !ReducedMotion; PlayerPrefs.SetInt("Clocksie.ReducedMotion", ReducedMotion ? 1 : 0); }
        public void SetBgmVolume(float volume) { BgmVolume = Mathf.Clamp01(volume); PlayerPrefs.SetFloat("Clocksie.BgmVolume", BgmVolume); if (BgmVolume > 0 && Muted) ToggleMute(); }
        public void SetSfxVolume(float volume) { SfxVolume = Mathf.Clamp01(volume); PlayerPrefs.SetFloat("Clocksie.SfxVolume", SfxVolume); if (SfxVolume > 0 && Muted) ToggleMute(); }
        public void Die(string reason, bool enemyImpact = false)
        {
            if (State != RunState.Running) return;
            if(reason!="RETRY" && player.Body.position.y > -3)
            {
                if(invulnerability>0)return;
                if(BorrowedTime){BorrowedTime=false;RewindPlayer(true);return;}
            }
            Deaths++; ChapterDeaths++; PlayerPrefs.SetInt("Clocksie.CampaignDeaths", Deaths); PlayerPrefs.Save();
            DeathReason = reason; SetState(RunState.Dead); player.SuspendForDeath();
            deathOrigin = new Vector3(player.Body.position.x, ChamberAt(player.Body.position) != null ? player.Body.position.y : Mathf.Max(player.Body.position.y, -.35f), 0);
            Soul.enabled = false; soulLaunched = false; haloStarted = false; soulTrail = 0; RebirthAge = -1;
            RespawnDuration = 2.35f + Mathf.Clamp(Vector2.Distance(deathOrigin, spawn) / 90, .15f, .55f);
            BreakBody(); Burst(deathOrigin, PixelArt.Red, 22); player.GetComponent<SpriteRenderer>().enabled = false;
            PlaySound(SoundCue.Death); FlashColor = PixelArt.Red; Flash = .22f; shake = .45f;
            if (enemyImpact) ImpactAt(deathOrigin);
        }
        public void Retry()
        {
            SetState(RunState.Running);
            AttemptTime = 0; spawn = new Vector2(3, 1); CheckpointIndex = 0;
            Chronons=0;BorrowedTime=false;invulnerability=0;RewindAge=-1;
            ClearBonus = 0; CoinFeedbackAge = -1;
            foreach (var enemy in enemies) enemy.ResetActor();
            foreach (var trap in traps) trap.ResetActor();
            foreach (var trap in sceneryTraps) trap.ResetRun();
            foreach(var block in rewardBlocks)block.ResetBlock();
            foreach(var paradox in paradoxes)paradox.ResetAttempt();foreach(var tile in agingTiles)tile.ResetTile();
            ResetCourseObjects();
            Soul.enabled = false;
            player.ResetAt(spawn); player.GetComponent<SpriteRenderer>().enabled = true;
            // Each life starts the same authored sequence. Knowledge is the player's progress.
            Burst(spawn, PixelArt.Mint, 8);
        }
        public void GiveBlockReward(BlockReward reward,Vector2 position)
        {
            if (State != RunState.Running) return;
            if(reward==BlockReward.Coin){Chronons++;CoinFeedbackAge=0;CoinFeedbackPosition=position;Burst(position,PixelArt.Gold,6);PlaySound(SoundCue.Checkpoint);}
            else if(reward==BlockReward.BorrowedTime){BorrowedTime=true;Burst(position,PixelArt.Mint,10);PlaySound(SoundCue.Soul);}
            else RewindPlayer(false);
        }
        public void RewindPlayer(bool protect=false)
        {
            if(State!=RunState.Running)return;
            RewindOrigin=player.Body.position;RewindTarget=player.PastPosition(.38f);RewindAge=0;
            player.ResetAt(RewindTarget);invulnerability=protect ? .7f : .12f;
            Burst(RewindOrigin,PixelArt.Hex("c09ad9"),8);Burst(RewindTarget,PixelArt.Mint,8);PlaySound(SoundCue.Soul);
        }
        public void Checkpoint(CheckpointFlag flag)
        {
            if (State != RunState.Running || flag.number <= CheckpointIndex) return;
            CheckpointIndex = flag.number; spawn = flag.spawn;
            Burst(flag.transform.position, PixelArt.Gold, 9); PlaySound(SoundCue.Checkpoint);
        }
        public void Win()
        {
            if (State != RunState.Running) return;
            SaveChapterResult();
            SetState(RunState.Won); PlaySound(SoundCue.Win); Burst(player.transform.position, PixelArt.Gold, 35); player.Body.linearVelocity = Vector2.zero;
        }
        void SaveChapterResult()
        {
            ClearBonus = Mathf.Max(100, 1000 - ChapterDeaths * 100);
            PlayerPrefs.SetInt("Clocksie.BestScore." + LevelNumber, Mathf.Max(BestScore, Score));
            PlayerPrefs.SetInt("Clocksie.BestCoins." + LevelNumber, Mathf.Max(ChapterBestCoins(LevelNumber), Chronons));
            PlayerPrefs.Save();
        }
        public void ReachExit()
        {
            if (State != RunState.Running) return;
            if (LevelNumber >= ClockChapter.Count) { BeginEnding(); return; }
            SaveChapterResult();
            PlayerPrefs.SetInt("Clocksie.UnlockedLevel", Mathf.Max(PlayerPrefs.GetInt("Clocksie.UnlockedLevel", 1), LevelNumber + 1));
            PlayerPrefs.Save(); SetState(RunState.Teleporting); player.Body.linearVelocity = Vector2.zero;
            Burst(player.transform.position, PixelArt.Gold, 28); PlaySound(SoundCue.Soul); PlaySound(SoundCue.Checkpoint);
        }
        public void LoadChapter(int number, bool direct)
        {
            pendingEntry = direct ? 2 : 1; Time.timeScale = 1;
            SceneManager.LoadScene(ClockChapter.SceneName(number));
        }
        public void BeginEnding()
        {
            if (State != RunState.Running) return;
            SaveChapterResult();
            SetState(RunState.EndingTransition); player.SuspendForDeath();
        }
        public void Restart() { Time.timeScale = 1; SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); }
        public void Burst(Vector3 position, Color color, int count)
        {
            foreach (var f in flecks)
            {
                if (f.life > 0) continue;
                f.transform.position = position; f.transform.localScale = Vector3.one * Random.Range(1, 3);
                f.transform.rotation = Quaternion.identity; f.renderer.flipX = false; f.renderer.sprite = fleckSprite; f.spin = 0;
                f.velocity = new Vector2(Random.Range(-4f, 4f), Random.Range(2f, 6f)); f.life = Random.Range(.2f, .55f); f.renderer.color = color; f.renderer.enabled = true;
                if (--count <= 0) break;
            }
        }
        public void ImpactAt(Vector3 position)
        { ImpactElapsed = 0; ImpactPosition = position; shake = .25f; PlaySound(SoundCue.Smash); }
        void CreateDeathArt()
        {
            var source = PixelArt.Make("player0"); bodyFragments = new Sprite[16];
            for (int row = 0; row < 4; row++) for (int column = 0; column < 4; column++)
            {
                var part = new Texture2D(5, 7, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
                part.SetPixels(source.GetPixels(column * 5, row * 7, 5, 7)); part.Apply(); generatedTextures.Add(part);
                bodyFragments[row * 4 + column] = Sprite.Create(part, new Rect(0, 0, 5, 7), Vector2.one * .5f, 16);
            }
            Destroy(source);
            var soulTexture = PixelArt.Make("soul"); generatedTextures.Add(soulTexture);
            var soulObject = new GameObject("Soul returning to checkpoint"); soulObject.transform.SetParent(transform);
            Soul = soulObject.AddComponent<SpriteRenderer>(); Soul.sprite = Sprite.Create(soulTexture, new Rect(0, 0, 16, 20), Vector2.one * .5f, 16);
            Soul.sharedMaterial = player.GetComponent<SpriteRenderer>().sharedMaterial; Soul.sortingOrder = 21; Soul.enabled = false;
        }
        void BreakBody()
        {
            int piece = 0; bool flip = player.GetComponent<SpriteRenderer>().flipX;
            foreach (var f in flecks)
            {
                if (f.life > 0) continue;
                Vector2 offset = new Vector2((piece % 4 * 5 + 2.5f - 10) / 16, (piece / 4 * 7 + 3.5f - 14) / 16);
                if (flip) offset.x = -offset.x;
                f.transform.position = deathOrigin + (Vector3)offset; f.transform.localScale = Vector3.one; f.transform.rotation = Quaternion.identity;
                f.renderer.sprite = bodyFragments[piece]; f.renderer.flipX = flip; f.renderer.color = Color.white; f.renderer.enabled = true;
                f.velocity = offset.normalized * Random.Range(2f, 5f) + Vector2.up * 3; f.spin = Random.Range(-250f, 250f); f.life = Random.Range(.5f, .85f);
                if (++piece == bodyFragments.Length) break;
            }
        }
        void AnimateSoul()
        {
            if (StateTime < .4f) return;
            if (!soulLaunched) { soulLaunched = true; Soul.enabled = true; PlaySound(SoundCue.Soul); }
            Vector3 riseStart = deathOrigin + Vector3.up * .2f, riseEnd = deathOrigin + Vector3.up * 2.2f;
            Vector3 cruiseEnd = (Vector3)spawn + Vector3.up * 2.2f, target = (Vector3)spawn + Vector3.up * .15f;
            float landingAt = RespawnDuration - .65f;
            if (StateTime < 1)
                Soul.transform.position = Vector3.Lerp(riseStart, riseEnd, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.4f, 1, StateTime)));
            else if (StateTime < landingAt)
            {
                float t = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(1, landingAt, StateTime));
                var control = (riseEnd + cruiseEnd) / 2 + Vector3.up * (ReducedMotion ? .25f : 1.7f);
                Soul.transform.position = (1 - t) * (1 - t) * riseEnd + 2 * (1 - t) * t * control + t * t * cruiseEnd;
            }
            else
            {
                Soul.transform.position = Vector3.Lerp(cruiseEnd, target, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(landingAt, RespawnDuration - .1f, StateTime)));
                if (!haloStarted && StateTime >= RespawnDuration - .2f)
                { haloStarted = true; RebirthAge = 0; Burst((Vector3)spawn + Vector3.down * .5f, PixelArt.Mint, 18); Burst(spawn, PixelArt.Gold, 8); PlaySound(SoundCue.Checkpoint); }
            }
            Soul.transform.localScale = Vector3.one * Mathf.Lerp(.45f, 1.3f, Mathf.Clamp01((StateTime - .4f) * 3));
            Soul.color = new Color(1, 1, 1, Mathf.Clamp01((RespawnDuration - StateTime) * 8));
            soulTrail += Time.unscaledDeltaTime;
            if (soulTrail >= .035f) { soulTrail = 0; Burst(Soul.transform.position, PixelArt.Mint, 1); }
        }
        public void PlaySound(SoundCue cue) { if (!Muted && sounds.TryGetValue(cue, out var clip)) sound.PlayOneShot(clip); }
        static AudioClip MakeSound(SoundCue cue)
        {
            switch (cue)
            {
                case SoundCue.Jump: return Tone(new[] { 330f, 520f }, .055f);
                case SoundCue.Death: return FailureSting();
                case SoundCue.Checkpoint: return Tone(new[] { 523f, 659f, 784f }, .09f);
                case SoundCue.Warning: return Tone(new[] { 294f, 294f }, .075f);
                case SoundCue.Smash: return Tone(new[] { 110f, 65f }, .06f);
                case SoundCue.Soul: return Tone(new[] { 392f, 523f, 784f }, .065f);
                case SoundCue.Step: return Tone(new[] { 94f }, .019f);
                default: return Tone(new[] { 392f, 523f, 659f, 784f, 1047f }, .15f);
            }
        }
        static AudioClip FailureSting()
        {
            const int rate = 22050; var samples = new float[(int)(rate * .42f)];
            for (int i = 0; i < samples.Length; i++)
            {
                float t = (float)i / rate, beat = t % .14f; int note = (int)(t / .14f);
                float frequency = (note == 0 ? 245 : note == 1 ? 196 : 147) - beat * 80;
                samples[i] = (Mathf.Sin(t * frequency * Mathf.PI * 2) + .2f * Mathf.Sin(t * frequency * 4 * Mathf.PI)) * Mathf.Sin(beat / .14f * Mathf.PI) * .30f;
            }
            var clip = AudioClip.Create("Wah wah - failed attempt", samples.Length, 1, rate, false); clip.SetData(samples, 0); return clip;
        }
        static AudioClip Tone(float[] notes, float duration)
        {
            const int rate = 22050; int perNote = (int)(duration * rate); var samples = new float[perNote * notes.Length];
            for (int n = 0; n < notes.Length; n++) for (int i = 0; i < perNote; i++)
            { float t = (float)i / rate, envelope = Mathf.Min(i / 60f, 1) * (1 - (float)i / perNote); samples[n * perNote + i] = Mathf.Sign(Mathf.Sin(t * notes[n] * 2 * Mathf.PI)) * envelope * .25f; }
            var clip = AudioClip.Create("Clockwork tone", samples.Length, 1, rate, false); clip.SetData(samples, 0); return clip;
        }
        void OnDestroy()
        {
            Time.timeScale = 1;
            if (worldCamera != null) worldCamera.targetTexture = null;
            if (View != null) { View.Release(); Destroy(View); }
            foreach (var clip in sounds.Values) Destroy(clip); if (fleckSprite != null) Destroy(fleckSprite);
            if (bodyFragments != null) foreach (var part in bodyFragments) Destroy(part);
            if (Soul != null) Destroy(Soul.sprite); foreach (var texture in generatedTextures) Destroy(texture);
            music?.Dispose();
        }
    }
}
