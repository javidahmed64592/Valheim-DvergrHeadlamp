using UnityEngine;

namespace DvergrHeadlamp.Headlamps;

/// <summary>
/// On the headlamp's light: sets its brightness from the wearer's network data, so every player sees the level the
/// wearer chose. A headlamp on the ground, or with no wearer, shines at normal brightness.
/// </summary>
internal sealed class HeadlampLight : MonoBehaviour
{
    /// <summary>The light's strength and reach at normal brightness, set on the prefab.</summary>
    public float BaseIntensity;
    public float BaseRange;

    private Light _light;
    private ZNetView _owner;
    private bool _ownerSearched;
    private int _applied = -1;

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

        // The headlamp is parented to the wearer when worn, so the nearest network object above it is theirs.
        if (!_ownerSearched)
        {
            _owner = GetComponentInParent<ZNetView>();
            _ownerSearched = true;
        }

        int level = _owner != null && _owner.IsValid()
            ? _owner.GetZDO().GetInt(HeadlampBrightness.ZdoKey, (int)HeadlampBrightness.Level.Normal)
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
