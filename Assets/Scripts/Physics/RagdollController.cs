using System.Collections.Generic;
using UnityEngine;

namespace NooMiBetter
{
    public sealed class RagdollController : MonoBehaviour
    {
        public Rigidbody Torso { get; private set; }
        public Rigidbody LeftHand { get; private set; }
        public Rigidbody RightHand { get; private set; }
        public bool IsAttached { get; private set; }
        public bool IsLeftAttached { get; private set; } = true;
        public bool IsRightAttached { get; private set; } = true;
        public bool IsTucked { get; private set; }
        private Rigidbody leftBarAnchor;
        private Rigidbody rightBarAnchor;
        private readonly List<Rigidbody> parts = new List<Rigidbody>();
        private readonly List<ConfigurableJoint> handJoints = new List<ConfigurableJoint>();
        private Vector3[] startPositions;
        private Quaternion[] startRotations;
        private Vector3 startTorsoPosition;

        public void Build(Vector3 origin, Transform parent, Material material)
        {
            if (Torso != null) return;
            leftBarAnchor = CreateBarAnchor("Left Bar Anchor", new Vector3(-.5f, 1.45f, 0), parent);
            rightBarAnchor = CreateBarAnchor("Right Bar Anchor", new Vector3(.5f, 1.45f, 0), parent);
            Torso = Part("Torso", PrimitiveType.Capsule, origin, new Vector3(.34f,.52f,.24f), 2.2f, material);
            var head = Part("Head", PrimitiveType.Sphere, origin + Vector3.up*.72f, new Vector3(.25f,.25f,.25f), .45f, material);
            Link(Torso, head, origin + Vector3.up*.48f, new Vector3(25,25,25));
            var leftUpperArm = Part("Left Upper Arm", PrimitiveType.Capsule, origin + new Vector3(-.38f,.25f,0), new Vector3(.16f,.36f,.16f), .55f, material);
            leftUpperArm.rotation=Quaternion.Euler(0,0,90);
            var leftForearm = Part("Left Forearm", PrimitiveType.Capsule, origin + new Vector3(-.48f,.68f,0), new Vector3(.13f,.32f,.13f), .4f, material);
            leftForearm.rotation=Quaternion.Euler(0,0,90);
            LeftHand = Part("Left Hand", PrimitiveType.Sphere, origin + new Vector3(-.5f,1.20f,0), new Vector3(.17f,.17f,.17f), .2f, material);
            var rightUpperArm = Part("Right Upper Arm", PrimitiveType.Capsule, origin + new Vector3(.38f,.25f,0), new Vector3(.16f,.36f,.16f), .55f, material);
            rightUpperArm.rotation=Quaternion.Euler(0,0,-90);
            var rightForearm = Part("Right Forearm", PrimitiveType.Capsule, origin + new Vector3(.48f,.68f,0), new Vector3(.13f,.32f,.13f), .4f, material);
            rightForearm.rotation=Quaternion.Euler(0,0,-90);
            RightHand = Part("Right Hand", PrimitiveType.Sphere, origin + new Vector3(.5f,1.20f,0), new Vector3(.17f,.17f,.17f), .2f, material);
            Link(Torso,leftUpperArm,origin+new Vector3(-.25f,.43f,0),new Vector3(80,80,45));
            Link(leftUpperArm,leftForearm,origin+new Vector3(-.43f,.48f,0),new Vector3(110,10,10));
            Link(leftForearm,LeftHand,origin+new Vector3(-.5f,.88f,0),new Vector3(60,60,60));
            Link(Torso,rightUpperArm,origin+new Vector3(.25f,.43f,0),new Vector3(80,80,45));
            Link(rightUpperArm,rightForearm,origin+new Vector3(.43f,.48f,0),new Vector3(110,10,10));
            Link(rightForearm,RightHand,origin+new Vector3(.5f,.88f,0),new Vector3(60,60,60));
            var leftThigh=Part("Left Thigh",PrimitiveType.Capsule,origin+new Vector3(-.16f,-.55f,0),new Vector3(.2f,.42f,.2f),.9f,material);
            var leftShin=Part("Left Shin",PrimitiveType.Capsule,origin+new Vector3(-.16f,-1.02f,0),new Vector3(.15f,.42f,.15f),.65f,material);
            var rightThigh=Part("Right Thigh",PrimitiveType.Capsule,origin+new Vector3(.16f,-.55f,0),new Vector3(.2f,.42f,.2f),.9f,material);
            var rightShin=Part("Right Shin",PrimitiveType.Capsule,origin+new Vector3(.16f,-1.02f,0),new Vector3(.15f,.42f,.15f),.65f,material);
            var leftFoot=Part("Left Foot",PrimitiveType.Cube,origin+new Vector3(-.16f,-1.35f,-.08f),new Vector3(.2f,.12f,.36f),.25f,material);
            var rightFoot=Part("Right Foot",PrimitiveType.Cube,origin+new Vector3(.16f,-1.35f,-.08f),new Vector3(.2f,.12f,.36f),.25f,material);
            Link(Torso,leftThigh,origin+new Vector3(-.16f,-.28f,0),new Vector3(55,45,30));
            Link(leftThigh,leftShin,origin+new Vector3(-.16f,-.78f,0),new Vector3(120,10,10));
            Link(Torso,rightThigh,origin+new Vector3(.16f,-.28f,0),new Vector3(55,45,30));
            Link(rightThigh,rightShin,origin+new Vector3(.16f,-.78f,0),new Vector3(120,10,10));
            Link(leftShin,leftFoot,origin+new Vector3(-.16f,-1.27f,-.08f),new Vector3(35,25,25));
            Link(rightShin,rightFoot,origin+new Vector3(.16f,-1.27f,-.08f),new Vector3(35,25,25));
            AttachHands();
            startTorsoPosition=Torso.position;
            startPositions=new Vector3[parts.Count];startRotations=new Quaternion[parts.Count];
            for(int i=0;i<parts.Count;i++){startPositions[i]=parts[i].position;startRotations[i]=parts[i].rotation;}
        }

        private Rigidbody Part(string name, PrimitiveType type, Vector3 position, Vector3 scale, float mass, Material material)
        {
            var go=GameObject.CreatePrimitive(type);go.name=name;go.transform.position=position;go.transform.localScale=scale;
            go.GetComponent<Renderer>().material=material;
            var collider=go.GetComponent<Collider>();
            foreach(var existing in parts){var other=existing.GetComponent<Collider>();if(collider && other)Physics.IgnoreCollision(collider,other,true);}
            var rb=go.AddComponent<Rigidbody>();rb.mass=mass;rb.interpolation=RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode=CollisionDetectionMode.Continuous;
            parts.Add(rb);return rb;
        }
        private void Link(Rigidbody a,Rigidbody b,Vector3 worldAnchor,Vector3 limits)
        {
            var joint=b.gameObject.AddComponent<ConfigurableJoint>();joint.connectedBody=a;joint.autoConfigureConnectedAnchor=false;
            joint.anchor=b.transform.InverseTransformPoint(worldAnchor);joint.connectedAnchor=a.transform.InverseTransformPoint(worldAnchor);
            joint.xMotion=joint.yMotion=joint.zMotion=ConfigurableJointMotion.Locked;
            joint.angularXMotion=joint.angularYMotion=joint.angularZMotion=ConfigurableJointMotion.Limited;
            joint.lowAngularXLimit=new SoftJointLimit{limit=-limits.x};
            joint.highAngularXLimit=new SoftJointLimit{limit=limits.x};
            joint.angularYLimit=new SoftJointLimit{limit=limits.y};joint.angularZLimit=new SoftJointLimit{limit=limits.z};
            joint.enablePreprocessing=false;
        }
        private void AttachHands()
        {
            Attach(LeftHand);Attach(RightHand);IsAttached=true;
        }
        private Rigidbody CreateBarAnchor(string anchorName, Vector3 position, Transform parent)
        {
            var anchorObject = new GameObject(anchorName);
            anchorObject.transform.position = position;
            anchorObject.transform.SetParent(parent, true);
            var anchor = anchorObject.AddComponent<Rigidbody>();
            anchor.isKinematic = true;
            return anchor;
        }
        private void Attach(Rigidbody hand)
        {
            bool isLeft = hand == LeftHand;
            Rigidbody anchorBody = isLeft ? leftBarAnchor : rightBarAnchor;
            var joint=hand.gameObject.AddComponent<ConfigurableJoint>();joint.connectedBody=anchorBody;
            joint.autoConfigureConnectedAnchor=false;joint.anchor=Vector3.zero;
            joint.connectedAnchor=hand.transform.position-anchorBody.position;
            joint.xMotion=joint.yMotion=joint.zMotion=ConfigurableJointMotion.Limited;
            joint.linearLimit=new SoftJointLimit{limit=.12f};
            joint.angularXMotion=joint.angularYMotion=joint.angularZMotion=ConfigurableJointMotion.Free;
            handJoints.Add(joint);
        }
        public void Release()
        {
            foreach(var joint in handJoints) if(joint) {
                joint.connectedBody=null;
                joint.xMotion=joint.yMotion=joint.zMotion=ConfigurableJointMotion.Free;
            }
            IsAttached=false;IsLeftAttached=false;IsRightAttached=false;
        }
        public void Grab()
        {
            SetHandAttached(true,true);
            foreach(var rb in parts){rb.velocity=Vector3.zero;rb.angularVelocity=Vector3.zero;}
        }

        public void SetHandAttached(bool left,bool right)
        {
            ConfigureHand(0,left);ConfigureHand(1,right);
            IsLeftAttached=left;IsRightAttached=right;IsAttached=left||right;
        }
        private void ConfigureHand(int index,bool attached)
        {
            if(index<0||index>=handJoints.Count)return;
            var joint=handJoints[index];if(!joint)return;
            Rigidbody anchorBody = index == 0 ? leftBarAnchor : rightBarAnchor;
            if(attached){
                joint.connectedBody=anchorBody;joint.anchor=Vector3.zero;
                joint.connectedAnchor=joint.transform.position-anchorBody.position;
                joint.xMotion=joint.yMotion=joint.zMotion=ConfigurableJointMotion.Limited;
                joint.linearLimit=new SoftJointLimit{limit=.12f};
            }else{
                joint.connectedBody=null;
                joint.xMotion=joint.yMotion=joint.zMotion=ConfigurableJointMotion.Free;
            }
        }
        public void GrabLeft(){SetHandAttached(true,IsRightAttached);}
        public void GrabRight(){SetHandAttached(IsLeftAttached,true);}
        public void ReleaseLeft(){SetHandAttached(false,IsRightAttached);}
        public void ReleaseRight(){SetHandAttached(IsLeftAttached,false);}
        public void SetTucked(bool value){IsTucked=value;}
        public void Bounce(float impulse){foreach(var rb in parts)rb.AddForce(Vector3.up*impulse,ForceMode.VelocityChange);}
        public void Pump(float direction)
        {
            if(!IsAttached||Torso==null)return;
            float input=Mathf.Clamp(direction,-1f,1f);
            float angular=Vector3.Dot(Torso.angularVelocity,Vector3.forward);
            float assist=Mathf.Clamp(3.5f-Mathf.Abs(angular),.5f,3.5f);
            Vector3 torque=Vector3.forward*(input*5.5f+Mathf.Sign(input==0?1:input)*assist*.35f);
            foreach(var rb in parts)rb.AddTorque(torque*(rb==Torso?1f:.12f),ForceMode.Acceleration);
        }
        public void ApplyTrick(float direction,float strength=9f)
        {
            if(!Torso)return;
            float sign=Mathf.Sign(direction==0?1:direction);
            Torso.AddTorque(Vector3.forward*sign*strength,ForceMode.Impulse);
            Torso.AddForce(Vector3.up*1.1f,ForceMode.Impulse);
            foreach(var rb in parts)if(rb!=Torso)rb.AddTorque(Vector3.forward*sign*strength*.12f,ForceMode.Impulse);
        }
        private void FixedUpdate()
        {
            if(!IsTucked||Torso==null)return;
            Vector3 chest=Torso.worldCenterOfMass;
            foreach(var rb in parts)if(rb.name.Contains("Thigh"))rb.AddForce((chest-rb.worldCenterOfMass).normalized*5f,ForceMode.Acceleration);
            foreach(var rb in parts)if(rb.name.Contains("Shin"))rb.AddForce((chest-rb.worldCenterOfMass).normalized*2.5f,ForceMode.Acceleration);
        }

        public void SetMaterial(Material material)
        {
            foreach(var rb in parts){var renderer=rb.GetComponent<Renderer>();if(renderer)renderer.material=material;}
        }
        public void AddTrickImpulse(float torque)
        {
            foreach(var rb in parts) rb.AddTorque(Vector3.forward*torque*(rb==Torso?1f:.15f),ForceMode.Impulse);
            Torso.AddForce(Vector3.up*1.8f,ForceMode.Impulse);
        }
        public void ResetBody(Vector3 origin)
        {
            Release();
            Vector3 delta=origin-startTorsoPosition;
            if(leftBarAnchor)leftBarAnchor.position=new Vector3(-.5f,1.45f,0);
            if(rightBarAnchor)rightBarAnchor.position=new Vector3(.5f,1.45f,0);
            for(int i=0;i<parts.Count;i++){
                var rb=parts[i];rb.velocity=Vector3.zero;rb.angularVelocity=Vector3.zero;
                rb.position=startPositions[i]+delta;rb.rotation=startRotations[i];
            }
            Physics.SyncTransforms();
            Grab();
        }
        public void SetParallelBarsMode(bool enabled)
        {
            if(!enabled){ResetBody(new Vector3(0,.25f,0));return;}
            Release();
            Quaternion turn=Quaternion.Euler(0,90f,0);
            Vector3 target=new Vector3(0,.25f,2.7f);
            for(int i=0;i<parts.Count;i++){
                Rigidbody rb=parts[i];
                rb.velocity=Vector3.zero;rb.angularVelocity=Vector3.zero;
                rb.position=target+turn*(startPositions[i]-startTorsoPosition);
                rb.rotation=turn*startRotations[i];
            }
            if(leftBarAnchor)leftBarAnchor.position=new Vector3(0,1.45f,3.3f);
            if(rightBarAnchor)rightBarAnchor.position=new Vector3(0,1.45f,2.1f);
            Physics.SyncTransforms();
            Grab();
        }

        public void ResetBodyFree(Vector3 origin)
        {
            Release();SetTucked(false);
            Vector3 delta=origin-startTorsoPosition;
            for(int i=0;i<parts.Count;i++){
                var rb=parts[i];rb.velocity=Vector3.zero;rb.angularVelocity=Vector3.zero;
                rb.position=startPositions[i]+delta;rb.rotation=startRotations[i];
            }
            Physics.SyncTransforms();
        }
        public float LowestY
        {
            get { float y=float.MaxValue;foreach(var rb in parts) y=Mathf.Min(y,rb.position.y);return y; }
        }
        public float LowestPartVerticalSpeed { get { float y=float.MaxValue; Rigidbody lowest=null; foreach(var rb in parts) if(rb.position.y<y){y=rb.position.y;lowest=rb;} return lowest?Mathf.Abs(lowest.velocity.y):0f; } }
        public float AngularSpeed { get { return Torso ? Torso.angularVelocity.magnitude : 0f; } }
        public Vector3 Position { get { return Torso ? Torso.position : Vector3.zero; } }
        public Rigidbody[] GetBodies() { return parts.ToArray(); }
    }
}
