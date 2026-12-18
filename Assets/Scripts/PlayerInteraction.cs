using System.Collections;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Prise")]
    [SerializeField] private Transform holdPoint;
    [SerializeField] private float grabRadius = 1f;
    [SerializeField] private LayerMask grabbableLayer;

    private Collider playerCollider;
    private Rigidbody heldObject;
    private Collider heldCollider;

    private void Awake()
    {
        playerCollider = GetComponent<Collider>();
    }

    private void OnGrab()
    {
        if (heldObject == null)
        {
            TryGrab();
        }
        else
        {
            Drop();
        }
    }

    private void TryGrab()
    {
        Collider[] colliders = Physics.OverlapSphere(
            holdPoint.position,
            grabRadius,
            grabbableLayer);

        Collider closestCollider = null;
        float closestDistance = float.MaxValue;

        foreach (Collider collider in colliders)
        {
            if (collider.GetComponentInParent<PlayerInteraction>() != null)
            {
                continue;
            }

            float distance = Vector3.Distance(
                collider.transform.position,
                holdPoint.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestCollider = collider;
            }
        }

        if (closestCollider == null)
        {
            return;
        }

        Rigidbody objectRigidbody = closestCollider.attachedRigidbody;

        if (objectRigidbody == null)
        {
            return;
        }

        objectRigidbody.linearVelocity = Vector3.zero;
        objectRigidbody.angularVelocity = Vector3.zero;
        objectRigidbody.isKinematic = true;

        Physics.IgnoreCollision(
            playerCollider,
            closestCollider,
            true);

        objectRigidbody.transform.SetParent(holdPoint);
        objectRigidbody.transform.localPosition = Vector3.zero;
        objectRigidbody.transform.localRotation = Quaternion.identity;

        heldObject = objectRigidbody;
        heldCollider = closestCollider;
    }

    private void Drop()
    {
        heldObject.transform.SetParent(null);
        heldObject.isKinematic = false;
        heldObject.linearVelocity = Vector3.zero;
        heldObject.angularVelocity = Vector3.zero;

        StartCoroutine(ReenableCollision(heldCollider));

        heldObject = null;
        heldCollider = null;
    }

    private IEnumerator ReenableCollision(Collider objectCollider)
    {
        yield return new WaitForSeconds(0.3f);

        Physics.IgnoreCollision(
            playerCollider,
            objectCollider,
            false);
    }

    private void OnDrawGizmosSelected()
    {
        if (holdPoint == null)
        {
            return;
        }

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(holdPoint.position, grabRadius);
    }
}
