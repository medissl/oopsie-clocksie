using UnityEngine;
using UnityEngine.InputSystem;

namespace OopsieClocksie
{
    public enum JumpClock { None, Slow, Hang, Rush, Crawl }
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public sealed class ClocklingController : MonoBehaviour
    {
        public float runSpeed = 7, jumpSpeed = 13, acceleration = 75;
        public Sprite[] frames;
        public Sprite[] airFrames;
        public Sprite landFrame, brakeFrame;
        public Rigidbody2D Body { get; private set; }
        public bool Grounded { get; private set; }
        public float MoveInput { get; private set; }
        public bool JumpHeld { get; private set; }
        public float ClimbInput { get; private set; }
        public JumpClock ClockMode { get; private set; }
        public float ClockRemaining { get; private set; }
        public Color ClockTint => ClockMode == JumpClock.Rush ? PixelArt.Red : ClockMode == JumpClock.Hang ? PixelArt.Mint : PixelArt.Hex("9ab9ef");
        SpriteRenderer art;
        BoxCollider2D box;
        float coyote, jumpBuffer, walkTime, lastFootDust, horizontalEase, landAge, lastVertical;
        readonly Vector2[] history = new Vector2[40];
        int historyIndex;
        readonly RaycastHit2D[] hits = new RaycastHit2D[4];
        ContactFilter2D groundFilter;
        ClocksieGame game;
        float previousVerticalRate = 1, suspendedVertical;

        void Awake()
        {
            Body = GetComponent<Rigidbody2D>(); box = GetComponent<BoxCollider2D>(); art = GetComponent<SpriteRenderer>();
            game = FindFirstObjectByType<ClocksieGame>();
            groundFilter = new ContactFilter2D { useLayerMask = true, layerMask = 1 << 6, useTriggers = false };
        }

        void Update()
        {
            if (game == null || game.State != RunState.Running) { MoveInput = 0; JumpHeld = false; jumpBuffer = 0; return; }
            var k = Keyboard.current; var pad = Gamepad.current;
            MoveInput = k == null ? 0 : (k.dKey.isPressed || k.rightArrowKey.isPressed ? 1 : 0) - (k.aKey.isPressed || k.leftArrowKey.isPressed ? 1 : 0);
            ClimbInput = k == null ? 0 : (k.wKey.isPressed || k.upArrowKey.isPressed ? 1 : 0) - (k.sKey.isPressed || k.downArrowKey.isPressed ? 1 : 0);
            if (pad != null && Mathf.Abs(pad.leftStick.y.ReadValue()) > .15f) ClimbInput = pad.leftStick.y.ReadValue();
            if (pad != null && Mathf.Abs(pad.leftStick.x.ReadValue()) > .15f) MoveInput = pad.leftStick.x.ReadValue();
            if (pad != null && pad.dpad.x.ReadValue() != 0) MoveInput = pad.dpad.x.ReadValue();
            bool pressed = k != null && (k.spaceKey.wasPressedThisFrame || k.wKey.wasPressedThisFrame || k.upArrowKey.wasPressedThisFrame);
            pressed |= pad != null && pad.buttonSouth.wasPressedThisFrame;
            JumpHeld = (k != null && (k.spaceKey.isPressed || k.wKey.isPressed || k.upArrowKey.isPressed)) || (pad != null && pad.buttonSouth.isPressed);
            jumpBuffer = pressed ? .13f : Mathf.Max(0, jumpBuffer - Time.deltaTime);
            if (Mathf.Abs(MoveInput) > .1f) art.flipX = MoveInput < 0;
            walkTime += Mathf.Abs(Body.linearVelocity.x) * Time.deltaTime;
            if (Grounded && walkTime - lastFootDust > 1.7f)
            { lastFootDust = walkTime; game.Burst(transform.position + Vector3.down * .65f, PixelArt.Cream, 2); game.PlaySound(SoundCue.Step); }
            landAge = Mathf.Max(0,landAge-Time.deltaTime);
            if(!Grounded && airFrames!=null && airFrames.Length==3) art.sprite=airFrames[Body.linearVelocity.y>2?0:Body.linearVelocity.y < -2?2:1];
            else if(landAge>0 && landFrame!=null) art.sprite=landFrame;
            else if(brakeFrame!=null && MoveInput*Body.linearVelocity.x < -2) art.sprite=brakeFrame;
            else if(frames.Length>0) art.sprite=frames[Grounded&&Mathf.Abs(Body.linearVelocity.x)>.4f&&frames.Length>1?1+(int)(walkTime*1.7f)%(frames.Length-1):0];
            art.color = game.PlayerTint;
        }

        void FixedUpdate()
        {
            if (game == null || game.State != RunState.Running) { Body.linearVelocity = Vector2.zero; Body.gravityScale = 0; return; }
            ClockRemaining = Mathf.Max(0, ClockRemaining - Time.fixedDeltaTime);
            if (ClockRemaining == 0) ClockMode = JumpClock.None;
            bool wasGrounded = Grounded;
            int count=box.Cast(Vector2.down,groundFilter,hits,.07f);Grounded=false;
            for(int i=0;i<count;i++)if(hits[i].normal.y>.55f && hits[i].point.y<Body.position.y){Grounded=true;break;}
            coyote = Grounded ? .11f : Mathf.Max(0, coyote - Time.fixedDeltaTime);
            if (game.OnLadder(Body.position) && Mathf.Abs(ClimbInput) > .1f)
            {
                Body.gravityScale = 0; Body.linearVelocity = new Vector2(MoveInput * runSpeed, ClimbInput * 4.2f);
                jumpBuffer = coyote = 0; previousVerticalRate = 1; suspendedVertical = 0;
                ClockMode = JumpClock.None; ClockRemaining = 0; Grounded = false; walkTime += Time.fixedDeltaTime * 5; return;
            }
            if (!wasGrounded && Grounded && lastVertical < -.1f)
            {
                if (lastVertical < -2) { landAge=.10f;game.Burst(transform.position + Vector3.down * .6f, PixelArt.Cream, 5); }
                ClockMode = JumpClock.None; ClockRemaining = 0; game.PlayerAction(EncounterTrigger.Land, Body.position);
            }
            var velocity = Body.linearVelocity;
            float normalVertical = previousVerticalRate > 0 ? velocity.y / previousVerticalRate : suspendedVertical;
            if (jumpBuffer > 0 && coyote > 0)
            {
                normalVertical = jumpSpeed; jumpBuffer = 0; coyote = 0; Grounded = false;
                game.PlaySound(SoundCue.Jump); game.PlayerAction(EncounterTrigger.Jump, Body.position);
            }
            if (ClockMode == JumpClock.Crawl) normalVertical = Mathf.Min(normalVertical, 4);
            float verticalRate = ClockMode == JumpClock.Crawl ? .3f : ClockMode == JumpClock.Slow ? .32f : ClockMode == JumpClock.Hang ? 0 : ClockMode == JumpClock.Rush ? 1.15f : 1;
            float timeRate = game.MovementRate(Body.position);
            timeRate *= ClockMode == JumpClock.Crawl ? .45f : ClockMode == JumpClock.Slow ? .45f : ClockMode == JumpClock.Rush ? 1.9f : 1;
            float smooth=Grounded ? .055f : .075f;
            if(MoveInput*velocity.x < 0 || Mathf.Abs(MoveInput)<.1f) smooth=.045f;
            smooth*=75/Mathf.Max(1,acceleration);
            velocity.x = Mathf.SmoothDamp(velocity.x, MoveInput * runSpeed * timeRate, ref horizontalEase, smooth, Mathf.Infinity, Time.fixedDeltaTime);
            if(Mathf.Abs(MoveInput)<.1f && Mathf.Abs(velocity.x)<.04f)velocity.x=0;
            if (!JumpHeld && normalVertical > 4.5f && verticalRate > 0) normalVertical = Mathf.MoveTowards(normalVertical,4.5f,90*Time.fixedDeltaTime*verticalRate);
            suspendedVertical = Mathf.Max(normalVertical, -23);
            velocity.y = suspendedVertical * verticalRate;
            Body.gravityScale = (normalVertical < 0 ? 4.4f : 3f) * verticalRate * verticalRate;
            if (ClockMode == JumpClock.Crawl) Body.gravityScale = (normalVertical < 0 ? 4.4f : 3f) * verticalRate;
            previousVerticalRate = verticalRate;
            Body.linearVelocity = velocity;
            lastVertical=velocity.y;history[historyIndex]=Body.position;historyIndex=(historyIndex+1)%history.Length;
            var chamber = game.ChamberAt(Body.position);
            if (Body.position.y < (chamber != null ? chamber.floor - 6 : -5)) game.Die("THE GAP WAS NOT A SHORTCUT.");
        }

        public void ResetAt(Vector2 position)
        {
            // Teleport both representations while collisions are suspended. Interpolated visuals must
            // never make the fall check see the previous pit position on the respawn frame.
            Body.simulated = false; box.enabled = false; Body.position = position; transform.position = position;
            Body.linearVelocity = Vector2.zero; Body.angularVelocity = 0; Body.gravityScale = 3.3f;
            jumpBuffer = 0; coyote = 0; walkTime = 0; lastFootDust = 0; Grounded = false;horizontalEase=0;landAge=0;lastVertical=0;
            for(int i=0;i<history.Length;i++)history[i]=position;historyIndex=0;
            ClockMode = JumpClock.None; ClockRemaining = 0; previousVerticalRate = 1; suspendedVertical = 0;
            Body.simulated = true; box.enabled = true;
        }
        public void SuspendForDeath() { Body.linearVelocity = Vector2.zero; box.enabled = false; Body.simulated = false; }
        public void AlterJump(JumpClock mode, float duration) { ClockMode = mode; ClockRemaining = duration; }
        public Vector2 PastPosition(float seconds) => history[(historyIndex-Mathf.Clamp(Mathf.RoundToInt(seconds/Time.fixedDeltaTime),1,history.Length-1)+history.Length)%history.Length];

    }
}
