using System.Collections.Generic;
using UnityEngine;
namespace NooMiBetter {
 public sealed class MapWorkshop : MonoBehaviour {
  private readonly List<ObstacleDefinition> items=new List<ObstacleDefinition>();
  private readonly List<GameObject> spawned=new List<GameObject>();
  public bool Active {get;private set;}
  public int Count {get{return items.Count;}}
  public void Toggle(){Active=!Active;}
  public void AddObstacle(){
   if(!Active||items.Count>=300)return;
   float x=Random.Range(-2.5f,2.5f);
   Vector3 scale=new Vector3(Random.Range(.35f,.9f),Random.Range(.25f,.8f),.45f);
   var data=new ObstacleDefinition{position=new Vector3(x,-1.225f+scale.y*.5f,Random.Range(-1.5f,1.5f)),scale=scale,color=new Color(Random.value,Random.value,Random.value)};
   items.Add(data);Spawn(data);
  }
  private void Spawn(ObstacleDefinition data){
   var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name="Workshop Obstacle";
   go.transform.position=data.position;go.transform.localScale=data.scale;
   var renderer=go.GetComponent<Renderer>();renderer.material=new Material(Shader.Find("Standard")){color=data.color};
   spawned.Add(go);
  }
  public void SaveMap(){WorkshopSave.Save("quickbuild",items);}
  public void LoadMap(){
   ClearMap();
   var saved=WorkshopSave.Load("quickbuild");
   foreach(var item in saved){items.Add(item);Spawn(item);}
  }
  public void ClearMap(){
   foreach(var go in spawned)if(go)Destroy(go);
   spawned.Clear();items.Clear();
  }
 }
}