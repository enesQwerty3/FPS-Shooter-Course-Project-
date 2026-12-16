using UnityEngine;
using StarterAssets;
using UnityEditor.Build;

public abstract class Weapon : MonoBehaviour
{
    //weapon state enum
    public enum WeaponState
    {
        Dropped,
        Equipped,
        Aiming,
        Shooting,
        InCooldown,
        Reloading
    }

    //weapon properties
    public Player weaponEquippedByPlayer { get; private set; }
    public int weaponID { get; protected set; } = 0;
    protected float weaponRange { get; set; } = 0f;
    protected int weaponDamage { get; set; } = 0;
    protected int magSize{  get; set; } = 0;
    protected float weaponShootCooldown { get; set; } = 1f;
    [field: SerializeField]
    public WeaponState weaponState { get; set; } = WeaponState.Dropped;
    WeaponState previousState { get; set; }
    protected Rigidbody rb;
    protected SphereCollider takeWeaponCollider;
    public Vector3 weaponPositionOffset { get; protected set; } = Vector3.zero; //add to ActiveWeaponGO
    public Vector3 weaponZoomInPositionOffset { get; protected set; }
    GameObject WeaponModel;
    string currentRifleModelLayer;

    //particle system
    protected ParticleSystem muzzleFlash;

    //animation
    [SerializeField] protected Animator animator;
    protected const string IDLE_TRIGGER = "Idle"; 
    protected const string SHOOT_TRIGGER = "Shoot";
    protected const string RELOAD_TRIGGER = "Reload";
    protected const string AIM_TRIGGER = "Aim";

    //audio
    protected AudioSource audioSource;

    //tags
    protected const string ROBOT_TAG = "Robot";

    //names
    const string WEAPON_MODEL_STRING  = "Modal/Weapon";

    //layers
    const string ENEMY_LAYER_STRING = "Enemy";
    const string WEAPON_LAYER_STRING = "Weapon";
    const string DEFAULT_LAYER_STRING = "Default";

    //class properties

    public float cooldownTimer { get; private set; } = 0f;
    public bool startWeaponCooldown { get; private set; } = false;
    public bool canShoot { get; private set; } = true;
    public int ammoAmount { get; set; } = 0;  //should be on player not weapon! (change)

    protected virtual void Awake()
    {
        muzzleFlash = GetComponentInChildren<ParticleSystem>();
        rb = GetComponent<Rigidbody>();
        takeWeaponCollider = GetComponentInChildren<SphereCollider>();
        audioSource = GetComponent<AudioSource>();
        currentRifleModelLayer = LayerMask.LayerToName(gameObject.layer);
        WeaponModel = gameObject.transform.Find(WEAPON_MODEL_STRING).gameObject;
        SetWeaponProperties();
    }

    protected virtual void Start()
    {
        //Initialize();
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        ControlWeaponAnimation();
        CheckWeaponShootCooldown();
    }
    
    //abstract methods
    protected abstract void SetWeaponProperties();

    protected abstract void PlayShootSfx();

    //particle system methods
    protected void PlayMuzzleFlash(){
        muzzleFlash.Play();
    }
    
    //animation methods
    protected void ControlWeaponAnimation(){
        switch(weaponState){
            case (WeaponState.Equipped):
            {
                PlayIdleAnimation();
                animator.enabled = true;
                break;
            }
            case (WeaponState.Dropped):
            {
                animator.enabled = false;
                break;
            }

            case (WeaponState.Aiming):
                //play aiming animation
                PlayAimAnimation();
                break;

            case (WeaponState.Shooting):
                //play shooting animation
                PlayShootAnimation();
                break;

            case (WeaponState.Reloading):

                break;

            case (WeaponState.InCooldown):
                
                break;
            
            default:
            {
                //animator.enabled = false;
                break;
            }
        }

    }

    void PlayIdleAnimation()
    {
        animator.SetTrigger(IDLE_TRIGGER);
    }

    void PlayShootAnimation(){
        animator.SetTrigger(SHOOT_TRIGGER);
    }

    void PlayAimAnimation(){
        animator.SetTrigger(AIM_TRIGGER);
    }

    //weeapon function methods
    protected virtual void Shoot(){
        previousState = weaponState;    // previousState = weaponState -> to prevent a animation bug
        weaponState = WeaponState.Shooting;
        RaycastHit hit;
        Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, weaponRange, LayerMask.GetMask(ENEMY_LAYER_STRING));
        PlayMuzzleFlash();
        SetAmmoAmount(-1);
        startWeaponCooldown = true; //start weapon cooldown
        //end of shoot

        if (hit.collider == null)
            return;
        GameObject hitObject = hit.collider.gameObject;
        //Debug.Log(hit.collider.name);   //print hit object name

        //type of hit enemy
        switch (hitObject.tag)
        {
            case (ROBOT_TAG):
                hitObject.GetComponent<Robot>().TakeDamage(weaponDamage, weaponEquippedByPlayer); //damage enemy
                break;

            default:
                break;
        }
    }

    protected virtual void Equip(Player equippedPlayer)
    {
        weaponEquippedByPlayer = equippedPlayer;
        weaponState = WeaponState.Equipped;
        rb.linearVelocity = Vector3.zero;   //stop previous physics movement
        rb.angularVelocity = Vector3.zero;  //
        rb.useGravity = false;
        rb.isKinematic = true;
        takeWeaponCollider.enabled = false;
        currentRifleModelLayer = WEAPON_LAYER_STRING;
        WeaponModel.layer = LayerMask.NameToLayer(WEAPON_LAYER_STRING);  //change rifle layer to the weapon layer for rendering it in weapon camera to prevent wall clipping
    }

    protected virtual void Drop()
    {
        weaponState = WeaponState.Dropped;
        rb.useGravity = true;
        rb.isKinematic = false;
        takeWeaponCollider.enabled = true;
        currentRifleModelLayer = DEFAULT_LAYER_STRING;
        WeaponModel.layer = LayerMask.NameToLayer(DEFAULT_LAYER_STRING); //change layer to default not to see weapon through walls
    }

    protected virtual void Reload() //not finish yet
    {
        weaponState = WeaponState.Reloading;
        SetAmmoAmount(magSize);
    }

    //private methods
    void Initialize(){
        //initialize game objects like capsule collider, set rigidbpdy constraits and set gravity instead prefab definiton.
    }

    void CheckWeaponShootCooldown(){
        if (startWeaponCooldown) {
            cooldownTimer += Time.deltaTime;
            if (cooldownTimer >= weaponShootCooldown)
            {
                canShoot = true;
                cooldownTimer = 0f;
                startWeaponCooldown = false;
                weaponState = previousState;
            }

            else{
                canShoot = false;
                weaponState= WeaponState.InCooldown;
            }
        }
    }

    void SetAmmoAmount(int value) {
        ammoAmount = ammoAmount + value < 0 ? ammoAmount = 0 : ammoAmount + value; //don't let ammo amount to be lower than 0 and more than magSize
    }


    //public methods
    public void PlayerShoot() {
        if (canShoot && ammoAmount > 0) //checking ammo when starting shooting
        {
            Shoot();
        }
    }

    public void PlayerEquip(Player equippedPlayer){
        Equip(equippedPlayer);
    }

    public void PlayerDrop(){
        Drop();
    }
}
