using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
using Unity.Cinemachine;


public class PlayerShoot : MonoBehaviour
{

    PlayerControls playercontrols;         
    [SerializeField]private Transform locationPoint;
    [SerializeField]private GameObject Bullet_prefab;
    [SerializeField] private Animator anim;
    [SerializeField] private Transform SpawnPoint;
    [SerializeField] private CinemachineImpulseSource impulseSource;
    bool canShoot = true;
    Projectile bullet;
    

    private void Awake()
    {
        playercontrols = new PlayerControls();
        impulseSource = GetComponent<CinemachineImpulseSource>();
        
    }

    private void OnEnable()
    {
        playercontrols.Enable();
        playercontrols.Shoot.Shoot.performed += OnShoot;
    }

    private void OnDisable()
    {
        playercontrols.Disable();
        playercontrols.Shoot.Shoot.performed -= OnShoot;
    }

    private void OnShoot(InputAction.CallbackContext ctx)
    {
        if(!canShoot)
        return;

       Shoot();
    } 


    private void Shoot()
    {
        Vector2 mouse = Camera.main.ScreenToWorldPoint(Input.mousePosition); 

        GameObject newbullet =  Instantiate(Bullet_prefab, locationPoint.position, SpawnPoint.rotation);
        Projectile projectile = newbullet.GetComponent<Projectile>();
        impulseSource.GenerateImpulse();
        projectile.SetTarget(mouse);
        canShoot = false;

        StartCoroutine(TimeGap());
    }

    private IEnumerator TimeGap()
    {
        yield return new WaitForSeconds(0.3f);

        canShoot = true;
    }
}