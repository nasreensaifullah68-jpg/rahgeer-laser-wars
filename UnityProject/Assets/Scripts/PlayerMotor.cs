using UnityEngine;
namespace Rahgeer.LaserWars {
 public sealed class PlayerMotor : MonoBehaviour {
  [SerializeField] CharacterController controller; [SerializeField] Transform cameraPivot;
  [SerializeField] float moveSpeed=4.5f, lookSensitivity=.12f, gravity=-18f;
  Vector2 moveInput, lookInput; float verticalVelocity;
  void Awake(){if(controller==null) controller=GetComponent<CharacterController>();}\n  public void Initialize(CharacterController c, Transform pivot){controller=c;cameraPivot=pivot;}
  public void SetMoveInput(Vector2 v)=>moveInput=Vector2.ClampMagnitude(v,1f);
  public void SetLookInput(Vector2 v)=>lookInput=v;
  void Update(){
   if(controller==null)return;
   transform.Rotate(Vector3.up,lookInput.x*lookSensitivity,Space.World);
   if(cameraPivot!=null){var e=cameraPivot.localEulerAngles; float pitch=Mathf.Clamp(Mathf.DeltaAngle(0,e.x)-lookInput.y*lookSensitivity,-75f,75f);cameraPivot.localRotation=Quaternion.Euler(pitch,0,0);}
   lookInput=Vector2.zero;
   if(controller.isGrounded&&verticalVelocity<0)verticalVelocity=-2f;
   verticalVelocity+=gravity*Time.deltaTime;
   Vector3 v=(transform.right*moveInput.x+transform.forward*moveInput.y)*moveSpeed;v.y=verticalVelocity;
   controller.Move(v*Time.deltaTime);
  }
 }
}