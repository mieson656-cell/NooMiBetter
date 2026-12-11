using System.Collections.Generic;
using UnityEngine;
namespace NooMiBetter {
 public struct ReplayFrame {
  public float time;
  public Vector3[] positions;
  public Quaternion[] rotations;
 }
 public sealed class ReplayRecorder : MonoBehaviour {
  public Rigidbody target;
  public Rigidbody[] targets;
  public float sampleRate=20f;
  public float maxDurationSeconds=90f;
  private readonly List<ReplayFrame> frames=new List<ReplayFrame>();
  private bool recording;
  private bool[] previousKinematic;
  private Vector3[] previousVelocity,previousAngularVelocity;
  private float elapsed,nextSample;
  public IReadOnlyList<ReplayFrame> Frames {get{return frames;}}
  public bool IsRecording {get{return recording;}}
  private Rigidbody[] Bodies {get{return targets!=null&&targets.Length>0?targets:(target?new[]{target}:new Rigidbody[0]);}}
  public void Begin(){EndPlayback();frames.Clear();elapsed=0;nextSample=0;recording=true;enabled=true;}
  public void End(){recording=false;enabled=false;}
  private void Update(){
   if(!recording)return;
   elapsed+=Time.deltaTime;if(elapsed<nextSample)return;
   Rigidbody[] bodies=Bodies;
   var frame=new ReplayFrame{time=elapsed,positions=new Vector3[bodies.Length],rotations=new Quaternion[bodies.Length]};
   for(int i=0;i<bodies.Length;i++){if(!bodies[i])continue;frame.positions[i]=bodies[i].position;frame.rotations[i]=bodies[i].rotation;}
   frames.Add(frame);nextSample+=1f/Mathf.Clamp(sampleRate,1f,60f);
   if(frames.Count>=Mathf.CeilToInt(Mathf.Clamp(maxDurationSeconds,5f,180f)*Mathf.Clamp(sampleRate,1f,60f))){recording=false;enabled=false;}
  }
  public void BeginPlayback(){
   End();Rigidbody[] bodies=Bodies;
   previousKinematic=new bool[bodies.Length];previousVelocity=new Vector3[bodies.Length];previousAngularVelocity=new Vector3[bodies.Length];
   for(int i=0;i<bodies.Length;i++){
    if(!bodies[i])continue;
    previousKinematic[i]=bodies[i].isKinematic;previousVelocity[i]=bodies[i].velocity;previousAngularVelocity[i]=bodies[i].angularVelocity;bodies[i].isKinematic=true;
   }
   Physics.SyncTransforms();
  }
  public void ApplyFrame(int index){
   if(index<0||index>=frames.Count)return;
   Rigidbody[] bodies=Bodies;ReplayFrame frame=frames[index];int count=Mathf.Min(bodies.Length,frame.positions.Length);
   for(int i=0;i<count;i++){if(!bodies[i])continue;bodies[i].position=frame.positions[i];bodies[i].rotation=frame.rotations[i];}
   Physics.SyncTransforms();
  }
  public void EndPlayback(){
   if(previousKinematic==null)return;
   Rigidbody[] bodies=Bodies;
   for(int i=0;i<bodies.Length&&i<previousKinematic.Length;i++){
    if(!bodies[i])continue;bodies[i].isKinematic=previousKinematic[i];
    if(!previousKinematic[i]){bodies[i].velocity=previousVelocity[i];bodies[i].angularVelocity=previousAngularVelocity[i];}
   }
   previousKinematic=null;previousVelocity=null;previousAngularVelocity=null;Physics.SyncTransforms();
  }
 }
}