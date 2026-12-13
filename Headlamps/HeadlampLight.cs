using System.Collections.Generic;

using UnityEngine;

namespace DvergrHeadlamp.Headlamps;

/// <summary>
/// On the headlamp's light: sets its brightness from its holder's network data, so every player sees the level
/// chosen for it. The holder is whatever the headlamp is on: a player, an item or armour stand, or a pet. A headlamp
/// with no level saved on its holder, such as one on the ground, shines at normal brightness.
/// </summary>
internal sealed class HeadlampLight : MonoBehaviour
{
    /// <summary>The light's strength and reach at normal brightness, set on the prefab.</summary>
    public float BaseIntensity;
    public float BaseRange;

    /// <summary>Every headlamp light in the world, to find which holders have one.</summary>
    private static readonly HashSet<HeadlampLight> Lights = [];

    private Light _light;
    private ZNetView _holder;
    private bool _holderSearched;
    private int _applied = -1;

    /// <summary>
    /// The network object the headlamp is on: the nearest one above it, as the headlamp is parented to whatever holds
    /// it. Found once, the first time it's needed after the headlamp is in place.
    /// </summary>
    public ZNetView Holder
    {
        get
        {
            if (!_holderSearched)
            {
                _holder = GetComponentInParent<ZNetView>();
                _holderSearched = true;
            }

            return _holder;
        }
    }

    /// <summary>Whether a headlamp is shining from this holder right now.</summary>
    public static bool IsOn(ZNetView holder)
    {
        foreach (HeadlampLight light in Lights)
        {
            if (light != null && light.Holder == holder)
            {
                return true;
            }
        }

        return false;
    }

    private void Awake()
    {
        _ = Lights.Add(this);
    }

    private void OnDestroy()
    {
        _ = Lights.Remove(this);

        // The headlamp may have been taken off its stand or pet; if nothing else lights it, that holder goes back to
        // normal brightness for the next headlamp (HolderBrightness).
        if (_holderSearched && _holder != null)
        {
            HolderBrightness.CheckEmptied(_holder);
        }
    }

    private void Update()
    {
        if (_light == null)
        {
            _light = GetComponent<Light>();
            if (_light == null)
            {
                return;
            }
        }

        ZNetView holder = Holder;
        int level = holder != null && holder.IsValid()
            ? holder.GetZDO().GetInt(HeadlampBrightness.ZdoKey, (int)HeadlampBrightness.Level.Normal)
            : (int)HeadlampBrightness.Level.Normal;
        if (level == _applied)
        {
            return;
        }

        _applied = level;
        float factor = HeadlampBrightness.Factor((HeadlampBrightness.Level)level);
        _light.enabled = factor > 0f;
        _light.intensity = BaseIntensity * factor;
        _light.range = BaseRange * Mathf.Sqrt(Mathf.Max(factor, 0.01f));
    }
}
