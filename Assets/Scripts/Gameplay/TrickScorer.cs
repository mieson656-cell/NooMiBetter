using UnityEngine;
namespace NooMiBetter {
 public enum LandingGrade { Rough, Clean, Perfect }
 public static class TrickScorer {
  public static int Calculate(float flightSeconds,float rotationDegrees,float impactSpeed,out LandingGrade grade){
   float rotations=Mathf.Clamp(rotationDegrees/360f,0f,4f);
   if(impactSpeed<3.2f && flightSeconds>=.8f && rotations>=.65f){grade=LandingGrade.Perfect;return 100+Mathf.RoundToInt(rotations*100f);}
   if(impactSpeed<6f && flightSeconds>=.45f){grade=LandingGrade.Clean;return 45+Mathf.RoundToInt(rotations*45f);}
   grade=LandingGrade.Rough;return 10;
  }
 }
}