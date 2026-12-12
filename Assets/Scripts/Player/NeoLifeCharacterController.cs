using UnityEngine;
using System;
namespace NeoLife.Player {
 public enum AstraForm { Human, Snake, Dragon }
 [RequireComponent(typeof(CharacterController))]
 public class NeoLifeCharacterController : MonoBehaviour {
  [SerializeField] private Transform cameraTransform;
  [SerializeField] private float humanSpeed=4.5f, snakeSpeed=2.8f, dragonSpeed=6.5f, jumpHeight=1.4f, gravity=-22f, rotationSpeed=12f, dragonVerticalSpeed=4f;
  [SerializeField] private AstraForm currentForm=AstraForm.Human;
  private CharacterController cc; private Vector2 moveInput; private float verticalVelocity, ascendInput; private bool jumpRequested;
  public AstraForm CurrentForm => currentForm;
  public event Action<AstraForm> FormChanged;
  private void Awake(){ cc=GetComponent<CharacterController>(); if(cameraTransform==null && Camera.main!=null) cameraTransform=Camera.main.transform; ApplyFormCapsule(); }
  private void Update(){ ReadKeyboard(); MoveCharacter(); }
  public void SetMoveInput(Vector2 value)=>moveInput=Vector2.ClampMagnitude(value,1f);
  public void SetAscendInput(float value)=>ascendInput=Mathf.Clamp(value,-1f,1f);
  public void RequestJump()=>jumpRequested=true;
  public void SetForm(AstraForm form){ if(currentForm==form)return; currentForm=form; verticalVelocity=0f; ApplyFormCapsule(); FormChanged?.Invoke(currentForm); }
  public void SetHumanForm()=>SetForm(AstraForm.Human);
  public void SetSnakeForm()=>SetForm(AstraForm.Snake);
  public void SetDragonForm()=>SetForm(AstraForm.Dragon);
  private void ReadKeyboard(){
#if UNITY_EDITOR || UNITY_STANDALONE
   moveInput=new Vector2(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical"));
   if(Input.GetButtonDown("Jump"))jumpRequested=true;
   if(currentForm==AstraForm.Dragon)ascendInput=(Input.GetKey(KeyCode.Space)?1f:0f)-(Input.GetKey(KeyCode.LeftControl)?1f:0f);
#endif
  }
  private void MoveCharacter(){
   Vector3 forward=cameraTransform!=null?cameraTransform.forward:Vector3.forward;
   Vector3 right=cameraTransform!=null?cameraTransform.right:Vector3.right; forward.y=0; right.y=0; forward.Normalize(); right.Normalize();
   Vector3 planar=forward*moveInput.y+right*moveInput.x; if(planar.sqrMagnitude>1f)planar.Normalize();
   float speed=currentForm==AstraForm.Snake?snakeSpeed:currentForm==AstraForm.Dragon?dragonSpeed:humanSpeed;
   if(planar.sqrMagnitude>0.001f){ Quaternion rot=Quaternion.LookRotation(planar,Vector3.up); transform.rotation=Quaternion.Slerp(transform.rotation,rot,rotationSpeed*Time.deltaTime); }
   if(currentForm==AstraForm.Dragon) verticalVelocity=ascendInput*dragonVerticalSpeed;
   else { if(cc.isGrounded&&verticalVelocity<0)verticalVelocity=-2f; if(jumpRequested&&currentForm==AstraForm.Human&&cc.isGrounded)verticalVelocity=Mathf.Sqrt(jumpHeight*-2f*gravity); verticalVelocity+=gravity*Time.deltaTime; }
   jumpRequested=false; cc.Move((planar*speed+Vector3.up*verticalVelocity)*Time.deltaTime);
  }
  private void ApplyFormCapsule(){
   if(cc==null)return;
   if(currentForm==AstraForm.Snake){cc.height=.65f;cc.radius=.42f;cc.center=new Vector3(0,.34f,0);}
   else {cc.height=1.8f;cc.radius=currentForm==AstraForm.Dragon?.5f:.38f;cc.center=new Vector3(0,.9f,0);}
  }
 }
}