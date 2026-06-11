using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MeniuSiMersPortal : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    private Animator animator;

    public Transform pointA;
    public Transform pointB;

    public float speed = 3f;

    private Vector3 target;
    private bool poateSaMearga = false;
    private bool aAjunsLaPortal = false;
    private bool animatiePornita = false;

    public Animator faderAnimator;
    public GameObject fader;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        fader.SetActive(false);
        transform.position = pointA.position;
        target = pointB.position;
    }

    void Update()
    {
        if (!poateSaMearga || aAjunsLaPortal) return;
        if (!animatiePornita)
        {
            if (animator != null)
            {
                animator.SetBool("isWalking", true);
            }
            animatiePornita = true;
        }

        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target) < 0.1f)
        {
            aAjunsLaPortal = true;
            StartCoroutine(SecventaFinala());
        }
    }
    public void Play()
    {
        poateSaMearga = true;
    }

    IEnumerator SecventaFinala()
    {
        if (animator != null)
        {
            animator.SetBool("isWalking", false);
        }

        spriteRenderer.enabled = false;

        if (faderAnimator != null)
        {
            fader.SetActive(true);
            faderAnimator.Play("transition");
        }

        yield return new WaitForSeconds(1.5f);

        SceneManager.LoadScene("CaveEntrance");
    }
}