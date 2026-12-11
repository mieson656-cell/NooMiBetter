using UnityEngine;
namespace NooMiBetter {
 public sealed class GymnastCameraRig : MonoBehaviour {
  public Transform target;
  public Vector3 offset=new Vector3(0f,2.1f,-7f);
  public float smooth=5f;
  private void LateUpdate(){
   if(!target)return;
   transform.position=Vector3.Lerp(transform.position,target.position+offset,Time.deltaTime*smooth);
   transform.LookAt(target.position+Vector3.up*.2f);
  }
 }
}