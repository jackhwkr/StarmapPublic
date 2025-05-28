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
        if (animator != null) {
            animator.SetBool("DropdownOpen", false);
        }
    }
}
