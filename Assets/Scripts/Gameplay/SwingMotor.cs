using UnityEngine;
using System;
namespace NooMiBetter {
 public sealed class SwingMotor : MonoBehaviour {
  public RagdollController gymnast;
  public event Action OnReleased;
  private bool wasAttached=true;
  private bool keyboardTuck;
  public void PumpForward(){if(gymnast)gymnast.Pump(1f);}
  public void PumpBackward(){if(gymnast)gymnast.Pump(-1f);}
  public void SetTuck(bool value){if(gymnast)gymnast.SetTucked(value);}
  public void FlipForward(){if(gymnast)gymnast.ApplyTrick(1f);}
  public void FlipBackward(){if(gymnast)gymnast.ApplyTrick(-1f);}
  private void Update(){
   if(!gymnast)return;
   if(Input.GetKey(KeyCode.Space))gymnast.Pump(1f);
   bool tuckPressed=Input.GetKey(KeyCode.LeftShift)||Input.GetKey(KeyCode.RightShift);
   if(tuckPressed&&!keyboardTuck)gymnast.SetTucked(true);
   else if(!tuckPressed&&keyboardTuck)gymnast.SetTucked(false);
   keyboardTuck=tuckPressed;
   if(Input.GetKeyDown(KeyCode.Q))gymnast.ApplyTrick(-1f);
   if(Input.GetKeyDown(KeyCode.E))gymnast.ApplyTrick(1f);
   if(Input.GetKeyDown(KeyCode.A))gymnast.ReleaseLeft();
   if(Input.GetKeyDown(KeyCode.D))gymnast.ReleaseRight();
   if(Input.GetKeyDown(KeyCode.Z))gymnast.GrabLeft();
   if(Input.GetKeyDown(KeyCode.C))gymnast.GrabRight();
   bool attached=gymnast.IsAttached;
   if(wasAttached&&!attached&&OnReleased!=null)OnReleased();
   wasAttached=attached;
  }
 }
}