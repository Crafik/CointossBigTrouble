using System.Collections.Generic;
using UnityEngine;

public enum AnimState
{
    Idle,
    Walk,
    Toss,
    Airborn
}

public class PlayerAnimationController : MonoBehaviour
{
    private Animator _animator;

    private Dictionary<AnimState, string> _animsDict;
    private AnimState _currentAnim;

    void Awake()
    {
        _animator = GetComponent<Animator>();

        _animsDict = new Dictionary<AnimState, string>()
        {
            {AnimState.Idle, "idle"},
            {AnimState.Walk, "walk"},
            {AnimState.Toss, "tossCharge"},
            {AnimState.Airborn, "tossAir"}
        };

        _currentAnim = AnimState.Idle;
    }

    public void PlayAnimation(AnimState anim)
    {
        if (_currentAnim != anim)
        {
            _animator.Play(_animsDict[anim]);
            _currentAnim = anim;
        }
    }
}