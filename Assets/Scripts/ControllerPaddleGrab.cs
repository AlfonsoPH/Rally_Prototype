
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ControllerPaddleGrab : MonoBehaviour
{
    [Header("Attachment")]
    public Transform leftAttachPoint;
    public Transform rightAttachPoint;
    public Transform paddleGripPoint;

    [Header("Grab Settings")]
    public float grabDistance = 0.25f;

    public OVRInput.RawButton leftGrabButton =
        OVRInput.RawButton.LHandTrigger;

    public OVRInput.RawButton rightGrabButton =
        OVRInput.RawButton.RHandTrigger;

    [Header("Audio")]
    public AudioSource grabSound;

    private Rigidbody rb;
    private ServiceEquipmentTracker equipmentTracker;
    private bool isHeld;
    private bool heldByLeftHand;

    private Transform activeAttachPoint;

    private Vector3 gripLocalPosition;
    private Quaternion gripLocalRotation;

    private static ControllerPaddleGrab leftHeldPaddle;
    private static ControllerPaddleGrab rightHeldPaddle;

    private static int lastLeftActionFrame = -1;
    private static int lastRightActionFrame = -1;

    private ControllerHaptics haptics;

    public OVRInput.Controller holdingController =
        OVRInput.Controller.None;

    private void Awake()
    {
        haptics = FindFirstObjectByType<ControllerHaptics>();

        rb = GetComponent<Rigidbody>();

        equipmentTracker = GetComponent<ServiceEquipmentTracker>();

        if (grabSound == null)
        {
            Transform soundObject = transform.Find("GrabSound");

            if (soundObject != null)
            {
                grabSound = soundObject.GetComponent<AudioSource>();
            }
        }

        if (paddleGripPoint == null)
        {
            paddleGripPoint =
                transform.Find("PaddleGripPoint");
        }

        if (paddleGripPoint == null)
        {
            Debug.LogError("PaddleGripPoint not found!");
            enabled = false;
            return;
        }

        gripLocalPosition =
            transform.InverseTransformPoint(
                paddleGripPoint.position
            );

        gripLocalRotation =
            Quaternion.Inverse(transform.rotation) *
            paddleGripPoint.rotation;
    }

    private void Update()
    {
        if (isHeld)
        {
            bool releasePressed = heldByLeftHand
                ? OVRInput.GetDown(leftGrabButton)
                : OVRInput.GetDown(rightGrabButton);

            if (releasePressed)
            {
                if (heldByLeftHand)
                    lastLeftActionFrame = Time.frameCount;
                else
                    lastRightActionFrame = Time.frameCount;

                ReleasePaddle();
            }

            return;
        }

        if (leftAttachPoint != null &&
            leftHeldPaddle == null &&
            lastLeftActionFrame != Time.frameCount &&
            OVRInput.GetDown(leftGrabButton))
        {
            float distance = Vector3.Distance(
                leftAttachPoint.position,
                paddleGripPoint.position
            );

            if (distance <= grabDistance)
            {
                GrabPaddle(leftAttachPoint, true);
                return;
            }
        }

        if (rightAttachPoint != null &&
            rightHeldPaddle == null &&
            lastRightActionFrame != Time.frameCount &&
            OVRInput.GetDown(rightGrabButton))
        {
            float distance = Vector3.Distance(
                rightAttachPoint.position,
                paddleGripPoint.position
            );

            if (distance <= grabDistance)
            {
                GrabPaddle(rightAttachPoint, false);
            }
        }
    }

    private void FixedUpdate()
    {
        if (!isHeld || activeAttachPoint == null)
            return;

        GetTargetPose(
            out Vector3 position,
            out Quaternion rotation
        );

        rb.MovePosition(position);
        rb.MoveRotation(rotation);
    }

    private void GetTargetPose(
        out Vector3 position,
        out Quaternion rotation)
    {
        rotation =
            activeAttachPoint.rotation *
            Quaternion.Inverse(gripLocalRotation);

        Vector3 scaledGrip =
            Vector3.Scale(
                gripLocalPosition,
                transform.lossyScale
            );

        position =
            activeAttachPoint.position -
            rotation * scaledGrip;
    }

    private void GrabPaddle(
        Transform attachPoint,
        bool useLeftHand)
    {
        isHeld = true;
        heldByLeftHand = useLeftHand;
        activeAttachPoint = attachPoint;

        if (useLeftHand)
        {
            leftHeldPaddle = this;
            lastLeftActionFrame = Time.frameCount;

            holdingController = OVRInput.Controller.LTouch;

            if (haptics != null)
                haptics.VibrateLeft(0.35f, 0.07f);
        }
        else
        {
            rightHeldPaddle = this;
            lastRightActionFrame = Time.frameCount;

            holdingController = OVRInput.Controller.RTouch;

            if (haptics != null)
                haptics.VibrateRight(0.35f, 0.07f);
        }

        if (!rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        rb.useGravity = false;

        rb.collisionDetectionMode =
            CollisionDetectionMode.ContinuousSpeculative;

        rb.isKinematic = true;

        GetTargetPose(
            out Vector3 position,
            out Quaternion rotation
        );

        rb.position = position;
        rb.rotation = rotation;

        if (equipmentTracker != null)
        {
            equipmentTracker.OnGrab();
        }

        if (grabSound != null)
        {
            grabSound.Play();
        }

        Debug.Log(
            useLeftHand
            ? "Paddle attached to LEFT controller"
            : "Paddle attached to RIGHT controller"
        );
    }

    private void ReleasePaddle()
    {
        if (leftHeldPaddle == this)
            leftHeldPaddle = null;

        if (rightHeldPaddle == this)
            rightHeldPaddle = null;

        isHeld = false;
        activeAttachPoint = null;

        rb.isKinematic = false;
        rb.useGravity = true;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        if (equipmentTracker != null)
        {
            equipmentTracker.OnRelease();
        }

        holdingController = OVRInput.Controller.None;

        Debug.Log("Paddle released");
    }

    private void OnDisable()
    {
        if (isHeld && rb != null)
            ReleasePaddle();
    }

    public bool IsHeld()
    {
        return isHeld;
    }
}
