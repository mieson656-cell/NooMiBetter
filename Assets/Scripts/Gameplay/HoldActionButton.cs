using UnityEngine;
using UnityEngine.EventSystems;
namespace NooMiBetter {
 public sealed class HoldActionButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler {
  public enum HoldAction { Pump, Tuck }
  public RagdollController gymnast;
  public HoldAction action;
  public float direction=1f;
  private bool held;
  public void OnPointerDown(PointerEventData eventData){
   held=true;
   if(action==HoldAction.Tuck&&gymnast)gymnast.SetTucked(true);
  }
  public void OnPointerUp(PointerEventData eventData){StopHold();}
  public void OnPointerExit(PointerEventData eventData){StopHold();}
  private void Update(){
   if(!held||!gymnast)return;
   if(action==HoldAction.Pump)gymnast.Pump(direction);
  }
  private void StopHold(){
   held=false;
   if(action==HoldAction.Tuck&&gymnast)gymnast.SetTucked(false);
  }
  private void OnDisable(){StopHold();}
 }
}