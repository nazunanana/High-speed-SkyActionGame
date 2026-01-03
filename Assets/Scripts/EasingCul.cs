using UnityEngine;

public static class EasingCul
{
    public static float FloatCubicEasing(float current, float target, float maxSpeed)
    {
        if (current == target) return current;
        float t = Mathf.Clamp01(maxSpeed);
        return Mathf.Lerp(current, target, EaseInOutCubic(t));
    }

    public static float EaseInOutCubic(float t)
    {
        if (t < 0.5f)
            return 4f * t * t * t;
        else
            return 1f - Mathf.Pow(-2f * t + 2f, 3f) / 2f;
    }

    public static float EaseInOutQuad(float t)
    {
        if (t < 0.5f)
            return 2f * t * t;
        else
            return 1f - Mathf.Pow(-2f * t + 2f, 2f) / 2f;
    }

    public static float EaseInOutSine(float t)
    {
        return -(Mathf.Cos(Mathf.PI * t) - 1) / 2;
    }
}
