using System.Collections;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.ProBuilder.MeshOperations;
using static Weapon;

public class Player : MonoBehaviour
{
    //-------------Weapon Handler Objects-------------
    //player state
    public enum PlayerState
    {
        Idle,
        EquippedWeapon,
        ShootingWeapon,
        AimingWeapon,
        ReloadingWeapon
    }
    [field: SerializeField]
    public PlayerState playerState { get; private set; } = PlayerState.Idle;
    PlayerState previousState { get; set; }
    
    //game start weapon
    [SerializeField] GameObject StartWeaponGO; //prefab
    
    //active weapon placeholder
    [SerializeField] GameObject ActiveWeaponGO { set; get; }  //prefab
    
    //active weapon
    public Weapon ActiveWeapon { private set;  get; }
    [field: SerializeField]
    [SerializeField] GameObject CurrentWeaponGO { set; get; }   //prefab
    GameObject aimZoomInPos;
    GameObject aimZoomOutPos;
    //-------------Weapon Handler Objects-------------

    //camera 
    CinemachineVirtualCamera cinemachineCamera;

    //Player Input
    InputActionMap playerActionMap;
    const string SHOOT_IA_STRING = "Shoot";
    const string AIM_IA_STRING = "Aim";
    const string EQUIP_IA_STRING = "Equip";
    const string DROP_IA_STRING = "Drop";

    //player properties
    const float equipWeaponRange = 200f;    //change it to a real value!
    const float zoomInFov = 30f;
    const float zoomOutFov = 60f;
  
    [SerializeField] float aimSpeed = 10f;
    Coroutine AimZoomInCoroutine;
    Coroutine AimZoomOutCoroutine;
    Coroutine AimZoomInCameraCoroutine;
    Coroutine AimZoomOutCameraCoroutine;

    //tags
    const string AIM_ZOOM_IN_TAG = "AimZoomInPos";
    const string AIM_ZOOM_OUT_TAG = "AimZoomOutPos";
    const string FOV_CAMERA_TAG = "FOV Camera";
    const string ACTIVEWEAPON_GO_TAG_STATIC = "ActiveWeapon";

    //layer 
    const string WEAPON_LAYER_STRING = "Weapon";
    

    void Awake()
    {
        SetWeaponHandlerObjects();
    }

    void Start()
    {
        if (StartWeaponGO)   //if start wepon object selected from editor start with that weapon
            SetStartWeapon();
        SetPlayerState(PlayerState.Idle);   //seting initial player state at start
}

    // Update is called once per frame
    void Update()
    {
        
    }

    //set defined objects in awake
    void SetWeaponHandlerObjects(){
        aimZoomInPos = GameObject.FindGameObjectWithTag(AIM_ZOOM_IN_TAG);
        aimZoomOutPos = GameObject.FindGameObjectWithTag(AIM_ZOOM_OUT_TAG);
        ActiveWeaponGO = GameObject.FindGameObjectWithTag(ACTIVEWEAPON_GO_TAG_STATIC);
        cinemachineCamera = GameObject.FindGameObjectWithTag(FOV_CAMERA_TAG).GetComponent<CinemachineVirtualCamera>();
        playerActionMap = GetComponent<PlayerInput>().actions.FindActionMap("Player");
    }

    //input functions
    void OnShoot(InputValue context)    //press and release button
    {
        ShootWeapon(context.isPressed);
    }

    void OnAim(InputValue context)  //press and release button
    {
        AimWeapon(context.isPressed);
    }


    void OnEquip(InputValue context){   //press only button
        //if (context.isPressed){
            
        //}
        EquipWeapon();
    }

    void OnDrop(InputValue context){    //press only button
        //if (context.isPressed){
        //}
        DropWeapon();
    }

    //weapon functions
    void SetStartWeapon(){//add activeweapon position offset to active weapon game object
        Transform ActiveWeaponGOTransform = ActiveWeaponGO.transform;
        CurrentWeaponGO = Instantiate(StartWeaponGO, ActiveWeaponGOTransform.localPosition, ActiveWeaponGOTransform.rotation, ActiveWeaponGOTransform);
        ActiveWeapon = CurrentWeaponGO.GetComponent<Weapon>();
        ActiveWeapon.PlayerEquip();
        SetActiveWeaponGOOffset();  
        playerState = PlayerState.EquippedWeapon;
    }

    public void ShootWeapon(bool shoot){

        if (CurrentWeaponGO && ActiveWeapon && shoot)   //start shoot if left mouse pressed
        {
            SetPlayerState(PlayerState.ShootingWeapon); //change player state
            ActiveWeapon.PlayerShoot();
        }

        else if (CurrentWeaponGO && ActiveWeapon && !shoot) //end shoot if left mouse released
        {
            SetPlayerState(previousState);  //set player state to previous state
        }
    }


    public void EquipWeapon(){
        //return if a weapon equipped
        if (CurrentWeaponGO && ActiveWeapon)
            return;
        // ray cast to equip dropped weapon
        RaycastHit hit;
        Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, equipWeaponRange, LayerMask.NameToLayer(WEAPON_LAYER_STRING));
        Weapon equipingWeapon = hit.collider.gameObject.GetComponentInParent<Weapon>();
        //return if raycast hit something else
        if (equipingWeapon == null) 
        {
            return;
        }
      
        //set current weapons game object
        CurrentWeaponGO = equipingWeapon.gameObject;
        //set current weapon to Active weapons child
        CurrentWeaponGO.transform.SetParent(ActiveWeaponGO.transform, false);   
        //reset equiping weeapons transform
        ResetTransform(CurrentWeaponGO);
        //set active weapon
        ActiveWeapon = equipingWeapon;
        ActiveWeapon.PlayerEquip();
        //set player state
        SetPlayerState(PlayerState.EquippedWeapon); 
        //set active weapon offset
        ResetActiveWeaponGOPosition();  //reset previous weappons position offset from active weapon game object to prevent offset bugs
        SetActiveWeaponGOOffset();   //add weapon position offset to active weapon game object for different weapons
    }

    public void DropWeapon(){
        if (!CurrentWeaponGO && !ActiveWeapon || playerState != PlayerState.EquippedWeapon)
            return;

        CurrentWeaponGO.transform.SetParent(null, true);
        CurrentWeaponGO = null;
        ActiveWeapon.PlayerDrop();
        //reset active weapon game object position to undo weapon offset
        ResetActiveWeaponGOPosition();
        ActiveWeapon = null;
        SetPlayerState(PlayerState.Idle); //Change player state to initial state
    }

    public void AimWeapon(bool takeAim){
        if (CurrentWeaponGO && ActiveWeapon && playerState != PlayerState.ShootingWeapon && takeAim) //!= WeaponState.Shooting -> to prevent a animation bug
        {
            DisableInputAction(SHOOT_IA_STRING);    //disable shoot input to prevent interference
            AimZoomIn();
            ActiveWeapon.weaponState = WeaponState.Aiming;
            SetPlayerState(PlayerState.AimingWeapon);
            EnableInputAction(SHOOT_IA_STRING); //enable shoot inpu
        }

        else if (CurrentWeaponGO && ActiveWeapon && playerState == PlayerState.AimingWeapon  || playerState == PlayerState.ShootingWeapon && previousState == PlayerState.AimingWeapon && !takeAim) //if last state isn't aiming means player was shooting. Check if only zoom out after aiming
        {
            DisableInputAction(SHOOT_IA_STRING);
            AimZoomOut();
            ActiveWeapon.weaponState = WeaponState.Equipped;
            SetPlayerState(PlayerState.EquippedWeapon);
            EnableInputAction(SHOOT_IA_STRING);
        }
    }

    //coroutines
    IEnumerator AimToTarget(Vector3 targetPosition)
    {
        while (Vector3.Distance(ActiveWeaponGO.transform.localPosition, targetPosition) > 0.01f)
        {
            ActiveWeaponGO.transform.localPosition = Vector3.Lerp(
            ActiveWeaponGO.transform.localPosition,
            targetPosition,
            Time.fixedDeltaTime * aimSpeed
            );

            if (Vector3.Distance(ActiveWeaponGO.transform.localPosition, targetPosition) <= 0.01f)
            {
                ActiveWeaponGO.transform.localPosition = targetPosition;
                yield break;
            }

            yield return new WaitForFixedUpdate();
        }
    }

    IEnumerator ZoomCamera(float zoomAmount){
        while (cinemachineCamera.m_Lens.FieldOfView != zoomAmount)
        {

            cinemachineCamera.m_Lens.FieldOfView = Mathf.Lerp(
            cinemachineCamera.m_Lens.FieldOfView,
            zoomAmount, 
            Time.fixedDeltaTime * aimSpeed
            );

            float diff = cinemachineCamera.m_Lens.FieldOfView - zoomAmount < 0 ? (cinemachineCamera.m_Lens.FieldOfView - zoomAmount) * -1 : (cinemachineCamera.m_Lens.FieldOfView - zoomAmount) * 1;
            if (diff <= 0.1f){
                cinemachineCamera.m_Lens.FieldOfView = zoomAmount;
                yield break;
            }

            yield return new WaitForFixedUpdate();
        }
    }

    //private functions
    void ResetTransform(GameObject GO)
    {
        if (!GO)
            return;

        GO.transform.localPosition = Vector3.zero;
        GO.transform.localRotation = Quaternion.identity;
        GO.transform.localScale = Vector3.one;
    }

    void ResetActiveWeaponGOPosition(){
        ActiveWeaponGO.transform.localPosition = aimZoomOutPos.transform.localPosition;
    }

    void SetActiveWeaponGOOffset(){
        if(!ActiveWeaponGO && !ActiveWeapon)
            return;
        ActiveWeaponGO.transform.localPosition += ActiveWeapon.weaponPositionOffset;
    }

    void AimZoomIn(){
        if (AimZoomOutCoroutine != null)
            StopCoroutine(AimZoomOutCoroutine);

        if (AimZoomOutCameraCoroutine != null)
            StopCoroutine(AimZoomOutCameraCoroutine);


        AimZoomInCoroutine = StartCoroutine(AimToTarget(aimZoomInPos.transform.localPosition));
        AimZoomInCameraCoroutine = StartCoroutine(ZoomCamera(zoomInFov));

    }

    void AimZoomOut(){
        if (AimZoomInCoroutine != null)
            StopCoroutine(AimZoomInCoroutine);

        if (AimZoomInCameraCoroutine != null)
            StopCoroutine(AimZoomInCameraCoroutine);


        AimZoomOutCoroutine = StartCoroutine(AimToTarget(aimZoomOutPos.transform.localPosition + ActiveWeapon.weaponPositionOffset));   //add weapon position offset to zoom out pos to zoom out correct pos
        AimZoomOutCameraCoroutine = StartCoroutine(ZoomCamera(zoomOutFov));
    }

    void SetPlayerState(PlayerState ps){
        previousState = playerState;    //playerState should be defined at the propert seection
        playerState = ps;   

        if(previousState == playerState && ActiveWeapon && ActiveWeaponGO){
            previousState = PlayerState.EquippedWeapon;
        }
    }

    void EnableInputAction(string INPUT_ACTION_STRING)
    {
        playerActionMap.FindAction(INPUT_ACTION_STRING).Enable();
    }

    void DisableInputAction(string INPUT_ACTION_STRING)
    {
        playerActionMap.FindAction(INPUT_ACTION_STRING).Disable();
    }
}
