using UnityEngine; using UnityEngine.Events;
namespace Rahgeer.LaserWars {
 public sealed class LaserWeapon:MonoBehaviour {
  [SerializeField] Camera aimCamera; [SerializeField] float range=60f,fireInterval=.22f; [SerializeField] int damage=20; [SerializeField] LayerMask hitMask=~0;
  public UnityEvent OnFired,OnHit; float nextFireTime;\n  public void Initialize(Camera cam){aimCamera=cam;}
  public void Fire(){
   if(Time.time<nextFireTime)return;nextFireTime=Time.time+fireInterval;
   if(aimCamera==null)aimCamera=Camera.main;if(aimCamera==null)return;OnFired?.Invoke();
   if(Physics.Raycast(aimCamera.transform.position,aimCamera.transform.forward,out RaycastHit hit,range,hitMask)){
    var health=hit.collider.GetComponentInParent<PlayerHealth>();if(health!=null){health.TakeDamage(damage);OnHit?.Invoke();}
   }
  }
 }
}