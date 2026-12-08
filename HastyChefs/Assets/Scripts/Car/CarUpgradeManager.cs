using UnityEngine;
using Ezereal;

public class CarUpgradeManager : MonoBehaviour
{
    [SerializeField] EzerealWheelFrictionController friction;
    [SerializeField] EzerealCarController car;
    [SerializeField] WheelUpgrade startingWheels;
    [SerializeField] EngineUpgrade startingEngine;

    WheelUpgrade currentWheel;
    EngineUpgrade currentEngine;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        EquipWheels(startingWheels);
        EquipEngine(startingEngine);
    }

    public void EquipWheels(WheelUpgrade upgrade)
    {
        currentWheel = upgrade;
        friction.ApplyGrip(upgrade.forwardGrip, upgrade.sidewaysGrip);
    }

    public void EquipEngine(EngineUpgrade engine)
    {
        currentEngine = engine;
        car.ApplyEngine(engine.maxSpeedMultiplier, engine.powerMultiplier);
    }
}
