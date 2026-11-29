using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;

namespace Ezereal
{
    public class EzerealCarController : MonoBehaviour // This is the main system resposible for car control.
    {
        [Header("Ezereal References")]

        [SerializeField] EzerealLightController ezerealLightController;
        [SerializeField] EzerealSoundController ezerealSoundController;
        [SerializeField] EzerealWheelFrictionController ezerealWheelFrictionController;

        [Header("References")]

        public Rigidbody vehicleRB;
        public WheelCollider frontLeftWheelCollider;
        public WheelCollider frontRightWheelCollider;
        public WheelCollider rearLeftWheelCollider;
        public WheelCollider rearRightWheelCollider;
        WheelCollider[] wheels;

        [SerializeField] Transform frontLeftWheelMesh;
        [SerializeField] Transform frontRightWheelMesh;
        [SerializeField] Transform rearLeftWheelMesh;
        [SerializeField] Transform rearRightWheelMesh;

        [SerializeField] Transform steeringWheel;

        [SerializeField] TMP_Text currentGearTMP_UI;
        [SerializeField] TMP_Text currentGearTMP_Dashboard;

        [SerializeField] TMP_Text currentSpeedTMP_UI;
        [SerializeField] TMP_Text currentSpeedTMP_Dashboard;
        [SerializeField] Slider accelerationSlider;

        [Header("Settings")]
        public bool isStarted = true;

        public float maxForwardSpeed = 100f; // 100f default
        public float maxReverseSpeed = 30f; // 30f default
        public float horsePower = 1000f; // 100f0 default
        public float brakePower = 2000f; // 2000f default
        public float handbrakeForce = 3000f; // 3000f default
        public float maxSteerAngle = 30f; // 30f default
        public float steeringSpeed = 5f; // 0.5f default
        public float stopThreshold = 1f; // 1f default. At what speed car will make a full stop
        public float decelerationSpeed = 0.5f; // 0.5f default
        public float maxSteeringWheelRotation = 360f; // 360 for real steering wheel. 120 would be more suitable for racing.

        [Header("Drive Type")]
        public DriveTypes driveType = DriveTypes.RWD;

        [Header("Gearbox")]
        public AutomaticGears currentGear = AutomaticGears.Drive;

        [Header("Stats")]
        public float maxHP = 100;
        [SerializeField] float currentHP = 100;
        public float maxDP = 50f;
        [SerializeField] float currentDP = 50f;
        public float dpRestorePerSecond = 5f;
        public float maxFuel = 100f;
        [SerializeField] float currentFuel = 100f;
        public float driveFuelPerSecond = 0.5f;
        [SerializeField] bool isCarBroken = false;
        public float maxWeight = 100f;
        [SerializeField] float currentWeight = 0f;
        [Range(0.1f, 1f)] public float overweightSpeedMultiplier = 0.8f;
        [Range(0.3f, 1f)] public float accelAtMaxWeight = 0.7f;   // engine power at max weight
        [Range(0.3f, 1f)] public float brakeAtMaxWeight = 0.75f;  // brake power at max weight
        public bool isOverweight => currentWeight > maxWeight;

        float loadRatio => Mathf.Clamp01(currentWeight / maxWeight);
        float accelWeightFactor => Mathf.Lerp(1f, accelAtMaxWeight, loadRatio);
        float brakeWeightFactor => Mathf.Lerp(1f, brakeAtMaxWeight, loadRatio);

        [Header("Engine upgrade")]
        [SerializeField] float engineSpeedMultiplier = 1f;
        [SerializeField] float enginePowerMultiplier = 1f;
        public float engineMaxSpeed => maxForwardSpeed * engineSpeedMultiplier;
        // top speed based on weight
        public float effectiveMaxForwardSpeed =>
            isOverweight ? engineMaxSpeed * overweightSpeedMultiplier : engineMaxSpeed;

        [Header("Debug Info")]
        public bool stationary = true;
        [SerializeField] float currentSpeed = 0f;
        [SerializeField] float currentAccelerationValue = 0f;
        [SerializeField] float currentBrakeValue = 0f;
        [SerializeField] float currentHandbrakeValue = 0f;
        [SerializeField] float currentSteerAngle = 0f;
        [SerializeField] float targetSteerAngle = 0f;
        [SerializeField] float FrontLeftWheelRPM = 0f;
        [SerializeField] float FrontRightWheelRPM = 0f;
        [SerializeField] float RearLeftWheelRPM = 0f;
        [SerializeField] float RearRightWheelRPM = 0f;

        [SerializeField] float speedFactor = 0f; // Leave at zero. Responsible for smooth acceleration and near-top-speed slowdown.

        private void Awake()
        {
            currentFuel = maxFuel;
            currentHP = maxHP;
            currentDP = maxDP;
            wheels = new WheelCollider[]
            {
            frontLeftWheelCollider,
            frontRightWheelCollider,
            rearLeftWheelCollider,
            rearRightWheelCollider,
            };

            if (ezerealLightController == null)
            {
                Debug.LogWarning("EzerealLightController reference is missing. Ignore or attach one if you want to have light controls.");
            }

            if (ezerealSoundController == null)
            {
                Debug.LogWarning("EzerealSoundController reference is missing. Ignore or attach one if you want to have engine sounds.");
            }

            if (ezerealWheelFrictionController == null)
            {
                Debug.LogWarning("EzerealWheelFrictionController reference is missing. Ignore or attach one if you want to have friction controls.");
            }

            if (vehicleRB == null)
            {
                Debug.LogError("VehicleRB reference is missing for EzerealCarController!");
            }

            if (isStarted)
            {
                Debug.Log("Car is started.");

                if (ezerealLightController != null)
                {
                    ezerealLightController.MiscLightsOn();
                }

                if (ezerealSoundController != null)
                {
                    ezerealSoundController.TurnOnEngineSound();
                }
            }
        }

        public void ToggleEngine()
        {
            if (isStarted)
            {
                ShutDownEngine();
                return;
            }

            if (isCarBroken || currentFuel <= 0f)
            {
                return;
            }

            StartEngine();
        }

        void StartEngine()
        {
            isStarted = true;
            Debug.Log("Car started.");

            if (ezerealLightController != null) ezerealLightController.MiscLightsOn();
            if (ezerealSoundController != null) ezerealSoundController.TurnOnEngineSound();
        }

        void ShutDownEngine()
        {
            isStarted = false;
            Debug.Log("Car turned off");

            if (ezerealLightController != null) ezerealLightController.AllLightsOff();
            if (ezerealSoundController != null) ezerealSoundController.TurnOffEngineSound();

            frontLeftWheelCollider.motorTorque = 0;
            frontRightWheelCollider.motorTorque = 0;
            rearLeftWheelCollider.motorTorque = 0;
            rearRightWheelCollider.motorTorque = 0;
        }

        // void OnAccelerate(InputValue accelerationValue)
        // {
        //     currentAccelerationValue = accelerationValue.Get<float>();
        //     //Debug.Log("Acceleration: " + currentAccelerationValue.ToString());
        // }

        public void SetAcceleration(float v) => currentAccelerationValue = v;

        void Acceleration()
        {
            if (isStarted)
            {

                float availablePower = horsePower * accelWeightFactor * enginePowerMultiplier;

                if (currentGear == AutomaticGears.Drive)
                {

                    // Calculate how close the car is to top speed
                    // as a number from zero to one
                    speedFactor = Mathf.InverseLerp(0, effectiveMaxForwardSpeed, currentSpeed);

                    // Use that to calculate how much torque is available 
                    // (zero torque at top speed)
                    float currentMotorTorque = Mathf.Lerp(availablePower, 0, speedFactor);

                    if (currentAccelerationValue > 0f && currentSpeed < effectiveMaxForwardSpeed)
                    {
                        if (driveType == DriveTypes.RWD)
                        {
                            rearLeftWheelCollider.motorTorque = currentMotorTorque * currentAccelerationValue;
                            rearRightWheelCollider.motorTorque = currentMotorTorque * currentAccelerationValue;
                        }
                        else if (driveType == DriveTypes.FWD)
                        {
                            frontLeftWheelCollider.motorTorque = currentMotorTorque * currentAccelerationValue;
                            frontRightWheelCollider.motorTorque = currentMotorTorque * currentAccelerationValue;
                        }
                        else if (driveType == DriveTypes.AWD)
                        {
                            frontLeftWheelCollider.motorTorque = currentMotorTorque * currentAccelerationValue;
                            frontRightWheelCollider.motorTorque = currentMotorTorque * currentAccelerationValue;
                            rearLeftWheelCollider.motorTorque = currentMotorTorque * currentAccelerationValue;
                            rearRightWheelCollider.motorTorque = currentMotorTorque * currentAccelerationValue;
                        }
                    }
                    else
                    {
                        frontLeftWheelCollider.motorTorque = 0;
                        frontRightWheelCollider.motorTorque = 0;
                        rearLeftWheelCollider.motorTorque = 0;
                        rearRightWheelCollider.motorTorque = 0;
                    }
                }

                if (currentGear == AutomaticGears.Reverse)
                {
                    if (currentAccelerationValue > 0f && currentSpeed > -maxReverseSpeed)
                    {
                        currentAccelerationValue = 1; //Invert Acceleration value

                        if (driveType == DriveTypes.RWD)
                        {
                            rearLeftWheelCollider.motorTorque = -currentAccelerationValue * availablePower;
                            rearRightWheelCollider.motorTorque = -currentAccelerationValue * availablePower;
                        }
                        else if (driveType == DriveTypes.FWD)
                        {
                            frontLeftWheelCollider.motorTorque = -currentAccelerationValue * availablePower;
                            frontRightWheelCollider.motorTorque = -currentAccelerationValue * availablePower;
                        }
                        else if (driveType == DriveTypes.AWD)
                        {
                            frontLeftWheelCollider.motorTorque = -currentAccelerationValue * availablePower;
                            frontRightWheelCollider.motorTorque = -currentAccelerationValue * availablePower;
                            rearLeftWheelCollider.motorTorque = -currentAccelerationValue * availablePower;
                            rearRightWheelCollider.motorTorque = -currentAccelerationValue * availablePower;
                        }

                    }
                    else
                    {
                        frontLeftWheelCollider.motorTorque = 0;
                        frontRightWheelCollider.motorTorque = 0;
                        rearLeftWheelCollider.motorTorque = 0;
                        rearRightWheelCollider.motorTorque = 0;
                    }
                }

                UpdateAccelerationSlider();
            }
        }

        // void OnBrake(InputValue brakeValue)
        // {
        //     currentBrakeValue = brakeValue.Get<float>();
        //     //Debug.Log("Brake:" + currentBrakeValue.ToString());

        //     if (isStarted && ezerealLightController != null)
        //     {
        //         if (currentBrakeValue > 0)
        //         {
        //             ezerealLightController.BrakeLightsOn();
        //         }
        //         else
        //         {
        //             ezerealLightController.BrakeLightsOff();
        //         }
        //     }
        // }

        public void SetBrake(float v) 
        { 
            currentBrakeValue = v;

            if (isStarted && ezerealLightController != null)
            {
                if (currentBrakeValue > 0)
                {
                    ezerealLightController.BrakeLightsOn();
                }
                else
                {
                    ezerealLightController.BrakeLightsOff();
                }
            } 
        }

        void Braking()
        {
            if (currentBrakeValue > 0f)
            {
                frontLeftWheelCollider.brakeTorque = currentBrakeValue * brakePower * brakeWeightFactor;
                frontRightWheelCollider.brakeTorque = currentBrakeValue * brakePower * brakeWeightFactor;
            }
            else
            {
                frontLeftWheelCollider.brakeTorque = 0;
                frontRightWheelCollider.brakeTorque = 0;
            }
        }

        public void SetHandbrake(float v) 
        { 
            currentHandbrakeValue = v;

            if (isStarted)
            {
                if (currentHandbrakeValue > 0)
                {
                    if (ezerealWheelFrictionController != null)
                    {
                        ezerealWheelFrictionController.StartDrifting(currentHandbrakeValue);
                    }

                    if (ezerealLightController != null)
                    {
                        ezerealLightController.HandbrakeLightOn();
                    }
                }
                else
                {
                    if (ezerealWheelFrictionController != null)
                    {
                        ezerealWheelFrictionController.StopDrifting();
                    }

                    if (ezerealLightController != null)
                    {
                        ezerealLightController.HandbrakeLightOff();
                    }
                }
            }
        }

        // void OnHandbrake(InputValue handbrakeValue)
        // {
        //     currentHandbrakeValue = handbrakeValue.Get<float>();

        //     if (isStarted)
        //     {
        //         if (currentHandbrakeValue > 0)
        //         {
        //             if (ezerealWheelFrictionController != null)
        //             {
        //                 ezerealWheelFrictionController.StartDrifting(currentHandbrakeValue);
        //             }

        //             if (ezerealLightController != null)
        //             {
        //                 ezerealLightController.HandbrakeLightOn();
        //             }
        //         }
        //         else
        //         {
        //             if (ezerealWheelFrictionController != null)
        //             {
        //                 ezerealWheelFrictionController.StopDrifting();
        //             }

        //             if (ezerealLightController != null)
        //             {
        //                 ezerealLightController.HandbrakeLightOff();
        //             }
        //         }
        //     }
        // }

        void Handbraking()
        {
            if (currentHandbrakeValue > 0f)
            {
                rearLeftWheelCollider.motorTorque = 0;
                rearRightWheelCollider.motorTorque = 0;
                rearLeftWheelCollider.brakeTorque = currentHandbrakeValue * handbrakeForce * brakeWeightFactor;
                rearRightWheelCollider.brakeTorque = currentHandbrakeValue * handbrakeForce * brakeWeightFactor;


            }
            else
            {
                rearLeftWheelCollider.brakeTorque = 0;
                rearRightWheelCollider.brakeTorque = 0;
            }
        }

        // void OnSteer(InputValue turnValue)
        // {
        //     targetSteerAngle = turnValue.Get<float>() * maxSteerAngle;
        // }

        public void SetSteer(float v) => targetSteerAngle = v * maxSteerAngle;

        void Steering()
        {
            float adjustedspeedFactor = Mathf.InverseLerp(20, engineMaxSpeed, currentSpeed); //minimum speed affecting steerAngle is 20
  
            float adjustedTurnAngle = targetSteerAngle * (1 - adjustedspeedFactor); //based on current speed.
            currentSteerAngle = Mathf.Lerp(currentSteerAngle, adjustedTurnAngle, Time.deltaTime * steeringSpeed);

            frontLeftWheelCollider.steerAngle = currentSteerAngle;
            frontRightWheelCollider.steerAngle = currentSteerAngle;

            UpdateWheel(frontLeftWheelCollider, frontLeftWheelMesh);
            UpdateWheel(frontRightWheelCollider, frontRightWheelMesh);
            UpdateWheel(rearLeftWheelCollider, rearLeftWheelMesh);
            UpdateWheel(rearRightWheelCollider, rearRightWheelMesh);
        }

        void Slowdown()
        {
            if (vehicleRB != null)
            {
                if (currentAccelerationValue == 0 && currentBrakeValue == 0 && currentHandbrakeValue == 0)
                {
#if UNITY_6000_0_OR_NEWER
                    vehicleRB.linearVelocity = Vector3.Lerp(vehicleRB.linearVelocity, Vector3.zero, Time.deltaTime * decelerationSpeed);
#else
                    vehicleRB.velocity = Vector3.Lerp(vehicleRB.velocity, Vector3.zero, Time.deltaTime * decelerationSpeed);
#endif
                }
            }
        }

        public void ShiftDown()
        {
            switch (currentGear)
            {
                case AutomaticGears.Reverse:
                    //Debug.Log("Reverse, can't go any lower");
                    break;

                case AutomaticGears.Neutral:
                    currentGear--;
                    UpdateGearText("R");
                    if (isStarted && ezerealLightController != null)
                    {
                        ezerealLightController.ReverseLightsOn();
                    }
                    break;

                case AutomaticGears.Drive:
                    currentGear--;
                    UpdateGearText("N");
                    break;
            }
        }

        public void ShiftUp()
        {
            switch (currentGear)
            {
                case AutomaticGears.Reverse:
                    currentGear++;
                    UpdateGearText("N");

                    if (isStarted && ezerealLightController != null)
                    {
                        ezerealLightController.ReverseLightsOff();
                    }

                    break;
                case AutomaticGears.Neutral:
                    currentGear++;
                    UpdateGearText("D");
                    break;
                case AutomaticGears.Drive:
                    //Debug.Log("Drive, can't go any higher");
                    break;
            }
        }

        private void DecreaseFuel()
        {
            if (!isStarted || currentFuel <= 0f) 
                return;

            if (currentGear == AutomaticGears.Neutral) return;

            float throttle = Mathf.Clamp01(currentAccelerationValue);
            float perSecond = throttle * driveFuelPerSecond;

            currentFuel = Mathf.Max(0f, currentFuel - perSecond * Time.fixedDeltaTime);

            if (currentFuel <= 0f)
            {
                Debug.Log("Out of fuel.");
                ShutDownEngine();
            }
        }

        public void FuelCar(float fuel)
        {
            currentFuel = Mathf.Min(maxFuel, currentFuel + fuel);
        }

        public void TakeDamage(float damage)
        {
            if (isCarBroken || damage <= 0) 
                return;

            if (currentDP < damage)
            {
                currentHP -= damage - currentDP;
                currentDP = 0;
                if (currentHP <= 0)
                {
                    currentHP = 0;
                    isCarBroken = true;
                    ShutDownEngine();
                }
            }
            else
                currentDP -= damage;
        }

        // done by the players, slowly restore while action is being done
        public void RestoreDP()
        {
            if (currentDP >= maxDP || isCarBroken) 
                return;
            
            currentDP = Mathf.Min(maxDP, currentDP + dpRestorePerSecond * Time.deltaTime);
        }

        public void RestoreHP()
        {
            //car is destroyed no fixing possible, have to buy new one
            if (isCarBroken)
                return;
            currentHP = maxHP;
        }

        public void AddWeight(float amount)
        {
            currentWeight = Mathf.Max(0f, currentWeight + amount);
        }

        public void RemoveWeight(float amount)
        {
            currentWeight = Mathf.Max(0f, currentWeight - amount);
        }

        public void ApplyEngine(float speedMult, float powerMult)
        {
            engineSpeedMultiplier = speedMult;
            enginePowerMultiplier = powerMult;
        }

        private void FixedUpdate()
        {
            DecreaseFuel();

            Acceleration();

            Braking();

            Handbraking();

            Steering();

            Slowdown();

            RotateSteeringWheel();

            if
                (
                    Mathf.Abs(frontLeftWheelCollider.rpm) < stopThreshold &&
                    Mathf.Abs(frontRightWheelCollider.rpm) < stopThreshold &&
                    Mathf.Abs(rearLeftWheelCollider.rpm) < stopThreshold &&
                    Mathf.Abs(rearRightWheelCollider.rpm) < stopThreshold
                )
            {
                stationary = true;
            }
            else
            {
                stationary = false;
            }

            if (vehicleRB != null) // Unity uses m/s as for default. So I convert from m/s to km/h. For mph use 2.23694f instead of 3.6f.
            {
#if UNITY_6000_0_OR_NEWER
                currentSpeed = Vector3.Dot(vehicleRB.gameObject.transform.forward, vehicleRB.linearVelocity);
                currentSpeed *= 3.6f;
                UpdateSpeedText(currentSpeed);
#else
                currentSpeed = Vector3.Dot(vehicleRB.gameObject.transform.forward, vehicleRB.velocity);
                currentSpeed *= 3.6f; 
                UpdateSpeedText(currentSpeed);
#endif

            }


            FrontLeftWheelRPM = frontLeftWheelCollider.rpm;
            FrontRightWheelRPM = frontRightWheelCollider.rpm;
            RearLeftWheelRPM = rearLeftWheelCollider.rpm;
            RearRightWheelRPM = rearRightWheelCollider.rpm;
        }

        private void UpdateWheel(WheelCollider col, Transform mesh)
        {
            col.GetWorldPose(out Vector3 position, out Quaternion rotation);
            mesh.SetPositionAndRotation(position, rotation);
        }


        void RotateSteeringWheel()
        {
            float currentXAngle = steeringWheel.transform.localEulerAngles.x; // Maximum steer angle in degrees

            // Calculate the rotation based on the steer angle
            float normalizedSteerAngle = Mathf.Clamp(frontLeftWheelCollider.steerAngle, -maxSteerAngle, maxSteerAngle);
            float rotation = Mathf.Lerp(maxSteeringWheelRotation, -maxSteeringWheelRotation, (normalizedSteerAngle + maxSteerAngle) / (2 * maxSteerAngle));

            // Set the local rotation of the steering wheel
            steeringWheel.localRotation = Quaternion.Euler(currentXAngle, 0, rotation);
        }

        void UpdateGearText(string gear)
        {
            currentGearTMP_UI.text = gear;
            currentGearTMP_Dashboard.text = gear;
        }

        void UpdateSpeedText(float speed)
        {
            speed = Mathf.Abs(speed);

            currentSpeedTMP_UI.text = speed.ToString("F0");
            currentSpeedTMP_Dashboard.text = speed.ToString("F0");
        }

        void UpdateAccelerationSlider()
        {
            if (currentGear == AutomaticGears.Drive || currentGear == AutomaticGears.Reverse)
            {
                accelerationSlider.value = Mathf.Lerp(accelerationSlider.value, currentAccelerationValue, Time.deltaTime * 15f);
            }
            else
            {
                accelerationSlider.value = 0;
            }
        }

        public bool InAir()
        {
            foreach (WheelCollider wheel in wheels)
            {
                if (wheel.GetGroundHit(out _))
                {
                    return false;
                }
            }
            return true;
        }
    }
}
