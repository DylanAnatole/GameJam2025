using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingPlatfom : MonoBehaviour
{
    [SerializeField] List<Vector2> _points = new List<Vector2>();
    [SerializeField] List<Vector2> _trueList = new List<Vector2>();
    [SerializeField] int i = 0;
    [SerializeField] float _speed = 3f;
    [SerializeField] bool _isRevert = false;
    [SerializeField] GameObject _avatar;
    [SerializeField] float _rotationSpeed = 10f;

    private void Start()
    {
        _trueList.Add(this.transform.position);
        foreach (var p in _points)
        {
            _trueList.Add(p);
        }
    }
    void Update()
    {
        Moving();
        _avatar.transform.Rotate(Vector3.forward, _rotationSpeed * Time.deltaTime);
    }
    void Moving()
    {
        Vector2 dir2 = (_trueList[i] - (Vector2)this.transform.position);
        if (dir2.sqrMagnitude < 0.01f)
        {
            if (_isRevert == false)
            {
                i++;
            }
            else
            {
                i--;
            }
        }
        Vector2 dir = (_trueList[i] - (Vector2)this.transform.position).normalized;
        this.transform.position += (Vector3)dir * _speed * Time.deltaTime;

        if (i == _points.Count)
        {
            _isRevert = true;
        }
        if (i == 0)
        {
            _isRevert = false;
        }
    }
}
