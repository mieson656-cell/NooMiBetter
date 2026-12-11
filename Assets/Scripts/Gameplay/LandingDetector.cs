using UnityEngine;
namespace NooMiBetter {
 public sealed class LandingDetector : MonoBehaviour {
  public RagdollController gymnast;
  public float matHeight=-1.12f;
  public bool HasLanded {get;private set;}
  public bool CheckLanding(){
   if(HasLanded||!gymnast||gymnast.IsAttached||gymnast.LowestY>matHeight)return false;
   HasLanded=true;return true;
  }
  public void Arm(){HasLanded=false;}
 }
}