using UnityEngine;using UnityEngine.Events;
namespace Rahgeer.LaserWars {
 // RC is earned-only in this prototype. Real-money checkout is not implemented.
 public sealed class RahgeerWallet:MonoBehaviour {
  const string Key="RahgeerLaserWars.RC";public UnityEvent<int> OnBalanceChanged;public int Balance{get;private set;}
  void Awake(){Balance=Mathf.Max(0,PlayerPrefs.GetInt(Key,0));OnBalanceChanged?.Invoke(Balance);}
  public void Award(int amount){if(amount<=0)return;Balance=(int)Mathf.Min(2000000000L,(long)Balance+amount);Save();}
  public bool TrySpend(int amount){if(amount<=0||Balance<amount)return false;Balance-=amount;Save();return true;}
  void Save(){PlayerPrefs.SetInt(Key,Balance);PlayerPrefs.Save();OnBalanceChanged?.Invoke(Balance);}
 }
}