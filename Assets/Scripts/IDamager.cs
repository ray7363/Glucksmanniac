using UnityEngine;

public interface IDamager
{
    float Damage { get; }
    Transform SourceTransform { get; }
}