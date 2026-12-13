using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace OopsieClocksie.Editor
{
    public static partial class BuildFirstPlayable
    {
        const string Root = "Assets/Oopsie";
        static Transform scenery, terrain, threats;
        static Material spriteMaterial;
        static Sprite Sprite(string name) => AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Art/" + name + ".png");

        [MenuItem("Oopsie Clocksie/Create First Playable")]
        public static void Create()
        {
            Directory.CreateDirectory(Root + "/Art");
            foreach (var name in new[] { "player0", "player1", "player2", "grass", "brick", "spike", "tree", "cloud", "god", "clock", "broken", "enemy", "checkpoint", "gate", "hill", "flower", "block", "pipe", "bush", "saw" })
            {
                var texture = PixelArt.Make(name); string path = Root + "/Art/" + name + ".png";
                File.WriteAllBytes(path, texture.EncodeToPNG()); UnityEngine.Object.DestroyImmediate(texture);
                AssetDatabase.ImportAsset(path);
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                importer.textureType = TextureImporterType.Sprite; importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 16; importer.filterMode = FilterMode.Point; importer.npotScale = TextureImporterNPOTScale.None;
                var settings = new TextureImporterSettings(); importer.ReadTextureSettings(settings);
                settings.spriteMeshType = SpriteMeshType.FullRect; settings.spriteAlignment = (int)SpriteAlignment.Center; settings.spritePivot = Vector2.one * .5f;
                importer.SetTextureSettings(settings);
                importer.textureCompression = TextureImporterCompression.Uncompressed; importer.mipmapEnabled = false; importer.alphaIsTransparency = true;
                importer.SaveAndReimport();
            }
            var atlas = PixelArt.FontAtlas(); File.WriteAllBytes(Root + "/Art/ClockfaceFont.png", atlas.EncodeToPNG()); UnityEngine.Object.DestroyImmediate(atlas);
            AssetDatabase.ImportAsset(Root + "/Art/ClockfaceFont.png");
            var fontImporter = (TextureImporter)AssetImporter.GetAtPath(Root + "/Art/ClockfaceFont.png");
            fontImporter.textureType = TextureImporterType.Default; fontImporter.npotScale = TextureImporterNPOTScale.None;
            fontImporter.filterMode = FilterMode.Point; fontImporter.textureCompression = TextureImporterCompression.Uncompressed; fontImporter.mipmapEnabled = false; fontImporter.SaveAndReimport();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            spriteMaterial = AssetDatabase.LoadAssetAtPath<Material>(Root + "/Art/PixelUnlit.mat");
            if (spriteMaterial == null)
            { spriteMaterial = new Material(Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default")); AssetDatabase.CreateAsset(spriteMaterial, Root + "/Art/PixelUnlit.mat"); }
            scenery = new GameObject("SCENERY - original pixel art").transform;
            terrain = new GameObject("TERRAIN - edit platforms here").transform;
            threats = new GameObject("TRAPS - deterministic on every retry").transform;
            var cameraGo = new GameObject("Pixel Camera"); var camera = cameraGo.AddComponent<Camera>(); camera.tag = "MainCamera";
            camera.orthographic = true; camera.orthographicSize = 11.25f; camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = PixelArt.Sky; camera.transform.position = new Vector3(16, 6.5f, -10); camera.allowHDR = false; camera.allowMSAA = false;
            cameraGo.AddComponent<AudioListener>(); var cameraData = cameraGo.AddComponent<UniversalAdditionalCameraData>(); cameraData.renderPostProcessing = false;
            var game = new GameObject("Oopsie Clocksie - Game").AddComponent<ClocksieGame>(); game.worldCamera = camera; game.gameObject.AddComponent<PixelHud>();
            game.font = AssetDatabase.LoadAssetAtPath<Texture2D>(Root + "/Art/ClockfaceFont.png");
            var player = Art("Sleepy protagonist", "player0", 3, 1, 5, terrain);
            var body = player.gameObject.AddComponent<Rigidbody2D>(); body.freezeRotation = true; body.gravityScale = 3.3f;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous; body.interpolation = RigidbodyInterpolation2D.Interpolate;
            var playerBox = player.gameObject.AddComponent<BoxCollider2D>(); playerBox.size = new Vector2(.73f, 1.52f); playerBox.offset = new Vector2(0, -.08f);
            var frictionless = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(Root + "/Art/Frictionless.physicsMaterial2D");
            if (frictionless == null)
            { frictionless = new PhysicsMaterial2D("No wall sticking") { friction = 0, bounciness = 0 }; AssetDatabase.CreateAsset(frictionless, Root + "/Art/Frictionless.physicsMaterial2D"); }
            playerBox.sharedMaterial = frictionless;
            var controller = player.gameObject.AddComponent<ClocklingController>(); controller.frames = new[] { Sprite("player0"), Sprite("player1"), Sprite("player2") }; game.player = controller;
            game.god = Art("THE GOD OF TIME", "god", 24.5f, 10.5f, -3, scenery).transform;
            game.god.localScale = Vector3.one * 1.15f;
            game.alarm = Art("The unfortunate alarm clock", "clock", 5, .75f, 3, scenery); game.brokenClock = Sprite("broken");
            LayoutChallenges();
            // The scenery stays less contrasty than the collision silhouettes.
            for (int i = 0; i < 18; i++)
            {
                var hill = Art("Distant hill", "hill", -4 + i * 8, 1.8f, -12, scenery); hill.transform.localScale = new Vector3(1.8f, 1.6f, 1);
                var cloud = Art("Sleepy cloud", "cloud", -2 + i * 9, 13 + (i % 3) * 1.2f, -10, scenery); cloud.transform.localScale = Vector3.one * (1 + i % 2 * .35f);
            }
            foreach (float x in new[] { 8f, 21, 32, 46, 61, 73, 86, 98, 109, 126 }) Art("Judgmental tree", "tree", x, 2, -5, scenery);
            foreach (float x in new[] { 1f, 7, 10, 20, 29, 40, 45, 48, 59, 72, 79, 85, 91, 108, 118, 125 }) Art("Wildflower", "flower", x, .5f, -1, scenery);
            var tags = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            tags.FindProperty("layers").GetArrayElementAtIndex(6).stringValue = "Ground"; tags.ApplyModifiedProperties();
            PlayerSettings.companyName = "Oopsie Clocksie"; PlayerSettings.productName = "Oopsie Clocksie";
            PlayerSettings.defaultScreenWidth = 1280; PlayerSettings.defaultScreenHeight = 720; PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.runInBackground = true; QualitySettings.vSyncCount = 1;
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/OopsieClocksie.unity");
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/OopsieClocksie.unity", true) };
            AssetDatabase.SaveAssets(); Selection.activeGameObject = game.gameObject;
        }
        static SpriteRenderer Art(string name, string sprite, float x, float y, int order, Transform parent)
        {
            var go = new GameObject(name); go.transform.SetParent(parent); go.transform.position = new Vector3(x, y, 0);
            var sr = go.AddComponent<SpriteRenderer>(); sr.sprite = Sprite(sprite); sr.sharedMaterial = spriteMaterial; sr.sortingOrder = order; return sr;
        }
        static void Ground(int from, int to)
        {
            var go = new GameObject("Ground " + from + "-" + to); go.transform.SetParent(terrain); go.layer = 6;
            var box = go.AddComponent<BoxCollider2D>(); box.size = new Vector2(to - from, 6); box.offset = new Vector2((from + to) / 2f, -3);
            for (int x = from; x < to; x++) for (int y = 0; y < 5; y++) Art(y == 0 ? "Grass top" : "Old brick", y == 0 ? "grass" : "brick", x + .5f, -y - .5f, 0, go.transform);
        }
        static Transform Platform(float from, float to, float y)
        {
            var go = new GameObject("Stepping stone"); go.transform.SetParent(terrain); go.layer = 6;
            var box = go.AddComponent<BoxCollider2D>(); box.size = new Vector2(to - from, .5f); box.offset = new Vector2((from + to) / 2, y - .25f);
            var sr = Art("Stone", "grass", (from + to) / 2, y - .25f, 1, go.transform); sr.transform.localScale = new Vector3(to - from, .5f, 1);
            return go.transform;
        }
        static void Spikes(float x, int count, bool surprise = false)
        {
            for (int i = 0; i < count; i++)
            {
                var sr = Art(surprise ? "Ambush spike - .6s warning" : "Spike", "spike", x + i + .5f, .5f, 3, threats);
                var box = sr.gameObject.AddComponent<BoxCollider2D>(); box.isTrigger = true; box.size = new Vector2(.58f, .65f); box.offset = new Vector2(0, -.06f);
                sr.gameObject.AddComponent<SpikeTrap>().surprise = surprise;
            }
        }
        static void Enemy(float left, float right, float speed = 1.7f)
        {
            var sr = Art("Angry alarm - stomp or avoid", "enemy", left, .75f, 4, threats);
            var box = sr.gameObject.AddComponent<BoxCollider2D>(); box.isTrigger = true; box.size = new Vector2(1.05f, 1.1f);
            var enemy = sr.gameObject.AddComponent<ClockworkEnemy>(); enemy.left = left; enemy.right = right; enemy.speed = speed;
        }
        static void LayoutChallenges()
        {
            // Time tells the same joke each life. No checkpoints or permanent trap changes.
            Ground(0, 10); Ground(12, 16); Ground(19, 36); Ground(40, 49);
            Ground(56, 71); Ground(75, 113); Ground(116, 129);
            Enemy(6.1f, 8.1f, 1.3f); Enemy(59.6f, 60.8f, 1.35f);

            var rewind = MakeTrap("00 - the saw comes back in reverse", TrapKind.RewindSaw, new Rect(8.25f, -1, 7, 6));
            rewind.primary = Saw("Rewinding second hand", 9.7f, 1.15f, rewind.transform);
            rewind.primaryTarget = new Vector3(14.7f, 1.15f, 0);
            TimeDial(rewind, 11.5f, 4.8f); Rail(9.7f, 14.7f, 1.15f);
            Platform(10.4f, 11.6f, -1.8f);

            var late = MakeTrap("01 - the late floor", TrapKind.LateFloor, new Rect(15.5f, -1, 3, 5));
            late.primary = Plank("Apparently ordinary paving", 17.5f, 0, 3, .5f, late.transform);
            DisguiseSoil(late.primary, 3);
            late.primaryTarget = new Vector3(21, 0, 0); late.delay = .10f; late.duration = .32f;
            var openedPit = new GameObject("Revealed lower route").transform; openedPit.SetParent(late.transform);
            Platform(15.4f, 20, -1.8f).SetParent(openedPit); GroundSpikes(17, -1.8f, 1, openedPit);
            late.reveal = openedPit.gameObject; openedPit.gameObject.SetActive(false);
            Art("The paving seam", "brick", 15.9f, -.1f, 2, threats).transform.localScale = new Vector3(.06f, .2f, 1);

            var bell = MakeTrap("02 - the congratulation bell", TrapKind.BellWeight, new Rect(23.2f, 1.5f, 4, 4)); bell.requireAirborne = true;
            bell.primary = Weight("Falling clock stops in midair then fast-forwards", 25, 5.8f, bell.transform);
            bell.primaryTarget = new Vector3(25, 1, 0);
            var teeth = new GameObject("Overhead teeth").transform; teeth.SetParent(bell.primary);
            for (int i = 0; i < 2; i++) DangerousSpike(24.5f + i, 4.95f, 180, teeth);
            bell.movingDanger = DangerMask(bell.primary, 1.65f, 1.9f); TimeDial(bell, 25, 7.4f);
            var lure = Art("A very tempting brass bell", "clock", 25, 2.9f, 3, threats); lure.color = PixelArt.Gold; lure.transform.localScale = Vector3.one * .55f;

            var branch = MakeTrap("03 - the bridge rewinds your landing", TrapKind.Branch, new Rect(32.1f, -1, 2, 5)); branch.delay = .08f; branch.duration = .5f;
            Art("Clockwork bridge axle", "clock", 34, 1.2f, 4, threats); TimeDial(branch, 34, 5.5f);
            var arm = new GameObject("Branch pivot").transform; arm.SetParent(branch.transform); arm.position = new Vector3(34, 1.2f, 0);
            Plank("Branch that becomes a bridge", 36.2f, 1.45f, 4.4f, .45f, arm);
            DangerousSpike(38.5f, 1.35f, -90, arm);
            arm.localRotation = Quaternion.Euler(0, 0, 90); arm.gameObject.SetActive(false); branch.primary = arm;
            Platform(33, 41.3f, -1.8f); GroundSpikes(37, -1.8f, 1, threats); Platform(40.3f, 41.6f, -.7f);

            var shy = MakeTrap("04 - the shy landing", TrapKind.ShyLanding, new Rect(47.8f, -.5f, 2.7f, 6)); shy.delay = .04f; shy.duration = .42f;
            shy.primary = Plank("Broad inviting landing", 52, .8f, 3, .5f, shy.transform);
            shy.primaryTarget = new Vector3(49.1f, 1.1f, 0);
            TimeDial(shy, 52, 4.7f);
            Platform(49, 56, -2); Platform(52.2f, 53.2f, -.2f); GroundSpikes(50.5f, -2, 1, threats);
            // The rail survives the joke and explains why the landing moved.
            var rail = Art("Landing rail", "brick", 50.8f, -.1f, -1, threats); rail.transform.localScale = new Vector3(5, .10f, 1); rail.color = PixelArt.Gold;

            var refuge = MakeTrap("05 - your time slows but the saw does not", TrapKind.SlowAmbush, new Rect(61.1f, -1, 2.2f, 5)); refuge.delay = .35f; refuge.duration = 1.8f;
            refuge.influence = new Rect(61.2f, -.5f, 5, 5);
            refuge.primary = Saw("The unhurried executioner", 66.1f, 1.1f, refuge.transform);
            refuge.primaryTarget = new Vector3(60.3f, 1.1f, 0); TimeDial(refuge, 63.5f, 4.7f);
            Plank("Near refuge", 62, 1.8f, 1, .5f, threats); Plank("Far refuge", 65.7f, 1.8f, 1, .5f, threats);
            TimePaving(61.2f, 66.2f, new Color(.45f, .7f, 1));

            var echo = MakeTrap("06 - the missing beat", TrapKind.EchoHands, new Rect(68, -1, 3, 6));
            echo.primary = Pendulum("First hand", 73, 5, 4, echo.transform, -65);
            echo.secondary = Pendulum("The hand you forgot to wait for", 75.5f, 5.1f, 3.8f, echo.transform, 65);
            TimeDial(echo, 73.8f, 6.5f);
            Platform(70, 77, -1.8f); Platform(69.4f, 70.8f, 1.2f); GroundSpikes(71.4f, -1.8f, 1, threats);

            var fast = MakeTrap("06b - fast feet under a low ceiling", TrapKind.FastCorridor, new Rect(78.4f, -1, 1.8f, 5));
            fast.influence = new Rect(78.4f, -.5f, 6.6f, 5); fast.duration = .65f;
            fast.primary = Saw("Fast-forwarded floor saw", 82.5f, 1.05f, fast.transform); fast.primaryTarget = new Vector3(84.5f, 1.05f, 0);
            TimeDial(fast, 81.7f, 5.8f); TimePaving(78.4f, 85, PixelArt.Red);
            for(int i=0;i<3;i++) { var roof=Art("Low clockwork ceiling", "block", 79.7f+i, 4.15f, 2, threats); DangerousSpike(79.7f+i,3.35f,180,threats); }
            Platform(85.4f, 86.7f, .8f);

            var dais = MakeTrap("07 - the impatient dais", TrapKind.RisingDais, new Rect(91.9f, -1, 2.3f, 6)); dais.delay = .08f; dais.duration = .48f;
            dais.primary = Plank("The step that goes the wrong way", 95, 0, 2, 2, dais.transform);
            dais.primaryTarget = new Vector3(95, 1.8f, 0);
            TimeDial(dais, 95, 4.9f);
            var sideTeeth = new GameObject("Exposed side teeth").transform; sideTeeth.SetParent(dais.primary);
            DangerousSpike(93.85f, -.7f, 90, sideTeeth); DangerousSpike(96.15f, -.7f, -90, sideTeeth);
            sideTeeth.gameObject.SetActive(false); dais.reveal = sideTeeth.gameObject;
            Platform(91.8f, 93.2f, .7f); Platform(97, 98.4f, .7f);

            var door = MakeTrap("08 - the evasive doorway", TrapKind.EvasiveDoor, new Rect(103.6f, -1, 3, 6)); door.delay = .04f; door.duration = .58f;
            door.primary = Art("The door that refuses visitors", "gate", 107, 2.5f, 2, door.transform).transform;
            door.primaryTarget = new Vector3(114, 2.5f, 0);
            TimeDial(door, 107, 7.4f);
            door.secondary = Weight("The shutter behind the fake exit", 106.5f, 6, door.transform);
            door.secondaryTarget = new Vector3(106.5f, 1, 0); door.movingDanger = DangerMask(door.secondary, 1.65f, 1.9f);
            var doorRail = Art("Door rail", "brick", 110.5f, -.14f, 1, threats); doorRail.transform.localScale = new Vector3(9, .12f, 1); doorRail.color = PixelArt.Gold;

            var bridge = MakeTrap("09 - the applause bridge", TrapKind.LastBridge, new Rect(112.6f, -1, 2.5f, 6)); bridge.delay = .05f; bridge.duration = .32f;
            bridge.primary = Plank("Familiar paving with a different punchline", 114.5f, 0, 3, .5f, bridge.transform);
            DisguiseSoil(bridge.primary, 3);
            bridge.primaryTarget = new Vector3(114.5f, -2, 0);
            TimeDial(bridge, 114.5f, 4.5f);
            var lowerBridge = new GameObject("Exposed bridge supports").transform; lowerBridge.SetParent(bridge.transform);
            Platform(112.5f, 117, -2).SetParent(lowerBridge); Platform(114.1f, 114.8f, -.5f).SetParent(lowerBridge); GroundSpikes(115, -2, 1, lowerBridge);
            bridge.reveal = lowerBridge.gameObject; lowerBridge.gameObject.SetActive(false);

            var goal = Art("The real throne - honest victory", "gate", 121, 2.5f, 2, scenery);
            var goalBox = goal.gameObject.AddComponent<BoxCollider2D>(); goalBox.isTrigger = true; goalBox.size = new Vector2(2, 4); goal.gameObject.AddComponent<ThroneDoor>();

            Pipe(20.5f); Pipe(28.4f); Pipe(57.7f); Pipe(89); Pipe(100);
            foreach(float x in new[]{4.5f,21.5f,29.5f,42.5f,57.5f,88.5f,99.5f,118.5f})
                for(int i=0;i<3;i++) {var block=Art("Suspended brass blocks",i==1?"block":"brick",x+i,4.5f+(x>87?1:0),1,threats);block.gameObject.layer=6;block.gameObject.AddComponent<BoxCollider2D>().size=Vector2.one;}
        }
        static void Pipe(float x)
        {
            var sr=Art("Solid garden pipe", "pipe", x, 1, 2, terrain);sr.gameObject.layer=6;
            var box=sr.gameObject.AddComponent<BoxCollider2D>();box.size=new Vector2(1.7f,2);
        }
        static Transform Saw(string name,float x,float y,Transform parent)
        {
            var sr=Art(name,"saw",x,y,4,parent);var box=sr.gameObject.AddComponent<CircleCollider2D>();box.isTrigger=true;box.radius=.60f;
            sr.gameObject.AddComponent<SpikeTrap>();return sr.transform;
        }
        static void Rail(float from,float to,float y)
        { for(float x=from;x<to;x+=1) {var sr=Art("Clockwork rail","brick",x,y,-2,threats);sr.transform.localScale=new Vector3(1,.12f,1);sr.color=PixelArt.Gold;} }
        static void TimePaving(float from,float to,Color tint)
        { for(float x=from+.5f;x<to;x+=1) {var sr=Art("Cursed paving","stone",x,-.14f,2,threats);sr.transform.localScale=new Vector3(1,.15f,1);sr.color=tint;} }
        static void TimeDial(DeceptiveTrap trap,float x,float y)
        {
            trap.dial=Art("The god's local clock", "dial",x,y,3,trap.transform);
            var hand=Art("The time hand", "brick",x,y+.16f,4,trap.dial.transform);hand.transform.localScale=new Vector3(.09f,.45f,1);hand.color=PixelArt.Ink;
            var pivot=new GameObject("Time hand pivot").transform;pivot.SetParent(trap.dial.transform);pivot.position=new Vector3(x,y,0);hand.transform.SetParent(pivot);trap.dialHand=pivot;
        }
        static DeceptiveTrap MakeTrap(string name, TrapKind kind, Rect trigger)
        { var go = new GameObject(name); go.transform.SetParent(threats); var trap = go.AddComponent<DeceptiveTrap>(); trap.kind = kind; trap.trigger = trigger; return trap; }
        static void DisguiseSoil(Transform slab, int width)
        {
            foreach (var old in slab.GetComponentsInChildren<SpriteRenderer>()) old.enabled = false;
            for (int x = 0; x < width; x++) for (int row = 0; row < 5; row++)
                Art("Convincing soil facade", row == 0 ? "grass" : "brick", slab.position.x - width / 2f + x + .5f, slab.position.y - row - .5f, 1, slab);
        }
        static Transform Plank(string name, float x, float top, float width, float height, Transform parent)
        {
            var root = new GameObject(name).transform; root.SetParent(parent); root.position = new Vector3(x, top, 0); root.gameObject.layer = 6;
            var box = root.gameObject.AddComponent<BoxCollider2D>(); box.size = new Vector2(width, height); box.offset = new Vector2(0, -height / 2);
            for (int column = 0; column < Mathf.CeilToInt(width); column++) for (int row = 0; row < Mathf.CeilToInt(height); row++)
            {
                float w = Mathf.Min(1, width - column), h = Mathf.Min(1, height - row);
                var sr = Art("Clockwork masonry", "stone", x - width / 2 + column + w / 2, top - row - h / 2, 1, root);
                sr.transform.localScale = new Vector3(w, h, 1);
            }
            return root;
        }
        static Transform Weight(string name, float x, float y, Transform parent)
        {
            var root = new GameObject(name).transform; root.SetParent(parent); root.position = new Vector3(x, y, 0); root.gameObject.layer = 6;
            var body=root.gameObject.AddComponent<BoxCollider2D>();body.size=new Vector2(1.6f,1.9f);body.offset=new Vector2(0,-.05f);
            Art("Standard brass clock casing", "clockweight", x, y, 4, root);
            return root;
        }
        static GameObject DangerMask(Transform parent, float width, float height)
        {
            var go = new GameObject("Danger only while falling"); go.transform.SetParent(parent); go.transform.localPosition = Vector3.zero;
            var box = go.AddComponent<BoxCollider2D>(); box.isTrigger = true; box.size = new Vector2(width, height);box.offset=new Vector2(0,-.05f); go.AddComponent<SpikeTrap>(); go.SetActive(false); return go;
        }
        static Transform Pendulum(string name, float x, float y, float length, Transform parent, float angle)
        {
            var root = new GameObject(name).transform; root.SetParent(parent); root.position = new Vector3(x, y, 0);
            var beam = Art("Minute hand", "brick", x, y - length / 2, 2, root); beam.transform.localScale = new Vector3(.14f, length, 1); beam.color = PixelArt.Gold;
            var face = Art("Hostile clock face", "clockweight", x, y - length, 4, root);var tip=face.gameObject.AddComponent<CircleCollider2D>();tip.isTrigger=true;tip.radius=.75f;face.gameObject.AddComponent<SpikeTrap>();
            Art("Visible clock pivot", "dial", x, y, 3, root);
            root.localRotation = Quaternion.Euler(0, 0, angle); return root;
        }
        static void GroundSpikes(float x, float top, int count, Transform parent)
        { for (int i = 0; i < count; i++) DangerousSpike(x + i + .5f, top + .5f, 0, parent); }
        static void DangerousSpike(float x, float y, float angle, Transform parent)
        {
            var sr = Art("Revealed teeth", "spike", x, y, 4, parent); sr.transform.localRotation = Quaternion.Euler(0, 0, angle);
            var box = sr.gameObject.AddComponent<BoxCollider2D>(); box.isTrigger = true; box.size = new Vector2(.58f, .65f); box.offset = new Vector2(0, -.06f); sr.gameObject.AddComponent<SpikeTrap>();
        }

        [MenuItem("Oopsie Clocksie/Apply Time Garden")]
        public static void ApplyTimeGarden()
        {
            BakeGardenArt(); ApplyEncounterCourse();
            scenery = GameObject.Find("SCENERY - original pixel art").transform;
            var remove = new System.Collections.Generic.List<GameObject>();
            foreach(Transform child in scenery)
                if(child.name=="Distant hill" || child.name=="Sleepy cloud" || child.name=="Judgmental tree" || child.name=="Wildflower" || child.name=="RETRO GARDEN") remove.Add(child.gameObject);
            foreach(var item in remove) UnityEngine.Object.DestroyImmediate(item);
            var garden=new GameObject("RETRO GARDEN").transform;garden.SetParent(scenery);
            for(int i=0;i<14;i++) {
                var hill=Art("Stepped distant hills","hill",-4+i*11,1.5f,-15,garden);hill.transform.localScale=Vector3.one*2;
                var cloud=Art("Sleepy cloud","cloud",i*10+2,10+i%3*2,-12,garden);cloud.transform.localScale=Vector3.one*(i%3==0?2:1);
            }
            foreach(float x in new[]{1f,7,22,30.5f,42,59,67.5f,87,92,103,118,126}) Art("Square-leaf garden tree","tree",x,1.5f,-5,garden);
            foreach(float x in new[]{2f,5,20,29,41,45,57,66,79,85,88,99,108,120,125})
            { Art("Low pixel hedge","bush",x,.5f,-6,garden);Art("Wildflower","flower",x+1.3f,.5f,-3,garden); }
            // Brick ruins and brass clock faces tie the familiar platformer garden to the time god.
            foreach(float x in new[]{18f,46,68,98,124}) {
                for(int y=0;y<4;y++)Art("Distant clock column","brick",x,y+.5f,-9,garden);
                Art("Garden clock ruin","clock",x,4.5f,-8,garden);
            }
            UnityEngine.Object.FindFirstObjectByType<ClocksieGame>().worldCamera.backgroundColor=PixelArt.Hex("86b5db");
            EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());AssetDatabase.SaveAssets();
        }
        static void BakeGardenArt()
        {
            foreach(var name in new[]{"tree","cloud","hill","grass","brick","block","bush","saw","timecolumn","timemachine","clock","enemy","god","gate","flower","spike","stone","usedblock","breakbrick","coin","dial","clockweight","duck0","duck1","duck2","player0","player1","player2","player3","player4","player5","playerRise","playerApex","playerFall","playerLand","playerBrake"})
            {
                var texture=PixelArt.Make(name);string path=Root+"/Art/"+name+".png";
                File.WriteAllBytes(path,texture.EncodeToPNG());UnityEngine.Object.DestroyImmediate(texture);AssetDatabase.ImportAsset(path);
                var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;
                importer.spritePixelsPerUnit=16;importer.filterMode=FilterMode.Point;importer.npotScale=TextureImporterNPOTScale.None;
                importer.textureCompression=TextureImporterCompression.Uncompressed;importer.mipmapEnabled=false;importer.alphaIsTransparency=true;
                var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);settings.spriteMeshType=SpriteMeshType.FullRect;
                settings.spriteAlignment=(int)SpriteAlignment.Center;settings.spritePivot=Vector2.one*.5f;importer.SetTextureSettings(settings);importer.SaveAndReimport();
            }
        }

        [MenuItem("Oopsie Clocksie/Apply Encounter Course")]
        public static void ApplyEncounterCourse()
        {
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/OopsieClocksie.unity", OpenSceneMode.Single);
            var game = UnityEngine.Object.FindFirstObjectByType<ClocksieGame>();
            if (game == null || game.player == null) throw new Exception("The existing player and game root are required.");
            game.player.transform.SetParent(null);
            foreach (var name in new[] { "TERRAIN - edit platforms here", "TRAPS - deterministic on every retry" })
            { var old = GameObject.Find(name); if (old != null) UnityEngine.Object.DestroyImmediate(old); }
            terrain = new GameObject("TERRAIN - edit platforms here").transform; threats = new GameObject("TRAPS - deterministic on every retry").transform;
            scenery = GameObject.Find("SCENERY - original pixel art").transform;
            foreach (var flag in UnityEngine.Object.FindObjectsByType<CheckpointFlag>(FindObjectsSortMode.None)) UnityEngine.Object.DestroyImmediate(flag.gameObject);
            foreach (var door in UnityEngine.Object.FindObjectsByType<ThroneDoor>(FindObjectsSortMode.None)) UnityEngine.Object.DestroyImmediate(door.gameObject);
            spriteMaterial = AssetDatabase.LoadAssetAtPath<Material>(Root + "/Art/PixelUnlit.mat");
            LayoutChallenges(); game.player.transform.SetParent(terrain);
            if (game.GetComponent<OpeningSequence>() == null) game.gameObject.AddComponent<OpeningSequence>();
            EditorSceneManager.SaveScene(scene); AssetDatabase.SaveAssets();
        }
        static void Flag(float x, int number)
        {
            var sr = Art("Checkpoint " + number, "checkpoint", x, 1.5f, 2, scenery);
            var box = sr.gameObject.AddComponent<BoxCollider2D>(); box.isTrigger = true; box.size = new Vector2(2, 3);
            var flag = sr.gameObject.AddComponent<CheckpointFlag>(); flag.number = number; flag.spawn = new Vector2(x + 1, 1);
        }
        [MenuItem("Oopsie Clocksie/Build Windows Player")]
        public static void BuildWindows()
        {
            Directory.CreateDirectory("Builds/Windows");
            var campaignScenes=new string[ClockChapter.Count];for(int i=0;i<campaignScenes.Length;i++)campaignScenes[i]="Assets/Scenes/"+ClockChapter.SceneName(i+1)+".unity";
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            { scenes = campaignScenes, locationPathName = "Builds/Windows/OopsieClocksie.exe", target = BuildTarget.StandaloneWindows64, options = BuildOptions.Development });
            if (report.summary.result != BuildResult.Succeeded) throw new Exception("Player build failed: " + report.summary.result);
        }
    }
}
