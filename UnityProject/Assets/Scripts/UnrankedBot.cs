using UnityEngine;
namespace Rahgeer.LaserWars
{
    // Offline practice AI. It awards only local practice score; no progression currencies.
    public sealed class UnrankedBot : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private CharacterController controller;
        [SerializeField] private float moveSpeed=2.6f,fireRange=18f,fireCooldown=1.1f,turnSpeed=160f;
        [SerializeField] private int virtualDamage=5;
        private float nextFire,nextWander;
        private Vector3 wanderTarget;

        private void Awake(){if(controller==null)controller=GetComponent<CharacterController>();}
        public void Initialize(Transform target,CharacterController cc,MatchDifficulty level)
        {
            player=target;controller=cc;
            moveSpeed=level==MatchDifficulty.Easy?1.7f:level==MatchDifficulty.Hard?3.6f:2.6f;
            fireCooldown=level==MatchDifficulty.Easy?1.8f:level==MatchDifficulty.Hard?.75f:1.1f;
            virtualDamage=level==MatchDifficulty.Easy?3:level==MatchDifficulty.Hard?8:5;
            PickWanderTarget();
        }
        private void PickWanderTarget()
        {
            Vector2 p=Random.insideUnitCircle*12f;
            wanderTarget=new Vector3(p.x,transform.position.y,p.y);
            nextWander=Time.time+Random.Range(2f,4.5f);
        }
        private void Update()
        {
            if(player==null||controller==null)return;
            Vector3 toPlayer=player.position-transform.position;toPlayer.y=0;
            bool canSee=toPlayer.magnitude<fireRange;
            Vector3 moveDirection;
            if(canSee)
            {
                moveDirection=toPlayer.normalized;
                Quaternion face=Quaternion.LookRotation(moveDirection);
                transform.rotation=Quaternion.RotateTowards(transform.rotation,face,turnSpeed*Time.deltaTime);
                if(toPlayer.magnitude<fireRange*.8f && Time.time>=nextFire)
                {
                    Vector3 origin=transform.position+Vector3.up*.8f;
                    Vector3 aim=player.position+Vector3.up*1.1f;
                    if(!Physics.Linecast(origin,aim))
                    {
                        nextFire=Time.time+fireCooldown;
                        PlayerHealth hp=player.GetComponentInParent<PlayerHealth>();
                        if(hp!=null)hp.TakeDamage(virtualDamage);
                    }
                }
            }
            else
            {
                if(Time.time>=nextWander || Vector3.Distance(transform.position,wanderTarget)<1.2f)PickWanderTarget();
                Vector3 toWander=wanderTarget-transform.position;toWander.y=0;
                moveDirection=toWander.sqrMagnitude>.1f?toWander.normalized:transform.forward;
                transform.rotation=Quaternion.RotateTowards(transform.rotation,Quaternion.LookRotation(moveDirection),turnSpeed*Time.deltaTime);
            }
            controller.Move(moveDirection*moveSpeed*Time.deltaTime);
        }
    }
}