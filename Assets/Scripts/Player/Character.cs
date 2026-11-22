using UnityEngine;

public enum CombatState
{
    IDLE,
    
    ATK,
}

public class Character : MonoBehaviour
{
    [HideInInspector] public CombatState state;
    

}
