using System.Collections;
using TMPro;
using Unity.Cinemachine;
using Unity.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.ProBuilder.MeshOperations;
using UnityEngine.UIElements;
using static Weapon;

public class WeaponHandler : MonoBehaviour
{
    //-------------Weapon Handler Objects-------------
    //player
    public Player player { get; private set; }
    //player state
    public enum WeaponHandlerState
    {
        Idle,
        EquippedWeapon,
        ShootingWeapon,
        AimingWeapon,
        ReloadingWeapon
    }
    [field: SerializeField]
    public WeaponHandlerState weaponHandlerState { get; private set; } = WeaponHandlerState.Idle;
    WeaponHandlerState previousState { get; set; }
    
    //game start weapon
    [SerializeField] GameObject StartWeaponGO; //prefab
    
    //active weapon placeholder
    [SerializeField] GameObject ActiveWeaponGO { set; get; }  //prefab

    [SerializeField] GameObject Capsule;

    //active weapon
    public Weapon ActiveWeapon { private set;  get; }
    [field: SerializeField]
    [SerializeField] GameObject CurrentWeaponGO { set; get; }   //prefab
    GameObject aimZoomInPos;
    GameObject aimZoomOutPos;
    //-------------Weapon Handler Objects-------------

    //cameras
    CinemachineVirtualCamera cinemachineCamera;
    Camera weaponCamera;

    //Player Input
    InputActionMap playerActionMap;
    const string SHOOT_IA_STRING = "Shoot";
    const string AIM_IA_STRING = "Aim";
    const string EQUIP_IA_STRING = "Equip";
    const string DROP_IA_STRING = "Drop";
    const string LEAN_L_STRING = "LeanLeft";
    const string LEAN_R_STRING = "LeanRight";

    //player properties
    const float equipWeaponRange = 200f;    //change it to a real value!
    const float zoomInFov = 30f;
    const float zoomOutFov = 60f;
    const float leanLeftAngle = 25f;
    const float leanRightAngle = -25f;

    [SerializeField] float aimSpeed = 7f;
    [SerializeField] float leanSpeed = 50f;
    
    //coroutines
    Coroutine AimZoomInCoroutine;
    Coroutine AimZoomOutCoroutine;
    Coroutine AimZoomInCameraCoroutine;
    Coroutine AimZoomOutCameraCoroutine;
    Coroutine LeanLeftCoroutine;
    Coroutine LeanRightCoroutine;
    Coroutine LeanResetCoroutine;

    //tags
    const string AIM_ZOOM_IN_TAG = "AimZoomInPos";
    const string AIM_ZOOM_OUT_TAG = "AimZoomOutPos";
    const string FOV_CAMERA_TAG = "FOV Camera";
    const string WEAPON_CAMERA_TAG = "WeaponCamera";
    const string ACTIVEWEAPON_GO_TAG_STATIC = "ActiveWeapon";
    const string CAPSULE_TAG = "PlayerCapsule";
    //layer 
    const string WEAPON_LAYER_STRING = "Weapon";    // (mot used)


    void Awake()
    {
        SetWeaponHandlerObjects();
    }

    void Start()
    {
        if (StartWeaponGO)   //if start wepon object selected from editor start with that weapon
            SetStartWeapon();
        SetWeaponHandlerState(WeaponHandlerState.Idle);   //seting initial player state at start
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
      
    }

    //set defined objects in awake
    void SetWeaponHandlerObjects(){
        player = GetComponent<Player>();
        aimZoomInPos = GameObject.FindGameObjectWithTag(AIM_ZOOM_IN_TAG);
        aimZoomOutPos = GameObject.FindGameObjectWithTag(AIM_ZOOM_OUT_TAG);
        ActiveWeaponGO = GameObject.FindGameObjectWithTag(ACTIVEWEAPON_GO_TAG_STATIC);
        cinemachineCamera = GameObject.FindGameObjectWithTag(FOV_CAMERA_TAG).GetComponent<CinemachineVirtualCamera>();
        weaponCamera = GameObject.FindGameObjectWithTag(WEAPON_CAMERA_TAG).GetComponent<Camera>();
        playerActionMap = GetComponent<PlayerInput>().actions.FindActionMap("Player");
        Capsule = GameObject.FindGameObjectWithTag(CAPSULE_TAG);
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
        EquipWeapon();
    }

    void OnDrop(InputValue context){    //press only button
        DropWeapon();
    }

    void OnLeanLeft(InputValue context) {
        if (context.isPressed){
            DisableInputAction(LEAN_R_STRING);
            LeanLeft();
        }

        else{
            EnableInputAction(LEAN_R_STRING);
            ResetLean();
        }
    }

    void OnLeanRight(InputValue context) {
        if (context.isPressed)
        {
            DisableInputAction(LEAN_L_STRING);
            LeanRight();
        }

        else
        {
            EnableInputAction(LEAN_L_STRING);
            ResetLean();
        }
    }

    //weapon functions
    void SetStartWeapon(){//add activeweapon position offset to active weapon game object
        Transform ActiveWeaponGOTransform = ActiveWeaponGO.transform;
        CurrentWeaponGO = Instantiate(StartWeaponGO, ActiveWeaponGOTransform.localPosition, ActiveWeaponGOTransform.rotation, ActiveWeaponGOTransform);
        ActiveWeapon = CurrentWeaponGO.GetComponent<Weapon>();
        ActiveWeapon.PlayerEquip(player);
        SetActiveWeaponGOOffset();  
        weaponHandlerState = WeaponHandlerState.EquippedWeapon;
    }

    public void ShootWeapon(bool shoot){

        if (CurrentWeaponGO && ActiveWeapon && shoot)   //start shoot if left mouse pressed
        {
            SetWeaponHandlerState(WeaponHandlerState.ShootingWeapon); //change player state
            ActiveWeapon.PlayerShoot();
        }

        else if (CurrentWeaponGO && ActiveWeapon && !shoot) //end shoot if left mouse released
        {
            SetWeaponHandlerState(previousState);  //set player state to previous state
        }
    }


    public void EquipWeapon(){
        //return if a weapon equipped
        if (CurrentWeaponGO && ActiveWeapon)
            return;
        // ray cast to equip dropped weapon
        RaycastHit hit;
        Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, equipWeaponRange);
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
        ActiveWeapon.PlayerEquip(player);
        //set player state
        SetWeaponHandlerState(WeaponHandlerState.EquippedWeapon); 
        //set active weapon offset
        ResetActiveWeaponGOPosition();  //reset previous weappons position offset from active weapon game object to prevent offset bugs
        SetActiveWeaponGOOffset();   //add weapon position offset to active weapon game object for different weapons
        SetAimZoomInGOOffset();
    }

    public void DropWeapon(){
        if (!CurrentWeaponGO && !ActiveWeapon || weaponHandlerState != WeaponHandlerState.EquippedWeapon)
            return;

        CurrentWeaponGO.transform.SetParent(null, true);
        CurrentWeaponGO = null;
        ActiveWeapon.PlayerDrop();
        //reset active weapon game object position to undo weapon offset
        ResetActiveWeaponGOPosition();
        ResetAimZoomInGOOffset();
        ActiveWeapon = null;
        SetWeaponHandlerState(WeaponHandlerState.Idle); //Change player state to initial state
    }

    public void AimWeapon(bool takeAim){
        if (CurrentWeaponGO && ActiveWeapon && weaponHandlerState != WeaponHandlerState.ShootingWeapon && takeAim) //!= WeaponState.Shooting -> to prevent a animation bug
        {
            DisableInputAction(SHOOT_IA_STRING);    //disable shoot input to prevent interference
            AimZoomIn();
            ActiveWeapon.weaponState = WeaponState.Aiming;
            SetWeaponHandlerState(WeaponHandlerState.AimingWeapon);
            EnableInputAction(SHOOT_IA_STRING); //enable shoot inpu
        }

        else if (CurrentWeaponGO && ActiveWeapon && weaponHandlerState == WeaponHandlerState.AimingWeapon  || weaponHandlerState == WeaponHandlerState.ShootingWeapon && previousState == WeaponHandlerState.AimingWeapon && !takeAim) //if last state isn't aiming means player was shooting. Check if only zoom out after aiming
        {
            DisableInputAction(SHOOT_IA_STRING);
            AimZoomOut();
            ActiveWeapon.weaponState = WeaponState.Equipped;
            SetWeaponHandlerState(WeaponHandlerState.EquippedWeapon);
            EnableInputAction(SHOOT_IA_STRING);
        }
    }

    //coroutines
    IEnumerator AimToTarget(Vector3 targetPosition)
    {
        while (Vector3.Distance(ActiveWeaponGO.transform.localPosition, targetPosition) > 0.001f)
        {
            ActiveWeaponGO.transform.localPosition = Vector3.Lerp(
            ActiveWeaponGO.transform.localPosition,
            targetPosition,
            Time.fixedDeltaTime * aimSpeed * 1.5f
            );

            if (Vector3.Distance(ActiveWeaponGO.transform.localPosition, targetPosition) < 0.001f)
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

            weaponCamera.fieldOfView = Mathf.Lerp(
            weaponCamera.fieldOfView,
            zoomAmount,
            Time.fixedDeltaTime * aimSpeed
            );

            float diff = cinemachineCamera.m_Lens.FieldOfView - zoomAmount < 0 ? (cinemachineCamera.m_Lens.FieldOfView - zoomAmount) * -1 : (cinemachineCamera.m_Lens.FieldOfView - zoomAmount) * 1;
            if (diff < 0.1f){
                cinemachineCamera.m_Lens.FieldOfView = zoomAmount;
                weaponCamera.fieldOfView = zoomAmount;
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

    void SetAimZoomInGOOffset(){
        if (!ActiveWeaponGO && !ActiveWeapon)
            return;
        aimZoomInPos.transform.localPosition += ActiveWeapon.weaponZoomInPositionOffset;

    }

    void ResetAimZoomInGOOffset(){
        if (!ActiveWeaponGO && !ActiveWeapon)
            return;
        aimZoomInPos.transform.localPosition -= ActiveWeapon.weaponZoomInPositionOffset;
    }

    void AimZoomIn(){
        if (AimZoomOutCoroutine != null)
            StopCoroutine(AimZoomOutCoroutine);

        if (AimZoomOutCameraCoroutine != null)
            StopCoroutine(AimZoomOutCameraCoroutine);

        //Vector3 target = aimZoomInPos.transform.localPosition + ActiveWeapon.weaponZoomInPositionOffset;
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

    IEnumerator Lean(float angle)
    {
        while (Mathf.Abs(Mathf.DeltaAngle(Capsule.transform.eulerAngles.z, angle)) > 1f)
        {
            
            float direction = 0f;
            
            if(angle > 0){
                direction = 1f;
            }

            else{
                direction = -1f;
            }

            float amount = direction * leanSpeed * Time.fixedDeltaTime;
            Capsule.transform.Rotate(Vector3.forward, amount);

            if (Mathf.Abs(Mathf.DeltaAngle(Capsule.transform.eulerAngles.z, angle)) <= 1f)
            {
                Capsule.transform.eulerAngles = new Vector3(
                                                            transform.eulerAngles.x,
                                                            transform.eulerAngles.y,
                                                            angle
                                                            );
                yield break;
            }

            yield return new WaitForFixedUpdate();
        }

    }

    IEnumerator eResetLean(float angle)
    {
        while (Mathf.Abs(Mathf.DeltaAngle(Capsule.transform.eulerAngles.z, angle)) > 1f)
        {
            Vector3 direction;
            float amount = leanSpeed * Time.fixedDeltaTime;
            if (Mathf.DeltaAngle(0, Capsule.transform.eulerAngles.z) > 0)   // check ig degree positive or negative
            {
                direction = Vector3.back;
            }

            else
            {
                direction = Vector3.forward;
            }
            
            Capsule.transform.Rotate(direction, amount);


            if (Mathf.Abs(Mathf.DeltaAngle(Capsule.transform.eulerAngles.z, angle)) <= 3f)
            {
                Capsule.transform.eulerAngles = new Vector3(
                                    transform.eulerAngles.x,
                                    transform.eulerAngles.y,
                                    angle
                                    );
                yield break;
            }

            yield return new WaitForFixedUpdate();
        }
    }

    void LeanLeft()
    {
        if (!ActiveWeapon && !CurrentWeaponGO) return;
        if (LeanLeftCoroutine != null) return;
        if (LeanResetCoroutine != null)
            StopCoroutine(LeanResetCoroutine);

        float leanAngle = leanLeftAngle;
        LeanLeftCoroutine = StartCoroutine(Lean(leanAngle));
    }

    void LeanRight()
    {
        if (!ActiveWeapon && !CurrentWeaponGO) return;
        if (LeanRightCoroutine != null) return;
        if (LeanResetCoroutine != null)
            StopCoroutine(LeanResetCoroutine);

        float leanAngle = leanRightAngle;
        LeanRightCoroutine = StartCoroutine(Lean(leanAngle));
    }

    void ResetLean()
    {
        if (LeanResetCoroutine != null) return;
        if(LeanLeftCoroutine != null){
            StopCoroutine(LeanLeftCoroutine);
            LeanLeftCoroutine = null;
        }

        else if (LeanRightCoroutine != null)
        {
            StopCoroutine(LeanRightCoroutine);
            LeanRightCoroutine = null;
        }

        float leanAngle = 0f;
        LeanResetCoroutine = StartCoroutine(eResetLean(leanAngle));
        LeanResetCoroutine = null;
    }


    void SetWeaponHandlerState(WeaponHandlerState ps){
        previousState = weaponHandlerState;    //weaponHandlerState should be defined at the propert seection
        weaponHandlerState = ps;   

        if(previousState == weaponHandlerState && ActiveWeapon && ActiveWeaponGO){
            previousState = WeaponHandlerState.EquippedWeapon;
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

    public void TakeAmmo(int amount){
        if (ActiveWeapon && CurrentWeaponGO)
        {
            ActiveWeapon.ammoAmount += amount;

        }
        
    }
}       
