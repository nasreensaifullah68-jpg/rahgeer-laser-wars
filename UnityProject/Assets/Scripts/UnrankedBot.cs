using UnityEngine;
namespace Rahgeer.LaserWars {
 // Offline practice opponent. No rank, XP, RC, materials or crate rewards are granted.
 public sealed class UnrankedBot:MonoBehaviour {
  [SerializeField] Transform player;[SerializeField] CharacterController controller;
  [SerializeField] float moveSpeed=2.6f,fireRange=18f,fireCooldown=1.1f,turnSpeed=160f;
  [SerializeField] int virtualDamage=5;[SerializeField] LayerMask obstacleMask=~0;
  float nextFire;Vector3 wanderTarget;float nextWander;
  void Awake(){if(controller==null)controller=GetComponent<CharacterController>();}
  void Update(){
   if(player==null)return;
   Vector3 flat=player.position-transform.position;flat.y=0;
   if(flat.magnitude>fireRange*.8f){
    Vector3 dir=flat.normalized;Quaternion target=Quaternion.LookRotation(dir);
    transform.rotation=Quaternion.RotateTowards(transform.rotation,target,turnSpeed*Time.deltaTime);
    if(controller!=null)controller.Move(transform.forward*moveSpeed*Time.deltaTime);
   } else {
    Vector3 aim=player.position+Vector3.up*1.1f;
    Vector3 origin=transform.position+Vector3.up*1.2f;
    if(Time.time>=nextFire && !Physics.Linecast(origin,aim,obstacleMask)){
     nextFire=Time.time+fireCooldown;
     // Only damage the player's in-game health component.
     var hp=player.GetComponentInParent<PlayerHealth>();if(hp!=null)hp.TakeDamage(virtualDamage);
    }
   }
   if(Time.time>=nextWander){nextWander=Time.time+Random.Range(2f,5f);Vector2 p=Random.insideUnitCircle*5f;wanderTarget=transform.position+new Vector3(p.x,0,p.y);}
  }
 }
}