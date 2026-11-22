using System.Collections;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] Character owner;
    [SerializeField] GameObject hitEffectPrefab;
    [SerializeField] LayerMask hitLayer;
    [SerializeField] BoxCollider collider;

    public bool isMagical;
    public int damage = 1;

    void Start()
    {
        if(!owner) owner = transform.root.GetComponent<Character>();
        if(!collider) collider = transform.GetComponent<BoxCollider>();
    }


    void OnTriggerEnter(Collider other)
    {
        if(owner.state == CombatState.ATK)
        {
            if(other.tag == "Enemy")
            {
                Instantiate(hitEffectPrefab, other.ClosestPoint(transform.position), Quaternion.identity);
            }
        }
    }

}
