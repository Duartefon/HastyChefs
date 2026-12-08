using HastyChefs.Player.PlayerController.Settings;
using Unity.VisualScripting;
using UnityEngine;

public class SpringForce
{
    private float RideSpringDamper = 4f;
    private float RideSpringStrength = 5f;

    private Transform _originTransform;
    private Rigidbody _rigidbody;

    private LayerMask _hitLayerMask;
    private float _rayMaxDistance;
    private float _rideHeight = 2f;

    private Vector3 _startPosOffset;

    private float _thresholdToIgnoreForce;

    public SpringForce(Transform transform, Rigidbody rigidbody, LayerMask hitLayerMask, float rayMaxDistance = 3,
        float rideHeight = 2f)
    {
        _originTransform = transform;
        _rigidbody = rigidbody;
        _hitLayerMask = hitLayerMask;
        _rayMaxDistance = rayMaxDistance;
        _rideHeight = rideHeight;



    }
    
    public void UpdateSpringForceSettings(SpringForceSettings settings)
    {
        RideSpringDamper = settings.RideSpringDamper;
        RideSpringStrength = settings.RideSpringStrength;
        
        _rayMaxDistance = settings.RayMaxDistance;
        _startPosOffset = settings.springStartPosition;

        _rideHeight = settings.HeightOffset;

        _thresholdToIgnoreForce = settings.ThresholdToIgnoreForce;

    }

    // Update is called once per frame
    public void ApplySpringForce()
    {
        Vector3 startPosition = _originTransform.position + Vector3.down * _startPosOffset.z;
        
        bool rayDidHit =
            Physics.Raycast(startPosition, Vector3.down, out RaycastHit hit, _rayMaxDistance, _hitLayerMask);
        Debug.DrawRay(startPosition, Vector3.down*_rayMaxDistance, rayDidHit ? Color.deepSkyBlue : Color.red);

        if (rayDidHit)
        {
            Vector3 myVelocity = _rigidbody.linearVelocity;
            Vector3 rayDirection = _originTransform.TransformDirection(Vector3.down);

            Vector3 otherVelocity = Vector3.zero;
            Rigidbody otherRigidbody = hit.rigidbody;

            if (otherRigidbody)
            {
                otherVelocity = otherRigidbody.linearVelocity;
            }

            //fazer o produto escalar entre a direção do raio (que sai dos pes do jogador) com o vetor de velocidad, esta a calcular o que?

            float myRayDirectionVelocty = Vector3.Dot(rayDirection, myVelocity);

            float otherDirectionVelocity = Vector3.Dot(rayDirection, otherVelocity);

            float relativeVelocity = myRayDirectionVelocty - otherDirectionVelocity;

            float springScaleForce = hit.distance - _rideHeight;

            float springForce = (springScaleForce * RideSpringStrength) - (relativeVelocity * RideSpringDamper);

         
            Debug.Log($"SPRINGFORCE: {springForce}");
            _rigidbody.AddForce(rayDirection * springForce);

        }
        
    }
    
}
