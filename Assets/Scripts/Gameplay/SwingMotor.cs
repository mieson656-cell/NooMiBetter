using UnityEngine;
namespace NooMiBetter {
 public sealed class SwingMotor : MonoBehaviour {
  public RagdollController gymnast;
  public void PumpForward(){if(gymnast)gymnast.Pump(1f);}
  public void PumpBackward(){if(gymnast)gymnast.Pump(-1f);}
  public void SetTuck(bool value){if(gymnast)gymnast.SetTucked(value);}
  public void FlipForward(){if(gymnast)gymnast.ApplyTrick(1f);}
  public void FlipBackward(){if(gymnast)gymnast.ApplyTrick(-1f);}
  private void Update(){
   if(!gymnast)return;
   if(Input.GetKey(KeyCode.Space))gymnast.Pump(1f);
   gymnast.SetTucked(Input.GetKey(KeyCode.LeftShift)||Input.GetKey(KeyCode.RightShift));
   if(Input.GetKeyDown(KeyCode.Q))gymnast.ApplyTrick(-1f);
   if(Input.GetKeyDown(KeyCode.E))gymnast.ApplyTrick(1f);
   if(Input.GetKeyDown(KeyCode.A))gymnast.ReleaseLeft();
   if(Input.GetKeyDown(KeyCode.D))gymnast.ReleaseRight();
   if(Input.GetKeyDown(KeyCode.Z))gymnast.GrabLeft();
   if(Input.GetKeyDown(KeyCode.C))gymnast.GrabRight();
  }
 }
}