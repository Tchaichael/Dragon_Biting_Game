using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[DisallowMultipleComponent]
[DefaultExecutionOrder(150)]
public sealed class DragonTailBite : MonoBehaviour
{
    [SerializeField] private Sprite blueBodySprite;
    [SerializeField] private Sprite blueTailSprite;
    [SerializeField] private AudioClip biteSound;

    public event Action<bool> BiteSucceeded;

    private sealed class Segment
    {
        public DistanceJoint2D Joint;
        public Rigidbody2D Body;
        public SpriteRenderer Renderer;
        public Sprite RedSprite;
        public Collider2D Collider;
    }

    private readonly List<Segment> chain = new List<Segment>();
    private PlayerInput redPlayer;
    private PlayerInput owner;
    private bool awaitingTailSeparation;
    private AudioSource biteAudioSource;

    private void Awake()
    {
        biteAudioSource = gameObject.AddComponent<AudioSource>();
        biteAudioSource.playOnAwake = false;
        biteAudioSource.spatialBlend = 0f;
        if (biteSound != null)
            biteSound.LoadAudioData();
    }

    internal void ConnectBiteSound(PlayerInput player)
    {
        DragonHeadAnimation animation = player.GetComponentInChildren<DragonHeadAnimation>(true);
        if (animation != null)
            animation.BiteStarted += PlayBiteSound;
    }

    private void PlayBiteSound()
    {
        if (isActiveAndEnabled && biteSound != null)
            biteAudioSource.PlayOneShot(biteSound);
    }

    private void Update()
    {
        PlayerInput red = PlayerInput.GetPlayerByIndex(0);
        PlayerInput blue = PlayerInput.GetPlayerByIndex(1);
        if (red != redPlayer)
        {
            redPlayer = red;
            if (owner == null || chain.Count == 0 || chain[0].Body == null)
                FindRedChain();
        }

        if (red == null || blue == null || owner == null || chain.Count == 0)
        {
            awaitingTailSeparation = false;
            return;
        }

        if (owner == red)
            TryBite(blue, true);
        else if (owner == blue)
            TryBite(red, false);
    }

    private void FindRedChain()
    {
        chain.Clear();
        owner = null;
        if (redPlayer == null)
            return;

        Rigidbody2D leader = redPlayer.GetComponent<Rigidbody2D>();
        var remaining = new List<DistanceJoint2D>(
            redPlayer.GetComponentsInChildren<DistanceJoint2D>());
        while (remaining.Count > 0)
        {
            int nextIndex = remaining.FindIndex(joint => joint.connectedBody == leader);
            if (nextIndex < 0)
                break;

            DistanceJoint2D joint = remaining[nextIndex];
            remaining.RemoveAt(nextIndex);
            SpriteRenderer renderer = joint.GetComponent<SpriteRenderer>();
            if (renderer == null)
                break;

            var segment = new Segment
            {
                Joint = joint,
                Body = joint.attachedRigidbody,
                Renderer = renderer,
                RedSprite = renderer.sprite
            };

            foreach (Collider2D collider in joint.GetComponents<Collider2D>())
            {
                // The tail trigger is a query shape with physical contacts excluded.
                if (collider.isTrigger)
                    segment.Collider = collider;
            }
            if (joint.TryGetComponent(out LookAtScript lookAt))
                lookAt.enabled = false;

            chain.Add(segment);
            leader = segment.Body;
        }

        if (chain.Count > 0)
            owner = redPlayer;
    }

    private void TryBite(PlayerInput attacker, bool isBlue)
    {
        if (!IsTouchingTail(attacker))
        {
            awaitingTailSeparation = false;
            return;
        }

        if (awaitingTailSeparation)
            return;

        // Reversing the chain can put the new tail beside the previous owner.
        awaitingTailSeparation = true;
        TransferChain(attacker, isBlue);
    }

    private bool IsTouchingTail(PlayerInput attacker)
    {
        Collider2D tail = chain[chain.Count - 1].Collider;
        Transform headVisual = attacker.transform.Find("PlayerVisual");
        if (tail == null || headVisual == null || !headVisual.TryGetComponent(out BoxCollider2D head))
            return false;

        ColliderDistance2D contact = head.Distance(tail);
        return contact.isValid && contact.distance <= Physics2D.defaultContactOffset * 2f;
    }

    private void TransferChain(PlayerInput attacker, bool isBlue)
    {
        Rigidbody2D head = attacker.GetComponent<Rigidbody2D>();
        int count = chain.Count;
        var positions = new Vector2[count];
        var velocities = new Vector2[count];
        for (int i = 0; i < count; i++)
        {
            positions[i] = chain[i].Body.position;
            velocities[i] = chain[i].Body.linearVelocity;
        }

        // The attacker is beside the old tail. Put the first link there and preserve the trail.
        float firstDistance = chain[0].Joint.distance;
        chain[0].Joint.autoConfigureDistance = false;
        chain[0].Joint.connectedBody = head;
        chain[0].Joint.distance = firstDistance;

        for (int i = 0; i < count; i++)
        {
            Segment segment = chain[i];
            segment.Body.transform.SetParent(attacker.transform, true);
            segment.Body.position = positions[count - 1 - i];
            segment.Body.linearVelocity = velocities[count - 1 - i];
            segment.Renderer.sprite = isBlue
                ? (i == count - 1 ? blueTailSprite : blueBodySprite)
                : segment.RedSprite;
        }

        owner = attacker;
        BiteSucceeded?.Invoke(isBlue);
    }

    private void FixedUpdate()
    {
        if (owner == null)
            return;

        foreach (Segment segment in chain)
        {
            if (segment.Body == null || segment.Joint.connectedBody == null)
                continue;

            Vector2 direction = segment.Joint.connectedBody.position - segment.Body.position;
            if (direction.sqrMagnitude > 0f)
                segment.Body.MoveRotation(Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
        }
    }
}
