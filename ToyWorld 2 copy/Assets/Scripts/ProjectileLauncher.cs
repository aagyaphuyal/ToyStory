using UnityEngine;

public class ProjectileLauncher : MonoBehaviour
{
    [SerializeField] private Rigidbody projectileRigidBody;
    [SerializeField] private float projectilePower = 20f; // much smaller
    [SerializeField] private GameObject muzzle;
    [SerializeField] private float COOLDOWN_TIME = 0.5f;

    private float coolDown = 0f;

    void Update()
    {
        if (coolDown <= 0f)
        {
            ShootProjectile();
            coolDown = COOLDOWN_TIME;
        }
        else
        {
            coolDown -= Time.deltaTime;
        }
    }

    void ShootProjectile()
    {
        Rigidbody aInstance = Instantiate(projectileRigidBody,
            muzzle.transform.position, muzzle.transform.rotation);

        Vector3 forward = muzzle.transform.forward;
        aInstance.AddForce(forward * projectilePower, ForceMode.Impulse);

        Destroy(aInstance.gameObject, 8f);
    }
}
