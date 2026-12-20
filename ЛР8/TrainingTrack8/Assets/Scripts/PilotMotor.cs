using System;
using UnityEngine;
using UnityEngine.InputSystem;
namespace TrainingTrack8
{
 [RequireComponent(typeof(Rigidbody))]
 public sealed class PilotMotor:MonoBehaviour
 {
    [SerializeField]private LevelController level;
    [SerializeField]private float maximumSpeed=5f;
    [SerializeField]private float acceleration=15f;
    private Rigidbody body;private Vector2 move;
    public event Action BarrierHit;
    public float HorizontalSpeed{get{return body==null?0:new Vector2(body.linearVelocity.x,body.linearVelocity.z).magnitude;}}
    private void Awake()
    {
       body=GetComponent<Rigidbody>();
       if(GameSession.Instance!=null){maximumSpeed=GameSession.Instance.Settings.maximumSpeed;acceleration=GameSession.Instance.Settings.acceleration;}
    }
    private void Update(){move=level!=null&&level.CanMove?ReadMoveInput():Vector2.zero;}
    public Vector2 ReadMoveInput()
    {
       Keyboard keys=Keyboard.current;if(keys==null)return Vector2.zero;float x=0,z=0;
       if(keys.aKey.isPressed||keys.leftArrowKey.isPressed)x-=1;
       if(keys.dKey.isPressed||keys.rightArrowKey.isPressed)x+=1;
       if(keys.sKey.isPressed||keys.downArrowKey.isPressed)z-=1;
       if(keys.wKey.isPressed||keys.upArrowKey.isPressed)z+=1;
       return Vector2.ClampMagnitude(new Vector2(x,z),1f);
    }
    private void FixedUpdate(){if(level!=null&&level.CanMove)ApplyMovement(move);}
    public void ApplyMovement(Vector2 direction)
    {
       Vector3 target=new Vector3(direction.x,0,direction.y)*maximumSpeed;
       Vector3 current=new Vector3(body.linearVelocity.x,0,body.linearVelocity.z);
       Vector3 change=Vector3.ClampMagnitude((target-current)/Time.fixedDeltaTime,acceleration);
       body.AddForce(change,ForceMode.Acceleration);
    }
    private void OnCollisionEnter(Collision collision)
    {
       if(level==null||!level.CanMove)return;
       if(collision.collider.GetComponentInParent<Barrier>()!=null)BarrierHit?.Invoke();
    }
    public void StopMotion(){move=Vector2.zero;if(body!=null){body.linearVelocity=Vector3.zero;body.angularVelocity=Vector3.zero;}}
 }
}
