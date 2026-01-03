using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationParamHandler : MonoBehaviour
{
    [SerializeField] private string _hSpeedName = "hSpeed";
    [SerializeField] private string _vSpeedName = "vSpeed";
    [SerializeField] private string _lastDirName = "lastDir";
    [SerializeField] private string _isDeadName = "isDead";
    [SerializeField] private string _isHitName = "isHit";
    [SerializeField] private string _isMoving = "isMoving";


    private Animator _anim;

    private void Awake()
    {
        _anim = GetComponentInChildren<Animator>();
    }

  
    public void SetHorizontalSpeed(float speed)
    {
        _anim.SetFloat(_hSpeedName, speed);
    }

 

    public void SetIsDead()
    {
        _anim.SetTrigger(_isDeadName);
    }
    public void SetDirectionalSpeed(Vector2 speed)
    {
        SetHorizontalSpeed(speed.x);
        SetVerticalSpeed(speed.y);
    }
    public void SetLastDirection(float dir)
    {
        _anim.SetFloat(_lastDirName, dir);
    }
    public void SetVerticalSpeed(float speed)
    {
        _anim.SetFloat(_vSpeedName, speed);
    }

    public void SetIsMoving(bool isMoving)
    {
        _anim.SetBool(_isMoving, isMoving);
    }


    public void SetIsHit()
    {
        _anim.SetTrigger(_isHitName);
    }
}