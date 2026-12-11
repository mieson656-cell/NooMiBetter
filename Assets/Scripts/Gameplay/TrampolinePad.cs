using UnityEngine;
namespace NooMiBetter {
 public sealed class TrampolinePad : MonoBehaviour {
  public RagdollController gymnast;
  public float bounceImpulse=7.5f;
  private float nextBounce;
  private void OnCollisionEnter(Collision collision){
   if(!gymnast||Time.time<nextBounce||collision.rigidbody==null)return;
   if(collision.rigidbody.name.Contains("Foot")||collision.rigidbody.name.Contains("Shin")){
    nextBounce=Time.time+.7f;
    float impact=Mathf.Abs(collision.relativeVelocity.y);
    gymnast.Bounce(Mathf.Clamp(bounceImpulse+impact*.4f,6f,12f));
   }
  }
 }
}