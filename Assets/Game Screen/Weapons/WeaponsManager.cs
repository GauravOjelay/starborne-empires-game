using UnityEngine;

public class WeaponsManager : MonoBehaviour
{
    public GameObject bulletPrefab;
    public GameObject missilePrefab;
    public Collider2D playerCollider;

    // General method for firing weapons
    // Passes timer by reference to change its actual value
    public void ManageWeaponFiring(ref float timer, float reloadRate, string weaponType, string entityTag, GameObject weaponPrefab, Vector2 position, Quaternion rotation, Collider2D collider, AudioSource audio)
    {
        // Keeps a timer to reload the weapon only when it's ready
        if (timer < reloadRate)
        {
            timer += Time.deltaTime;
        }

        else // When the entity can shoot
        {
            FireWeapon(weaponType, entityTag, weaponPrefab, position, rotation, collider, audio);
            timer = 0;
        }
    }



    public void FireWeapon(string weaponType, string entityTag, GameObject weaponPrefab, Vector2 position, Quaternion rotation, Collider2D collider, AudioSource audio)
    {
        // Instantiate the weapon with the position and rotation specified
        GameObject weapon = Instantiate(weaponPrefab, position, rotation);

        // Get the WeaponScript component of the weapon
        // Gets the weapon's data based on the entity it was fired from
        if (weaponType == "bullet")
        {
            BulletScript bulletScript = weapon.GetComponent<BulletScript>();
            bulletScript.GetData(entityTag);
        }
        else if (weaponType == "missile")
        {
            MissileScript missileScript = weapon.GetComponent<MissileScript>();
            missileScript.GetData(entityTag);
        }

        // If the entity has a collider
        if (collider != null)
        {
            // Get the collider component of the weapon
            Collider2D weaponCollider = weapon.GetComponent<Collider2D>();

            // Ignore collisions between the weapon and the collider which fired it
            Physics2D.IgnoreCollision(collider, weaponCollider, true);
        }

        // If the audio isn't null
        if (audio != null)
        {
            // Play the weapon's audio
            audio.Play();
        }
    }
}
