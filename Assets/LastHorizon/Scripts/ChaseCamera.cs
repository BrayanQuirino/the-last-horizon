using UnityEngine;
namespace LastHorizon {
    public sealed class ChaseCamera : MonoBehaviour {
        public Transform target;
        int mode;
        Camera cam;
        public void NextView() { mode=(mode+1)%4; }
        void Awake() { cam=GetComponent<Camera>(); }
        void LateUpdate() {
            if (!target) return;
            Vector3 offset = mode==0 ? new Vector3(0,2.65f,-6.3f) : mode==1 ? new Vector3(0,4.1f,-9.2f) : mode==2 ? new Vector3(0,1.0f,1.3f) : new Vector3(0,1.12f,.35f);
            Vector3 wanted = target.TransformPoint(offset);
            bool outside = mode < 2;
            transform.position = outside ? Vector3.Lerp(transform.position,wanted,1-Mathf.Exp(-12*Time.deltaTime)) : wanted;
            var look = Quaternion.LookRotation(target.TransformPoint(new Vector3(0,1.03f,18))-transform.position);
            transform.rotation = outside ? Quaternion.Slerp(transform.rotation,look,1-Mathf.Exp(-15*Time.deltaTime)) : look;
            cam.fieldOfView=outside ? 65 : 72;
        }
    }
}
