using UnityEngine;using UnityEngine.Events;
namespace Rahgeer.LaserWars {
 public enum CrateRewardType{Alloy,EnergyCell,Circuit,Crystal,OutfitToken}
 [System.Serializable] public struct CrateReward{public CrateRewardType type;public int amount;}
 public sealed class RahgeerCrate:MonoBehaviour {
  [SerializeField] int openCost=100;[SerializeField] RahgeerWallet wallet;public UnityEvent<CrateReward> OnRewardGranted;
  public int OpenCost=>openCost;
  public bool TryOpen(){
   if(wallet==null||!wallet.TrySpend(openCost))return false;
   int roll=Random.Range(0,100);CrateReward reward;
   if(roll<45)reward=new CrateReward{type=CrateRewardType.Alloy,amount=5};
   else if(roll<75)reward=new CrateReward{type=CrateRewardType.EnergyCell,amount=3};
   else if(roll<92)reward=new CrateReward{type=CrateRewardType.Circuit,amount=2};
   else if(roll<98)reward=new CrateReward{type=CrateRewardType.Crystal,amount=1};
   else reward=new CrateReward{type=CrateRewardType.OutfitToken,amount=1};
   OnRewardGranted?.Invoke(reward);return true;
  }
 }
}