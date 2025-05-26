using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DropdownDetector : MonoBehaviour
{
    Animator animator;

    private void Start() {
        animator = transform.parent.GetComponentInParent<Animator>();
    }

    private void Update() {
        animator.SetBool("DropdownOpen", true);
    }

    private void OnDisable() {
        animator.SetBool("DropdownOpen", false);
    }
}
