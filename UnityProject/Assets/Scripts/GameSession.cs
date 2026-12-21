using UnityEngine;
namespace Rahgeer.LaserWars {
 public enum MatchDifficulty{Easy,Normal,Hard}
 public sealed class GameSession:MonoBehaviour {
  public static GameSession Instance{get;private set;} [SerializeField] MatchDifficulty difficulty=MatchDifficulty.Normal;
  public float TargetSpeedMultiplier=>difficulty==MatchDifficulty.Easy?.8f:difficulty==MatchDifficulty.Hard?1.35f:1f;
  public float IncomingDamageMultiplier=>difficulty==MatchDifficulty.Easy?.8f:difficulty==MatchDifficulty.Hard?1.25f:1f;
  void Awake(){if(Instance!=null&&Instance!=this){Destroy(gameObject);return;}Instance=this;DontDestroyOnLoad(gameObject);}
  public void SetDifficulty(int value)=>difficulty=(MatchDifficulty)Mathf.Clamp(value,0,2);
 }
}